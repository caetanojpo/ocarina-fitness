using System.ComponentModel.DataAnnotations;

namespace OcarinaFitnessApi.Infrastructure.Http.Dto.Request
{
    public class LoginDataRequest
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password {  get; set; }
    }
}
