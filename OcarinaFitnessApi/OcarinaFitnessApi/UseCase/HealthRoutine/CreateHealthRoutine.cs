using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.UseCase.User;

namespace OcarinaFitnessApi.UseCase.HealthRoutine
{
    public class CreateHealthRoutine
    {
        private readonly HealthRoutineRepository _repository;
        private readonly FindHealthRoutine _find;
        private readonly ValidateConsecutiveDays _validateConsecutiveDays;

        public CreateHealthRoutine(HealthRoutineRepository repository, FindHealthRoutine find, ValidateConsecutiveDays validateConsecutiveDays)
        {
            _repository = repository;
            _find = find;
            _validateConsecutiveDays = validateConsecutiveDays;
        }

        public async Task<Domain.Model.HealthRoutine> execute(string userId, Domain.Model.Exercise exercise)
        {
            var healthRoutine = new Domain.Model.HealthRoutine(exercise.Calories, userId);

            healthRoutine.hasMinimumAchieved();

            if (healthRoutine.MinimumAchieved)
            {
                _validateConsecutiveDays.execute(userId);
            }

            var savedRoutine = await _repository.CreateHealthRoutine(healthRoutine);

            return savedRoutine;
        }

       
    }
}
