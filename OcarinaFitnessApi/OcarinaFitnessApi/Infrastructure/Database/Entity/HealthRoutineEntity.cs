using OcarinaFitnessApi.Domain.Model;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OcarinaFitnessApi.Infrastructure.Database.Entity
{
    public class HealthRoutineEntity
    {
        [Key]
        [Required]
        [Column("id")]
        public Guid Id { get; set; }

        [Required]
        [Column("consecutive_days")]
        public int ConsecutiveDays { get; set; }

        [Required]
        [Column("total_calories_burned")]
        public double TotalCaloriesBurned { get; set; }

        [Required]
        [Column("user_id")]
        public Guid UserId { get; set; }

        public virtual UserEntity UserEntity { get; set; }

        [Required]
        [Column("exercises")]
        public virtual ICollection<ExerciseEntity> ExercisesEntities{ get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
