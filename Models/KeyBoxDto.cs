namespace ParaTrackDto.Models
{
    public class KeyBoxDto
    {
        public Guid KeyBoxId { get; set; }

        public Guid? PropertyId { get; set; }

        public string? KeyBoxName { get; set; }

        public string? LocationNotes { get; set; }

        public bool? HasMedia { get; set; }

        public bool? SoftDelete { get; set; }

        public PropertyDto? Property { get; set; } = null;

        public ICollection<KeyRingDto>? KeyRings { get; set; } = null;

        public ICollection<KeyAuditScheduleDto>? KeyAuditSchedules { get; set; } = null;
    }
}
