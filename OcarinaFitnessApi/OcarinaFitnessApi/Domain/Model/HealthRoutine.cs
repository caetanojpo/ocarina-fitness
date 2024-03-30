namespace OcarinaFitnessApi.Domain.Model
{
    public class HealthRoutine
    {
        public Guid Id { get; set; }
        public double TotalCaloriesBurned { get; set; }
        public double MinimumDailyCaloriesToBurn { get; set; }
        public bool MinimumAchieved { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
        public IEnumerable<Exercise> Exercises { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public HealthRoutine()
        {
            Exercises = new List<Exercise>(); 
        }

        public HealthRoutine( double totalCaloriesBurned, string userId, double minimumCalories = 300)
        {
            TotalCaloriesBurned = totalCaloriesBurned;
            MinimumAchieved = totalCaloriesBurned > minimumCalories ? true : false;
            MinimumDailyCaloriesToBurn = minimumCalories;
            UserId = userId;
            Exercises = new List<Exercise>();
        }

        public void hasMinimumAchieved()
        {
            this.MinimumAchieved = this.TotalCaloriesBurned > this.MinimumDailyCaloriesToBurn;
        }


    }
}
