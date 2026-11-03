namespace ParaTrackDto.Models
{
    public class UserDto
    {
        public Guid UserId { get; set; }

        public string? Email { get; set; }

        public string? DisplayName { get; set; }

        public string? Title { get; set; }

        public string? Mobile { get; set; }

        public Guid? DefaultRoleId { get; set; }

        public bool? IsActive { get; set; }

        public AccessRoleDto? DefaultRole { get; set; } = null;

        public ICollection<UserCompanyDto>? UserCompanies { get; set; } = null;
    }
}
