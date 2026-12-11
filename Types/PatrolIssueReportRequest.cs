using ParaTrackDto.Models;

namespace ParaTrackDto.Types;

public class PatrolIssueReportRequest
{
    public Guid? CheckpointId { get; set; }

    public IEnumerable<ChecklistDto>? ChecklistsWithIssue { get; set; }
}
