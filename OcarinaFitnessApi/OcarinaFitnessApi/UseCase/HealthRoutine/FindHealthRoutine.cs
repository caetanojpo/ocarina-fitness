using OcarinaFitnessApi.Domain.Exception;
using OcarinaFitnessApi.Domain.Repository;

namespace OcarinaFitnessApi.UseCase.HealthRoutine
{
    public class FindHealthRoutine
    {
        private readonly HealthRoutineRepository _repository;

        public FindHealthRoutine(HealthRoutineRepository repository)
        {
            _repository = repository;
        }

        public async Task<Domain.Model.HealthRoutine?> executeById(Guid id)
        {
            var healthRoutine = await _repository.FindHealthRoutineById(id);

            if(healthRoutine == null)
            {
                throw new ObjectNotFoundException("Health Routine", id);
            }


            return healthRoutine;
        }

        public async Task<Domain.Model.HealthRoutine?> executeByUserId(Guid userId)
        {
            var healthRoutine = await _repository.FindHealthRoutineByUserId(userId);

            return healthRoutine;
        }

        public async Task<IEnumerable<Domain.Model.HealthRoutine>> executeAll(string? orderBy)
        {
            return await _repository.FindAllHealthRoutines(orderBy);
        }
    }
}
