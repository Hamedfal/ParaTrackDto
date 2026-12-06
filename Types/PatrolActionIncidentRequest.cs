namespace ParaTrackDto.Types;

public class PatrolActionIncidentRequest
{
    public Guid CheckpointId { get; set; }

    public Guid IncidentId { get; set; }
}
