using AutoMapper;
using OcarinaFitnessApi.Domain.Exception;
using OcarinaFitnessApi.Domain.Repository;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Request;
using OcarinaFitnessApi.UseCase.User;

namespace OcarinaFitnessApi.UseCase.HealthRoutine
{
    public class CreateHealthRoutine
    {
        private readonly HealthRoutineRepository _repository;
        private readonly FindHealthRoutine _find;
        private readonly FindUser _findUser;

        public CreateHealthRoutine( HealthRoutineRepository repository, FindHealthRoutine find, FindUser findUser)
        {
            _repository = repository;
            _find = find;
            _findUser = findUser;
        }

        public async Task<Domain.Model.HealthRoutine> execute(Guid userId, Domain.Model.Exercise exercise)
        {
            var checkUserExistence = await _findUser.executeById(userId);

            if (checkUserExistence == null)
            {
                throw new ObjectNotFoundException("User", userId);
            } 

            var checkHealthRoutineExistence = await _find.executeByUserId(exercise.HealthRoutineId);
            
            if(checkHealthRoutineExistence != null) {
                throw new BadRequestException("Health Routine already registered: " + checkHealthRoutineExistence.Id);
            }

            var healthRoutine = new Domain.Model.HealthRoutine(exercise.Calories, userId);

            return await _repository.SaveHealthRoutine(healthRoutine) ;

        }
    }
}
