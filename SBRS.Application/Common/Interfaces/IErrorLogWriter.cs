using SBRS.Application.Common.Models;

namespace SBRS.Application.Common.Interfaces;

public interface IErrorLogWriter
{
    Task WriteAsync(ErrorLogEntry entry, CancellationToken ct);
}
