namespace OcarinaFitnessApi.Domain.Model
{
    public class HealthRoutine
    {
        public HealthRoutine() { }
        public Guid Id { get; set; }
        public int ConsecutiveDays { get; set; }
        public double TotalCaloriesBurned { get; set; }
        public Guid UserId { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
