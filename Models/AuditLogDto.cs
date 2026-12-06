using ParaTrackDto.Types;

namespace ParaTrackDto.Models;

public class AuditLogDto
{
    public Guid RowId { get; set; }

    public string? ByUser { get; set; }

    public DateTimeOffset? EventDate { get; set; }

    public string? EventType { get; set; }

    public Guid? CompanyId { get; set; }

    public Guid? PropertyId { get; set; }

    public string? PropertyName { get; set; }

    public Guid EntityId { get; set; }

    public string? EntityTypeName { get; set; }

    public string? EntityLabel { get; set; }

    public List<AuditLogDetailModel>? Details { get; set; }
}
