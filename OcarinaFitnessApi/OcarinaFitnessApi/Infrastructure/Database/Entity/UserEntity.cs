using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OcarinaFitnessApi.Infrastructure.Database.Entity
{
    [Table("users")]
    public class UserEntity
    {
        [Key]
        [Required]
        [Column("id")]
        public Guid Id { get; set; }

        [Required]
        [Column("name")]
        public string Name { get; set; }

        [Required]
        [Column("email")]
        public string Email { get; set; }

        [Required]
        [Column("consecutive_days")]
        public int ConsecutiveDays {  get; set; }

        public IEnumerable<HealthRoutineEntity> HealthData { get; set; }

        [Required]
        [Column("password")]
        public string Password { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        public UserEntity()
        {
            HealthData = new List<HealthRoutineEntity>();
        }

    }
}
