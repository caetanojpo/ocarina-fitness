using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OcarinaFitnessApi.Domain.Exception;
using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.UseCase.Exercise;

namespace OcarinaFitnessApi.UseCase.HealthRoutine
{
    public class FindHealthRoutine
    {
        private readonly HealthRoutineRepository _repository;
        private readonly FindExercise _findExercise;

        public FindHealthRoutine(HealthRoutineRepository repository, FindExercise findExercise)
        {
            _repository = repository;
            this._findExercise = findExercise;
        }

        public async Task<Domain.Model.HealthRoutine?> executeById(Guid id)
        {
            var healthRoutine = await _repository.FindHealthRoutineById(id);

            if(healthRoutine == null)
            {
                throw new ObjectNotFoundException("Health Routine", id);
            }

            IEnumerable<Domain.Model.Exercise> exercises = await _findExercise.executeByHealthRoutineId(healthRoutine.Id);

            healthRoutine.Exercises = exercises;


            return healthRoutine;
        }

        public async Task<Domain.Model.HealthRoutine?> executeByUserId(string userId)
        {
            var healthRoutine = await _repository.FindHealthRoutineByUserId(userId);

            if (healthRoutine == null)
            {
                throw new ObjectNotFoundException("Health Routine", userId);
            }

            IEnumerable<Domain.Model.Exercise> exercises = await _findExercise.executeByHealthRoutineId(healthRoutine.Id);

            exercises.ToList().ForEach(x => x.CreatedAt = x.CreatedAt.ToLocalTime());

            healthRoutine.Exercises = exercises;

            return healthRoutine;
        }

        public async Task<Domain.Model.HealthRoutine?> executeByExercise(string userId, DateTime exerciseRegister)
        {
            var healthRoutine = await _repository.FindHealthRoutineByUserId(userId);

            return healthRoutine;
        }

        public async Task<IEnumerable<Domain.Model.HealthRoutine>> executeAll()
        {
            return await _repository.FindAllHealthRoutines();
        }
    }
}
