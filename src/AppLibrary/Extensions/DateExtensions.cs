namespace GaEpd.AppLibrary.Extensions;

public static class DateExtensions
{
    public static DateOnly ToDateOnly(this DateTime datetime) => DateOnly.FromDateTime(datetime);
    public static DateOnly? ToDateOnly(this DateTime? datetime) => datetime?.ToDateOnly();
}
