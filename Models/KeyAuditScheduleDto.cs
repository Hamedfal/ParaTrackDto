namespace ParaTrackDto.Models
{
    public class KeyAuditScheduleDto
    {
        public Guid KeyAuditScheduleId { get; set; }

        public Guid? KeyBoxId { get; set; }

        public Guid? RecurrencePatternId { get; set; }

        public DateTimeOffset? RangeStartDate { get; set; }

        public DateTimeOffset? RangeEndDate { get; set; }

        public virtual KeyBoxDto? KeyBox { get; set; } = null;

        public virtual RecurrencePatternDto? RecurrencePattern { get; set; } = null;
    }
}
