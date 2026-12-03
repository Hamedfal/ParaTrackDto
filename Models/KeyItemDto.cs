using ParaTrackDto.Types;

namespace ParaTrackDto.Models
{
    public class KeyItemDto
    {
        public Guid KeyItemId { get; set; }

        public Guid? KeyRingId { get; set; }

        public KeyType? KeyType { get; set; }

        public string? LocationNotes { get; set; }

        public bool? HasMedia { get; set; }

        public string? LockMediaContent { get; set; }

        public string? LockMediaContentType { get; set; }

        public string? LockMediaStorageInfo { get; set; }

        public bool? SoftDelete { get; set; }

        public PropertyDto? Property { get; set; } = null;

        public KeyRingDto? KeyRing { get; set; } = null;
    }
}
