using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OcarinaFitnessApi.Infrastructure.Http.Dto.Request
{
    public class UserCreateRequest
    {
        [Required]
        [StringLength(maximumLength: 20, MinimumLength = 4, ErrorMessage = "UserName must be between 4 and 100 characters long")]
        public string Username { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Invalid E-Mail format. Example: user@user.com")]
        public string Email { get; set; }

        [Required]
        [RegularExpression(
        @"^(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "The password must be at least 8 characters long, contain at least one uppercase letter, one digit, and one special character."
    )]
        public string Password { get; set; }

        [Required]
        [Compare("Password")]
        public string RePassword { get; set; }
    }
}
