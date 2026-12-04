using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace SBRS.Middleware;

public sealed partial class RequestBodyBufferingMiddleware(RequestDelegate next)
{
    public const string ItemKey = "ErrorLogRequestBody";
    private const int MaxBodyLength = 8 * 1024;
    private const string TruncatedMarker = "...[truncated]";

    public async Task InvokeAsync(HttpContext context)
    {
        if (!IsJson(context.Request.ContentType) || context.Request.ContentLength == 0)
        {
            await next(context);
            return;
        }

        try
        {
            context.Request.EnableBuffering();

            string body;
            using (var reader = new StreamReader(
                       context.Request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false,
                       bufferSize: 1024, leaveOpen: true))
            {
                var buffer = new char[MaxBodyLength + 1];
                var read = await reader.ReadBlockAsync(buffer, 0, buffer.Length);
                body = new string(buffer, 0, read);
            }

            context.Request.Body.Position = 0;

            var truncated = body.Length > MaxBodyLength;
            if (truncated)
                body = body[..MaxBodyLength];

            body = Redact(body, truncated);

            if (truncated)
                body += Environment.NewLine + TruncatedMarker;

            context.Items[ItemKey] = body;
        }
        catch (Exception)
        {
            // Never let body capture break the request; the original error still gets logged.
            if (context.Request.Body.CanSeek)
                context.Request.Body.Position = 0;
        }

        await next(context);
    }

    private static bool IsJson(string? contentType) =>
        contentType is not null &&
        (contentType.Contains("application/json", StringComparison.OrdinalIgnoreCase) ||
         contentType.Contains("+json", StringComparison.OrdinalIgnoreCase));

    private static string Redact(string body, bool truncated)
    {
        if (string.IsNullOrWhiteSpace(body))
            return body;

        if (!truncated)
        {
            try
            {
                var node = JsonNode.Parse(body);
                if (node is not null)
                {
                    RedactNode(node);
                    return node.ToJsonString();
                }
            }
            catch (JsonException)
            {
                // fall through to the text-based redaction below
            }
        }

        return SecretRegex().Replace(body, m => $"{m.Groups["key"].Value}:\"***\"");
    }

    private static void RedactNode(JsonNode node)
    {
        switch (node)
        {
            case JsonObject obj:
                foreach (var key in obj.Select(kv => kv.Key).ToList())
                {
                    if (IsSensitive(key))
                    {
                        obj[key] = "***";
                    }
                    else if (obj[key] is JsonNode child)
                    {
                        RedactNode(child);
                    }
                }
                break;

            case JsonArray array:
                foreach (var item in array)
                {
                    if (item is not null)
                        RedactNode(item);
                }
                break;
        }
    }

    private static bool IsSensitive(string key) =>
        key.Contains("password", StringComparison.OrdinalIgnoreCase) ||
        key.Contains("token", StringComparison.OrdinalIgnoreCase) ||
        key.Contains("secret", StringComparison.OrdinalIgnoreCase);

    [GeneratedRegex(
        "\"(?<key>[^\"]*(?:password|token|secret)[^\"]*)\"\\s*:\\s*(?:\"(?:[^\"\\\\]|\\\\.)*\"|[^,}\\]\\s]+)",
        RegexOptions.IgnoreCase)]
    private static partial Regex SecretRegex();
}
