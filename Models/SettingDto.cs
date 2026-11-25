namespace ParaTrackDto.Models
{
    public class SettingDto
    {
        public Guid SettingId { get; set; }

        public string? Region { get; set; }

        public string? KeyName { get; set; }

        public string? Value { get; set; }

        public DateTimeOffset? ExpiresOn { get; set; }

        public DateTimeOffset? LastModified { get; set; }
    }
}
