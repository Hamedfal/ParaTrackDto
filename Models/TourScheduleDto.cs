namespace ParaTrackDto.Models
{
    public class TourScheduleDto
    {
        public Guid TourScheduleId { get; set; }

        public Guid? TourId { get; set; }

        public Guid RecPatternId { get; set; }

        public DateTimeOffset? RangeStartDate { get; set; }

        public DateTimeOffset? RangeEndDate { get; set; }

        public bool IncludeHolidays { get; set; }

        public DateTimeOffset? LastProcessedTime { get; set; }

        public DateTimeOffset? ProcessedWindowEnd { get; set; }

        public bool? IsActive { get; set; }

        public virtual TourDto? Tour { get; set; } = null;

        public virtual RecPatternDto? RecPattern { get; set; } = null;
    }
}
