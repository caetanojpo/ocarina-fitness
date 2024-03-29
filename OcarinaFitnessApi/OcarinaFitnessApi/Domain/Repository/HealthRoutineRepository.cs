using OcarinaFitnessApi.Domain.Model;

namespace OcarinaFitnessApi.Domain.Repository
{
    public interface HealthRoutineRepository
    {
        Task<HealthRoutine?> FindHealthRoutineById(Guid id);
        Task<HealthRoutine?> FindHealthRoutineByUserId(Guid userId);
        Task<HealthRoutine?> FindHealthRoutineByExercise(Guid userId, DateTime exerciseRegister);
        Task<IEnumerable<HealthRoutine>> FindAllHealthRoutines();
        Task<HealthRoutine> CreateHealthRoutine(HealthRoutine healthRoutine);
        Task UpdateHealthRoutine(HealthRoutine healthRoutine);


    }
}
