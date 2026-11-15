namespace ParaTrackDto.Models
{
    public class KeyAuditScheduleDto
    {
        public Guid KeyAuditScheduleId { get; set; }

        public Guid? KeyBoxId { get; set; }

        public Guid? RecPatternId { get; set; }

        public DateTimeOffset? RangeStartDate { get; set; }

        public DateTimeOffset? RangeEndDate { get; set; }

        public bool IncludeHolidays { get; set; }

        public DateTimeOffset? LastProcessedTime { get; set; }

        public DateTimeOffset? LastOccurrence { get; set; }

        public bool IsActive { get; set; } = true;

        public virtual KeyBoxDto? KeyBox { get; set; } = null;

        public virtual RecPatternDto? RecPattern { get; set; } = null;
    }
}
