namespace ParaTrackDto.Models;

public class ChecklistDto
{
    public Guid ChecklistId { get; set; }

    public Guid? CheckpointId { get; set; }

    public string? Description { get; set; }

    public bool? HasMedia { get; set; }

    public CheckpointDto? Checkpoint { get; set; }
}
