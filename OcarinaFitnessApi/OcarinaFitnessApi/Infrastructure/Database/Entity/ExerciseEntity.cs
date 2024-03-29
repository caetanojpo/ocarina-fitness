using OcarinaFitnessApi.Domain.Model;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace OcarinaFitnessApi.Infrastructure.Database.Entity
{
    [Table("exercises")]
    public class ExerciseEntity
    {
        [Key]
        [Required]
        [Column("id")]
        public Guid Id { get; set; }

        [Required]
        [Column("name")]
        public string Name { get; set; }

        [Required]
        [Column("calories")]
        public double Calories { get; set; }

        [Required]
        [Column("health_rotine_id")]
        public Guid HealthRoutineId { get; set; }

        public HealthRoutineEntity HealthRoutine { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }
}
