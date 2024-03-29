using AutoMapper;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Infrastructure.Database.Entity;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Request.User;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Response.User;

namespace OcarinaFitnessApi.Infrastructure.Mapper
{
    public class UserMapper : Profile
    {
        public UserMapper()
        {
            CreateMap<UserEntity, User>();
            CreateMap<User, UserEntity>();
            CreateMap<UserCreateRequest, User>();
            CreateMap<User, UserReadResponse>();
            CreateMap<UserReadResponse, User>();
        }
    }
}
