using OcarinaFitnessApi.Infrastructure.Database.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using OcarinaFitnessApi.Domain.Model;

namespace OcarinaFitnessApi.Infrastructure.Http.Dto.Response
{
    public class HealthRoutineReadResponse
    {
        public Guid Id { get; set; }

        public int ConsecutiveDays { get; set; }

        public double TotalCaloriesBurned { get; set; }

        public Guid UserId { get; set; }

        public DateTime CreatedAt { get; set; }
   
        public DateTime UpdatedAt { get; set; }
    }
}
