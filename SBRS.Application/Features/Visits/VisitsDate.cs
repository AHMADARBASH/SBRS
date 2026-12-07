namespace SBRS.Application.Features.Visits;

/// <summary>Today in the beneficiary's time zone, shared by validators and handlers.</summary>
public static class VisitsDate
{
    private static readonly TimeZoneInfo TimeZone = Resolve();

    public static DateOnly Today =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTime.UtcNow, TimeZone));

    public static DateOnly ToLocalDate(DateTime value)
    {
        var utc = value.Kind == DateTimeKind.Utc
            ? value
            : DateTime.SpecifyKind(value, DateTimeKind.Utc);

        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(utc, TimeZone));
    }

    private static TimeZoneInfo Resolve()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Asia/Damascus"); }
        catch (TimeZoneNotFoundException)
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById("Syria Standard Time"); }
            catch (TimeZoneNotFoundException) { return TimeZoneInfo.Utc; }
        }
        catch (InvalidTimeZoneException) { return TimeZoneInfo.Utc; }
    }
}
