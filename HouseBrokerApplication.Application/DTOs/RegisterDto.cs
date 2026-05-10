using System.ComponentModel.DataAnnotations;
using HouseBrokerApplication.Domain.Enums;

namespace HouseBrokerApplication.Application.DTOs
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        // Optional: use RoleEnum. If not provided, caller will default to Seeker.
        public RoleEnum? Role { get; set; }
    }
}
