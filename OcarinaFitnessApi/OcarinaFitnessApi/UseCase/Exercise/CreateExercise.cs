using OcarinaFitnessApi.Domain.Exception;
using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.UseCase.HealthRoutine;
using OcarinaFitnessApi.UseCase.User;

namespace OcarinaFitnessApi.UseCase.Exercise
{
    public class CreateExercise
    {
        private readonly ExerciseRepository _repository;
        private readonly FindHealthRoutine _findHealthRoutine;
        private readonly CreateHealthRoutine _createHealthRoutine;
        private readonly UpdateHealthRoutine _updateHealthRoutine;
        private readonly FindUser _findUser;

        public CreateExercise(ExerciseRepository repository, FindHealthRoutine findHealthRoutine, CreateHealthRoutine createHealthRoutine, UpdateHealthRoutine updateHealthRoutine, FindUser findUser)
        {
            _repository = repository;
            _findHealthRoutine = findHealthRoutine;
            _createHealthRoutine = createHealthRoutine;
            _updateHealthRoutine = updateHealthRoutine;
            _findUser = findUser;
        }

        public async Task<Domain.Model.Exercise> execute(Guid userId, Domain.Model.Exercise exercise)
        {
            await _findUser.executeById(userId);

            var checkHealthRoutine  = await _findHealthRoutine.executeByUserId(userId);

            var healthRoutine = checkHealthRoutine == null ? 
                await _createHealthRoutine.execute(userId, exercise) : 
                await _updateHealthRoutine.executeByExercise(checkHealthRoutine, exercise);

            exercise.HealthRoutineId = healthRoutine.Id;

            var savedExercise = await _repository.SaveExercise(exercise);


            return savedExercise;


        }

    }
}
