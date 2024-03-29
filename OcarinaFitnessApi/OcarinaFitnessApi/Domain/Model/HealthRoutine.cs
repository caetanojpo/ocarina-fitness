namespace OcarinaFitnessApi.Domain.Model
{
    public class HealthRoutine
    {
        public Guid Id { get; set; }
        public int ConsecutiveDays { get; set; }
        public double TotalCaloriesBurned { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
        public ICollection<Exercise> Exercises { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public HealthRoutine()
        {
            Exercises = new List<Exercise>(); 
        }

        public HealthRoutine( double totalCaloriesBurned, Guid userId)
        {
            ConsecutiveDays = 0;
            TotalCaloriesBurned = totalCaloriesBurned;
            UserId = userId;
            Exercises = new List<Exercise>();
        }
    }
}
