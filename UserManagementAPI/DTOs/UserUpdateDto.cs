using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.DTOs
{
    public class UserUpdateDto
    {
        [StringLength(50, MinimumLength = 3)]
        public string? Name { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Role { get; set; }
    }
}
