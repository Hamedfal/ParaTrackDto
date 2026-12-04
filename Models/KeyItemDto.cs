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

        public bool? HasLockMedia { get; set; }

        public bool? SoftDelete { get; set; }

        public PropertyDto? Property { get; set; } = null;

        public KeyRingDto? KeyRing { get; set; } = null;
    }
}
