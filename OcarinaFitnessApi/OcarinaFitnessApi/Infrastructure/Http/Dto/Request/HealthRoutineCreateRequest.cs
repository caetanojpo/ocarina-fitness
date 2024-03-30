using OcarinaFitnessApi.Infrastructure.Database.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OcarinaFitnessApi.Infrastructure.Http.Dto.Request
{
    public class HealthRoutineCreateRequest
    {
        public int ConsecutiveDays { get; set; } = 0;
        public double TotalCaloriesBurned { get; set; }
        public Guid UserId { get; set; }
        public virtual ICollection<ExerciseEntity> ExercisesEntities { get; set; } = new List<ExerciseEntity>();

        public HealthRoutineCreateRequest(double totalCaloriesBurned, Guid UserId) 
        {
            this.TotalCaloriesBurned = totalCaloriesBurned;
            this.UserId = UserId;
        }
    }
}
