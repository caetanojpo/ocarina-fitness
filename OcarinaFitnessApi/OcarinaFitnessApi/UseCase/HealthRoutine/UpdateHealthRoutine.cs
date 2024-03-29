using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.UseCase.Exercise;

namespace OcarinaFitnessApi.UseCase.HealthRoutine
{
    public class UpdateHealthRoutine
    {
        private readonly HealthRoutineRepository _repository;
        private readonly FindHealthRoutine _find;
        private readonly ValidateConsecutiveDays _validateConsecutiveDays;

        public UpdateHealthRoutine(HealthRoutineRepository repository, FindHealthRoutine find, ValidateConsecutiveDays validateConsecutiveDays)
        {
            _repository = repository;
            _find = find;
            _validateConsecutiveDays = validateConsecutiveDays;
        }

        public async Task<Domain.Model.HealthRoutine> execute(Domain.Model.HealthRoutine foundHealthRoutine, Domain.Model.Exercise exercise)
        {

            foundHealthRoutine.TotalCaloriesBurned += exercise.Calories;

            var timeSpan = DateTime.UtcNow - foundHealthRoutine.UpdatedAt;

            if (!foundHealthRoutine.MinimumAchieved)
            {
                foundHealthRoutine.hasMinimumAchieved();
                await _validateConsecutiveDays.execute(foundHealthRoutine.UserId);
            }

            foundHealthRoutine.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateHealthRoutine(foundHealthRoutine);

            return foundHealthRoutine;
        }

        public async Task updateMinimumCalories(Guid id, double newMinimum) {


            Domain.Model.HealthRoutine routine = await _find.executeById(id);

      
            routine.MinimumDailyCaloriesToBurn = newMinimum;
            bool stillBeatingTheMinimum = routine.TotalCaloriesBurned > newMinimum;
            routine.MinimumAchieved = stillBeatingTheMinimum;

            await _repository.UpdateHealthRoutine(routine);

        }
    }
}
