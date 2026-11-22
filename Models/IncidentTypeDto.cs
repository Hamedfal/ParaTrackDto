namespace ParaTrackDto.Models
{
    public class IncidentTypeDto
    {
        public Guid IncidentTypeId { get; set; }

        public string? IncidentTypeName { get; set; }

        public bool? IsActive { get; set; }
    }
}
