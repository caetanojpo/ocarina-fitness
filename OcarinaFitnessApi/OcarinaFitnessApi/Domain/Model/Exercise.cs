namespace OcarinaFitnessApi.Domain.Model
{
    public class Exercise
    {
        public Exercise() { }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public double Calories { get; set; }
        public Guid HealthRoutineId { get; set; }
        public virtual HealthRoutine HealthRoutine { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
