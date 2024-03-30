using OcarinaFitnessApi.Domain.Model;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OcarinaFitnessApi.Infrastructure.Database.Entity
{
    [Table("health_routines")]
    public class HealthRoutineEntity
    {
        [Key]
        [Required]
        [Column("id")]
        public Guid Id { get; set; }

        [Required]
        [Column("total_calories_burned")]
        public double TotalCaloriesBurned { get; set; }

        [Required]
        [Column("minimum_daily_calories_to_burn")]
        public double MinimumDailyCaloriesToBurn { get; set; } = 300.0;

        [Required]
        [Column("minimum_achieved")]
        public bool MinimumAchieved { get; set; } = false;

        [Column("user_id")]
        public string UserId { get; set; }
        public UserEntity User { get; set; }
        public IEnumerable<ExerciseEntity> Exercises { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        public void hasMinimumAchieved()
        {
            this.MinimumAchieved =  this.TotalCaloriesBurned > this.MinimumDailyCaloriesToBurn;
        }
    }
}
