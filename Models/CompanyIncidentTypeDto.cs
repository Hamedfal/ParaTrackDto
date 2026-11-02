namespace ParaTrackDto.Models
{
    public class CompanyIncidentTypeDto
    {
        public Guid RowId { get; set; }

        public Guid? CompanyId { get; set; }

        public Guid? IncidentTypeId { get; set; }

        public ManagementCompanyDto? ManagementCompany { get; set; } = null;

        public IncidentTypeDto? IncidentType { get; set; } = null;
    }
}
