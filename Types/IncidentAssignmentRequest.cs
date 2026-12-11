namespace ParaTrackDto.Types;

public class IncidentAssignmentRequest
{
    public IEnumerable<Guid>? UserIds { get; set; }

    public bool Reset { get; set; }
}
