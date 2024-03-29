using OcarinaFitnessApi.Domain.Model;

namespace OcarinaFitnessApi.Domain.Repository
{
    public interface HealthRoutineInterface
    {
        Task<Exercise?> FindExerciseById(Guid id);
        Task<IEnumerable<Exercise>> FindAllExercises();
        Task<Exercise> SaveExercise(Exercise exercise);
        Task UpdateExercise();
    }
}
