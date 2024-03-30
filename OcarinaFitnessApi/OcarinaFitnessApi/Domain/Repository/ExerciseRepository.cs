using OcarinaFitnessApi.Domain.Model;

namespace OcarinaFitnessApi.Domain.Repository
{
    public interface ExerciseRepository
    {
        Task<Exercise?> FindExerciseById(Guid id);
        Task<IEnumerable<Exercise>> FindExerciseByHealthRoutineId(Guid healthRoutineId);
        Task<IEnumerable<Exercise>> FindAllExercises();
        Task<Exercise> CreateExercise(Exercise exercise);
        Task Save(Exercise exercise);
    }
}
