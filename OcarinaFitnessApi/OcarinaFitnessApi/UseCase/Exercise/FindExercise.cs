using OcarinaFitnessApi.Domain.Exception;
using OcarinaFitnessApi.Domain.Repository;

namespace OcarinaFitnessApi.UseCase.Exercise
{
    public class FindExercise
    {
        private readonly ExerciseRepository _repository;

        public FindExercise(ExerciseRepository repository)
        {
            _repository = repository;
        }

        public async Task<Domain.Model.Exercise?> executeById(Guid id)
        {
            var exercise = await _repository.FindExerciseById(id);

            if (exercise == null)
            {
                throw new ObjectNotFoundException("Exercise", id);
            }

            return exercise;
        }

        public async Task<IEnumerable<Domain.Model.Exercise>> executeByHealthRoutineId(Guid healthRoutineId)
        {
            IEnumerable<Domain.Model.Exercise> exercises = await _repository.FindExerciseByHealthRoutineId(healthRoutineId);


            return exercises.ToList();
        }

        public async Task<IEnumerable<Domain.Model.Exercise>> executeAll()
        {
            return await _repository.FindAllExercises();
        }
    }
}
