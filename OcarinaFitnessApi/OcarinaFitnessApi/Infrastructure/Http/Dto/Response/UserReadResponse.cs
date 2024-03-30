using System.ComponentModel.DataAnnotations;

namespace OcarinaFitnessApi.Infrastructure.Http.Dto.Response
{
    public class UserReadResponse
    {
        public string id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public int ConsecutiveDays { get; set; }
        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
