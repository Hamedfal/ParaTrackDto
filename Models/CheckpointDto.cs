namespace ParaTrackDto.Models
{
    public class CheckpointDto
    {
        public Guid CheckpointId { get; set; }

        public Guid PropertyId { get; set; }

        public string? CheckpointName { get; set; }

        public string? Instructions { get; set; }

        public string? QrCode { get; set; }

        public string? NfcTag { get; set; }

        public bool? PictureRequired { get; set; }

        public string? GreenComment { get; set; }

        public string? MediaUrl { get; set; }

        public string? MediaType { get; set; }

        public bool? IsActive { get; set; }

        public PropertyDto? Property { get; set; } = null;

        public ICollection<ChecklistDto>? Checklists { get; set; } = null;
    }
}
