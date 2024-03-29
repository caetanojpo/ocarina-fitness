using OcarinaFitnessApi.Infrastructure.Database.Entity;

namespace OcarinaFitnessApi.Domain.Model
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int ConsecutiveDays { get; set; }
        public IEnumerable<HealthRoutine> HealthData { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;


        public User()
        {
            HealthData = new List<HealthRoutine>();
        }

    }
}
