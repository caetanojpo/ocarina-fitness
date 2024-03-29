using OcarinaFitnessApi.Infrastructure.Database.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OcarinaFitnessApi.Infrastructure.Http.Dto.Response
{
    public class ExerciseReadResponse
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public double Calories { get; set; }

        public Guid HealthRoutineId { get; set; }

        public DateTime CreatedAt { get; set; }
 
        public DateTime UpdatedAt { get; set; }
    }
}
