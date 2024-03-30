using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.Infrastructure.Database.Entity;
using OcarinaFitnessApi.Infrastructure.Database.Persistence.Context;

namespace OcarinaFitnessApi.Infrastructure.Database.Persistence.Repository
{
    public class HealthRoutineEntityRepository : HealthRoutineRepository
    {

        private readonly PgContext _context;
        private readonly IMapper _mapper;

        public HealthRoutineEntityRepository(PgContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<HealthRoutine>> FindAllHealthRoutines()
        {

            List<HealthRoutineEntity> healthRoutineEntities = await _context.HealthRoutineEntities
                .OrderByDescending(hr => hr.TotalCaloriesBurned).ToListAsync();
            return _mapper.Map<List<HealthRoutine>>(healthRoutineEntities);
        }

        public async Task<HealthRoutine?> FindHealthRoutineByExercise(string userId, DateTime exerciseRegister)
        {
            HealthRoutineEntity? healthRoutineEntity = await _context.HealthRoutineEntities.Where(hr => hr.UserId == userId)
                .FirstOrDefaultAsync(hr => hr.CreatedAt.Date == exerciseRegister.Date);
            return _mapper.Map<HealthRoutine>(healthRoutineEntity);
        }

        public async Task<HealthRoutine?> FindHealthRoutineById(Guid id)
        {
            HealthRoutineEntity? healthRoutineEntity = await _context.HealthRoutineEntities.FirstOrDefaultAsync(healthRoutine => healthRoutine.Id == id);
            return _mapper.Map<HealthRoutine>(healthRoutineEntity);
        }

        public async Task<HealthRoutine?> FindHealthRoutineByUserId(string userId)
        {
            HealthRoutineEntity? healthRoutineEntity = await _context.HealthRoutineEntities
                .FirstOrDefaultAsync(healthRoutine => healthRoutine.UserId == userId);
            return _mapper.Map<HealthRoutine>(healthRoutineEntity);
        }

        public async Task<HealthRoutine> CreateHealthRoutine(HealthRoutine healthRoutine)
        {
            HealthRoutineEntity healthRoutineEntity = _mapper.Map<HealthRoutineEntity>(healthRoutine);
            await _context.HealthRoutineEntities.AddAsync(healthRoutineEntity);
            await _context.SaveChangesAsync();
            return _mapper.Map<HealthRoutine>(healthRoutineEntity);
        }

        public async Task UpdateHealthRoutine(HealthRoutine healthRoutine)
        {
            HealthRoutineEntity entity = await _context.HealthRoutineEntities.FirstOrDefaultAsync(hr => hr.Id == healthRoutine.Id);
            _mapper.Map(healthRoutine, entity);
            await _context.SaveChangesAsync();
        }


    }
}
