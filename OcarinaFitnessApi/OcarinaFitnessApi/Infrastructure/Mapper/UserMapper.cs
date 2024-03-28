using AutoMapper;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Infrastructure.Database.Entity;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Request.User;

namespace OcarinaFitnessApi.Infrastructure.Mapper
{
    public class UserMapper : Profile
    {
        public UserMapper()
        {
            CreateMap<UserEntity, User>();
            CreateMap<User, UserEntity>();
            CreateMap<UserCreateRequest, User>();
        }
    }
}
