using System.ComponentModel.DataAnnotations;

namespace OcarinaFitnessApi.Infrastructure.Http.Dto.Request
{
    public class HealthRoutineUpdateMinimumCaloriesRequest
    {
        [Required(ErrorMessage = "A new minimum is required!")]
        public double NewMinimum {  get; set; }
    }
}
