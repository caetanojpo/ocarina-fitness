namespace OcarinaFitnessApi.Infrastructure.Http.Dto.Response
{
    public class HealthRoutineReadAllResponse
    {
        public Guid Id { get; set; }

        public double TotalCaloriesBurned { get; set; }

        public double minimumDailyCaloriesToBurn { get; set; }

        public bool minimumAchieved { get; set; }

        public string UserId { get; set; }
    }
}
