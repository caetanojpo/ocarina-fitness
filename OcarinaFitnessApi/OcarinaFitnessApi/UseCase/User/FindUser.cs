using OcarinaFitnessApi.Domain.Exception;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Domain.Repository;

namespace OcarinaFitnessApi.UseCase.User
{
    public class FindUser
    {
        private readonly UserRepository _repository;

        public FindUser(UserRepository repository)
        {
            _repository = repository;
        }

        public async Task<Domain.Model.User?> executeById(string id)
        {
            var user = await _repository.FindUserById(id);

            if (user == null)
            {
                throw new ObjectNotFoundException("User", id);
            }

            return user;
        }

        public async Task<IEnumerable<Domain.Model.User>> executeAll()
        {
            return await _repository.FindAll();
        }

        public async Task<Domain.Model.User?> executeByEmail(string email)
        {
            var user = await _repository.FindUserByEmail(email);

            return user;
        }
    }
}
