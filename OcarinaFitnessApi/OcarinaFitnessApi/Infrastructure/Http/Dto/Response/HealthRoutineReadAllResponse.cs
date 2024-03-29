namespace OcarinaFitnessApi.Infrastructure.Http.Dto.Response
{
    public class HealthRoutineReadAllResponse
    {
        public Guid Id { get; set; }

        public int ConsecutiveDays { get; set; }

        public double TotalCaloriesBurned { get; set; }

        public Guid UserId { get; set; }
    }
}
