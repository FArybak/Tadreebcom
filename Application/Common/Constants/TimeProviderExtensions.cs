namespace Application.Common.Constants
{
    public static class TimeProviderExtensions
    {
        private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById(ApplicationRules.TimeZoneId);

        public static DateOnly Today(this TimeProvider timeProvider) =>
            DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), Zone).DateTime); //To help filter and sort and know the deadlines

        public static DateTime ToJordanTime(this DateTime utc) =>
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zone); //To show the correct time in Jordan for the user

        public static DateTime StartOfDayUtc(this DateOnly date) =>
            TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(TimeOnly.MinValue), Zone); //For scheduling and filtering
    }
}
