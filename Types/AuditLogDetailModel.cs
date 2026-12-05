namespace ParaTrackDto.Types;

public class AuditLogDetailModel
{
    public string? Label { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }
}
