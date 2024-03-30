using AutoMapper;
using OcarinaFitnessApi.Domain.Exception;
using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.Infrastructure.Database.Entity;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Response;

namespace OcarinaFitnessApi.UseCase.User
{
    public class LoginService
    {
        private readonly UserRepository _repository;
        private readonly FindUser _find;
        private readonly TokenService _token;
        private readonly IMapper _mapper;

        public LoginService(UserRepository repository, FindUser find, TokenService token, IMapper mapper)
        {
            _repository = repository;
            _find = find;
            _token = token;
            _mapper = mapper;
        }

        public async Task<Dictionary<string, object>> execute(string username, string password)
        {
            bool result = await _repository.Login(username, password);
            if (!result) {
                throw new BadRequestException("User not authenticated!");
            }

            Domain.Model.User user = await _repository.FindUserByUsername(username);

            UserEntity entity = _mapper.Map<UserEntity>(user);

            var token = _token.GenerateToken(entity);

            UserReadResponse readUser = _mapper.Map<UserReadResponse>(user);

            var response = new Dictionary<string, object>();
            
            response.Add("token", token);
            response.Add("user", readUser);
            return response;



        }
    }
}
