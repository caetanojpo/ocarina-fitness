using AutoMapper;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Infrastructure.Database.Entity;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Request;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Response;

namespace OcarinaFitnessApi.Infrastructure.Mapper
{
    public class ExerciseMapper : Profile
    {
        public ExerciseMapper()
        {
            CreateMap<ExerciseEntity, Exercise>();
            CreateMap<Exercise, ExerciseEntity>();
            CreateMap<ExerciseCreateRequest, Exercise>();
            CreateMap<Exercise, ExerciseReadResponse>();
            CreateMap<ExerciseReadResponse, Exercise>();
            CreateMap<ExerciseReadHealthRoutineResponse, Exercise>();
            CreateMap<Exercise, ExerciseReadHealthRoutineResponse>();
        }
    }
}
