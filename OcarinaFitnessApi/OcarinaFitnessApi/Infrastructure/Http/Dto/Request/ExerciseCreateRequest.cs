using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OcarinaFitnessApi.Infrastructure.Http.Dto.Request
{
    public class ExerciseCreateRequest
    {

        [Required]
        [StringLength(maximumLength: 100, MinimumLength = 4, ErrorMessage = "Name must be between 4 and 100 characters long")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Must inform the number of calories burned, it must be a double")]
        public double Calories { get; set; }

        public Guid? HealthRoutineId { get; set; }

    }
}
