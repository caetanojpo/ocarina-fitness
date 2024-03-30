using OcarinaFitnessApi.UseCase.User;

namespace OcarinaFitnessApi.UseCase.HealthRoutine
{
    public class ValidateConsecutiveDays
    {
        private readonly FindHealthRoutine _find;
        private readonly FindUser _findUser;
        private readonly UpdateUser _updateUser;

        public ValidateConsecutiveDays(FindHealthRoutine find, FindUser findUser, UpdateUser updateUser)
        {
            _find = find;
            _findUser = findUser;
            _updateUser = updateUser;
        }

        public async Task execute(string userId)
        {

            IEnumerable<Domain.Model.HealthRoutine> healthRoutines = await _find.executeAll();
            var lastRegister = healthRoutines.Last();

            if (lastRegister.MinimumAchieved)
            {
                Domain.Model.User user = await _findUser.executeById(userId);
                await _updateUser.updateConsecutiveDays(user);
            }

        }
    }
}
