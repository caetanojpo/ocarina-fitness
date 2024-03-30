using Microsoft.EntityFrameworkCore.Metadata.Internal;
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
        private readonly FindUser _findUser;
        private readonly UpdateUser _updateUser;
        private readonly CreateHealthRoutine _createHealthRoutine;
        private readonly UpdateHealthRoutine _updateHealthRoutine;

        public CreateExercise(ExerciseRepository repository, FindHealthRoutine findHealthRoutine, FindUser findUser,UpdateUser updateUser, CreateHealthRoutine createHealthRoutine, UpdateHealthRoutine updateHealthRoutine)
        {
            _repository = repository;
            _findHealthRoutine = findHealthRoutine;
            _findUser = findUser;
            _updateUser = updateUser;
            _createHealthRoutine = createHealthRoutine;
            _updateHealthRoutine = updateHealthRoutine;
        }

        public async Task<Domain.Model.Exercise> execute(string userId, Domain.Model.Exercise exercise)
        {
            await _findUser.executeById(userId);


            var checkHealthRoutine  = await _findHealthRoutine.executeByExercise(userId, exercise.CreatedAt);

            var healthRoutine = checkHealthRoutine == null ? 
                await _createHealthRoutine.execute(userId, exercise) : 
                await _updateHealthRoutine.execute(checkHealthRoutine, exercise);

            exercise.HealthRoutineId = healthRoutine.Id;

            var savedExercise = await _repository.CreateExercise(exercise);

            return savedExercise;
        }

    }
}
