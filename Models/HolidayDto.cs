using ParaTrackDto.Types;

namespace ParaTrackDto.Models
{
    public class HolidayDto
    {
        public DateTime HolidayDate { get; set; }

        public HolidayType? HolidayType { get; set; }
    }
}
