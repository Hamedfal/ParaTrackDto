namespace ParaTrackDto.Models
{
    public class TourScheduleDto
    {
        public Guid TourScheduleId { get; set; }

        public Guid? TourId { get; set; }

        public Guid RecurrencePatternId { get; set; }

        public DateTimeOffset? RangeStartDate { get; set; }

        public DateTimeOffset? RangeEndDate { get; set; }

        public virtual TourDto? Tour { get; set; } = null;

        public virtual RecurrencePatternDto? RecurrencePattern { get; set; } = null;
    }
}
