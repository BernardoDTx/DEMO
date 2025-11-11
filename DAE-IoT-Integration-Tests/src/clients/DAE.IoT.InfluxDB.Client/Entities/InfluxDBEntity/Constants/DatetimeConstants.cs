public static class DatetimeConstants
{
    public const string DateTimeFormat = "yyyy-MM-ddTHH:mm:ss.fffZ";
    public static readonly string UnixEpochStr = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc).ToString(DateTimeFormat);
    public static string Now() => DateTime.UtcNow.ToString(DateTimeFormat);
}