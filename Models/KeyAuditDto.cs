using ParaTrackDto.Types;

namespace ParaTrackDto.Models
{
    public class KeyAuditDto
    {
        public Guid KeyAuditId { get; set; }

        public Guid? KeyBoxId { get; set; }

        public Guid? KeyAuditScheduleId { get; set; }

        public PatrolStatus? PatrolStatus { get; set; }

        public Guid? UserId { get; set; }

        public DateTimeOffset? ScheduledTime { get; set; }

        public TimeSpan? ScheduledWindow { get; set; }

        public DateTimeOffset? StartTime { get; set; }

        public DateTimeOffset? EndTime { get; set; }

        public string? AuditComments { get; set; }

        public virtual KeyBoxDto? KeyBox { get; set; } = null;

        public virtual KeyAuditScheduleDto? KeyAuditSchedule { get; set; } = null;

        public virtual UserDto? User { get; set; } = null;
    }
}
