using OcarinaFitnessApi.Domain.Model;

namespace OcarinaFitnessApi.Domain.Repository
{
    public interface HealthRoutineRepository
    {
        Task<HealthRoutine?> FindHealthRoutineById(Guid id);
        Task<HealthRoutine?> FindHealthRoutineByUserId(Guid userId);
        Task<IEnumerable<HealthRoutine>> FindAllHealthRoutines(string? orderBy);
        Task<HealthRoutine> SaveHealthRoutine(HealthRoutine healthRoutine);
        Task UpdateHealthRoutine(HealthRoutine healthRoutine);
        Task ChangeConsecutiveDays(Guid id, int days);
    }
}
