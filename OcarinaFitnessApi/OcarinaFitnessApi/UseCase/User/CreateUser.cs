using OcarinaFitnessApi.Domain.Exception;
using OcarinaFitnessApi.Domain.Repository;

namespace OcarinaFitnessApi.UseCase.User
{
    public class CreateUser
    {
        private readonly UserRepository _repository;
        private readonly FindUser _find;

        public CreateUser(UserRepository repository, FindUser find)
        {
            _repository = repository;
            _find = find;
        }

        public async Task<Domain.Model.User> execute(Domain.Model.User user)
        {
            var checkUserExistence = await _find.executeByEmail(user.Email);

            if (checkUserExistence != null)
            {
                throw new BadRequestException($"An User with the informed e-mail is already registered: " + user.Email);
            }

            user.CreatedAt = DateTime.Now.ToUniversalTime();
            user.UpdatedAt = DateTime.Now.ToUniversalTime();

            return await _repository.SaveUser(user);
        }
    }
}
