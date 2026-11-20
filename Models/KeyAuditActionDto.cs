namespace ParaTrackDto.Models;

public class KeyAuditActionDto
{
    public Guid KeyAuditActionId { get; set; }

    public Guid? KeyAuditId { get; set; }

    public Guid? KeyRingId { get; set; }

    public DateTimeOffset? ActionTime { get; set; }

    public bool? IsMissing { get; set; }

    public string? MediaUrl { get; set; }

    public string? MediaType { get; set; }

    public string? AuditComments { get; set; }

    public virtual KeyAuditDto? KeyAudit { get; set; } = null;

    public virtual KeyRingDto? KeyRing { get; set; } = null;
}
