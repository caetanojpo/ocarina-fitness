using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OcarinaFitnessApi.Infrastructure.Database.Entity
{
    [Table("users")]
    public class UserEntity : IdentityUser
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public string Id { get; set; }


        [Required]
        [Column("consecutive_days")]
        public int ConsecutiveDays {  get; set; }


        public IEnumerable<HealthRoutineEntity> HealthData { get; set; }

       

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        public UserEntity(): base() { }


    }
}
