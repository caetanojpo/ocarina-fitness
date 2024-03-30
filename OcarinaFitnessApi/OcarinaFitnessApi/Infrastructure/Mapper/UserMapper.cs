using AutoMapper;
using Microsoft.AspNetCore.Identity;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Infrastructure.Database.Entity;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Request;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Response;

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
            CreateMap<IdentityResult, UserEntity>();
            CreateMap<IdentityResult, User>();
        }
    }
}
