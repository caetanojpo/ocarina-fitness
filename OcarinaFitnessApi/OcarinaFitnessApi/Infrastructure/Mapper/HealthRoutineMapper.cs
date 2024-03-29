using AutoMapper;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Infrastructure.Database.Entity;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Request;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Response;

namespace OcarinaFitnessApi.Infrastructure.Mapper
{
    public class HealthRoutineMapper : Profile
    {
        public HealthRoutineMapper()
        {
            CreateMap<HealthRoutineEntity, HealthRoutine>();
            CreateMap<HealthRoutine, HealthRoutineEntity>();
            CreateMap<HealthRoutineCreateRequest, HealthRoutine>();
            CreateMap<HealthRoutine, HealthRoutineReadResponse>();
            CreateMap<HealthRoutine, HealthRoutineReadAllResponse>();
        }
    }
}
