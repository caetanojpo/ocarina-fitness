using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Domain.Repository;

namespace OcarinaFitnessApi.Infrastructure.Database.Persistence.Repository
{
    public class ExerciseEntityRepository : ExerciseRepository
    {
        public Task<IEnumerable<Exercise>> FindAllExercises()
        {
            throw new NotImplementedException();
        }

        public Task<Exercise?> FindExerciseById(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<Exercise> SaveExercise(Exercise exercise)
        {
            throw new NotImplementedException();
        }

        public Task UpdateExercise()
        {
            throw new NotImplementedException();
        }
    }
}
