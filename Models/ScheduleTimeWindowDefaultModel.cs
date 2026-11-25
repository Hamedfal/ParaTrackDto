namespace ParaTrackDto.Models
{
    /// <summary>
    /// Represents default settings for a schedule time window.
    /// </summary>
    public class ScheduleTimeWindowDefaultModel
    {
        public TimeSpan HourlyWindow { get; set; } = TimeSpan.FromHours(1);

        public TimeSpan DailyWindow { get; set; } = TimeSpan.FromHours(2);

        public TimeSpan WeeklyWindow { get; set; } = TimeSpan.FromHours(6);

        public TimeSpan MonthlyWindow { get; set; } = TimeSpan.FromDays(1);

        public TimeSpan YearlyWindow { get; set; } = TimeSpan.FromDays(3);
    }
}
