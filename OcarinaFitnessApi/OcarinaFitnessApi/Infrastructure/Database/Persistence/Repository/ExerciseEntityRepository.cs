using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.Infrastructure.Database.Entity;
using OcarinaFitnessApi.Infrastructure.Database.Persistence.Context;

namespace OcarinaFitnessApi.Infrastructure.Database.Persistence.Repository
{
    public class ExerciseEntityRepository : ExerciseRepository
    {

        private readonly PgContext _context;
        private readonly IMapper _mapper;

        public ExerciseEntityRepository(PgContext pgContext, IMapper mapper)
        {
            _context = pgContext;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Exercise>> FindAllExercises()
        {
            List<ExerciseEntity> exerciseEntities = await _context.ExerciseEntities.ToListAsync();
            return _mapper.Map<List<Exercise>>(exerciseEntities);
        }

        public async Task<IEnumerable<Exercise>> FindExerciseByHealthRoutineId(Guid healthRoutineId)
        {
            List<ExerciseEntity> exerciseEntities = await _context.ExerciseEntities
                .Where(exercise => exercise.HealthRoutineId == healthRoutineId)
                .ToListAsync();

            return _mapper.Map<List<Exercise>>(exerciseEntities);
        }

        public async Task<Exercise?> FindExerciseById(Guid id)
        {
            ExerciseEntity? exerciseEntity = await _context.ExerciseEntities.FirstOrDefaultAsync(exercise => exercise.Id == id);
            return _mapper.Map<Exercise>(exerciseEntity);
        }

        public async Task<Exercise> CreateExercise(Exercise exercise)
        {
            ExerciseEntity exerciseEntity = _mapper.Map<ExerciseEntity>(exercise);
            await _context.ExerciseEntities.AddAsync(exerciseEntity);
            await _context.SaveChangesAsync();
            return _mapper.Map<Exercise>(exerciseEntity);
        }

        public async Task Save(Exercise exercise)
        {
            ExerciseEntity exerciseEntity = _mapper.Map<ExerciseEntity>(exercise);
            await _context.SaveChangesAsync();
        }


    }
}
