namespace ParaTrackDto.Types;

public class AuditLogDetailModel
{
    public string? Label { get; set; }

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    /// <summary>
    /// null: handle it as normal value converted to string
    /// text/plain: handle it as plain text, no HTML encoding and should be displayed with link
    /// text/html: handle it as HTML content and should be displayed with link
    /// </summary>
    public string? ContentType { get; set; }
}
