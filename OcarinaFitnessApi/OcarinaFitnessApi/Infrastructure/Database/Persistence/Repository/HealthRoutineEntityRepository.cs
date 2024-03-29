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

        public async Task ChangeConsecutiveDays(Guid id, int days)
        {
            HealthRoutineEntity? healthRoutineEntity = await _context.HealthRoutineEntities.FirstOrDefaultAsync(healthRoutine => healthRoutine.Id == id);
            healthRoutineEntity.ConsecutiveDays = days;
            _context.SaveChanges();
        }

        public async Task<IEnumerable<HealthRoutine>> FindAllHealthRoutines(string? orderBy)
        {

            List<HealthRoutineEntity> healthRoutineEntities = await _context.HealthRoutineEntities
                .OrderByDescending(hr => orderBy == "calories" ? hr.TotalCaloriesBurned : hr.ConsecutiveDays).ToListAsync();
            return _mapper.Map<List<HealthRoutine>>(healthRoutineEntities);
        }

        public async Task<HealthRoutine?> FindHealthRoutineById(Guid id)
        {
            HealthRoutineEntity? healthRoutineEntity = await _context.HealthRoutineEntities.FirstOrDefaultAsync(healthRoutine => healthRoutine.Id == id);
            return _mapper.Map<HealthRoutine>(healthRoutineEntity);
        }

        public async Task<HealthRoutine?> FindHealthRoutineByUserId(Guid userId)
        {
            HealthRoutineEntity? healthRoutineEntity = await _context.HealthRoutineEntities
                .FirstOrDefaultAsync(healthRoutine => healthRoutine.UserId == userId);
            return _mapper.Map<HealthRoutine>(healthRoutineEntity);
        }

        public async Task<HealthRoutine> SaveHealthRoutine(HealthRoutine healthRoutine)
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
