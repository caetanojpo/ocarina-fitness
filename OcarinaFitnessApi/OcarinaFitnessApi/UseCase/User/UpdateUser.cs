using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.Infrastructure.Database.Entity;

namespace OcarinaFitnessApi.UseCase.User
{
    public class UpdateUser
    {
        private readonly UserRepository _repository;
        private readonly FindUser _find;

        public UpdateUser(UserRepository repository, FindUser find)
        {
            _repository = repository;
            _find = find;
        }

        public async Task<Domain.Model.User> updateConsecutiveDays(Domain.Model.User user)
        {
            user.ConsecutiveDays++;
            await _repository.UpdateUser(user);
            return user;
        }

        public async Task<Domain.Model.User> subtractConsecutiveDays(Domain.Model.User user)
        {

            user.ConsecutiveDays = user.ConsecutiveDays > 0 ? user.ConsecutiveDays - 1 : 0;
            await _repository.UpdateUser(user);
            return user;
        }

        public async Task<Domain.Model.User> changeConsecutive(Domain.Model.User user, int newConsecutive)
        {
            user.ConsecutiveDays = newConsecutive;
            await _repository.UpdateUser(user);
            return user;
        }
    }
}
