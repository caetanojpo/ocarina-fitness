using OcarinaFitnessApi.Domain.Exception;
using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.UseCase.User;

namespace OcarinaFitnessApi.UseCase.HealthRoutine
{
    public class UpdateHealthRoutine
    {
        private readonly HealthRoutineRepository _repository;
        private readonly FindHealthRoutine _find;
        private readonly FindUser _findUser;

        public UpdateHealthRoutine(HealthRoutineRepository repository, FindHealthRoutine find, FindUser findUser)
        {
            _repository = repository;
            _find = find;
            _findUser = findUser;
        }

        public async Task<Domain.Model.HealthRoutine> executeByExercise(Domain.Model.HealthRoutine foundHealthRoutine, Domain.Model.Exercise exercise)
        {
            
            foundHealthRoutine.TotalCaloriesBurned += exercise.Calories;

            var timeSpan = DateTime.UtcNow - foundHealthRoutine.UpdatedAt;
            var daysFromLastUpdate = timeSpan.TotalDays;

            if (daysFromLastUpdate >= 1 && daysFromLastUpdate < 2)
            {
                foundHealthRoutine.ConsecutiveDays++;
            } else if (daysFromLastUpdate >= 2)
            {
                foundHealthRoutine.ConsecutiveDays = 0;
            }

            foundHealthRoutine.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateHealthRoutine(foundHealthRoutine);

            return foundHealthRoutine;
        }
        public async Task executeSave(Domain.Model.HealthRoutine foundHealthRoutine )
        {
            await _repository.UpdateHealthRoutine(foundHealthRoutine);
        }

        public async Task executeChangeDays(Guid id, int days)
        {
            await _repository.ChangeConsecutiveDays(id, days);
        }
    }
}
