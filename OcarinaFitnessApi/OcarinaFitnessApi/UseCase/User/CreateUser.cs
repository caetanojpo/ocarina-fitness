using OcarinaFitnessApi.Domain.Exception;
using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.Infrastructure.Database.Entity;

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



            bool success = await _repository.SaveUser(user);
            if(success)
            {
                Domain.Model.User createdUser = await _repository.FindUserByUsername(user.UserName);
                return createdUser;
            }
            throw new BadRequestException("Something went wrong, please try again later");
        }
    }
}
