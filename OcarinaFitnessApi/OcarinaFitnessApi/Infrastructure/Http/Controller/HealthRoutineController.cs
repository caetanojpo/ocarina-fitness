using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Request;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Response;
using OcarinaFitnessApi.Infrastructure.Mapper;
using OcarinaFitnessApi.UseCase.Exercise;
using OcarinaFitnessApi.UseCase.HealthRoutine;

namespace OcarinaFitnessApi.Infrastructure.Http.Controller
{
    [ApiController]
    [Route("[controller]")]
    public class HealthRoutineController : ControllerBase
    {

        private readonly FindHealthRoutine _find;
        private readonly UpdateHealthRoutine _update;
        private readonly IMapper _mapper;

        public HealthRoutineController(FindHealthRoutine find, UpdateHealthRoutine update, IMapper mapper)
        {
            _find = find;
            _mapper = mapper;
            _update = update;
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> FindById(Guid id)
        {
            HealthRoutine healthRoutine = await _find.executeById(id);
            HealthRoutineReadResponse healthRoutineReadResponse = _mapper.Map<HealthRoutineReadResponse>(healthRoutine);
            return Ok(healthRoutineReadResponse);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> FindByUserId(string userId)
        {
            HealthRoutine healthRoutine = await _find.executeByUserId(userId);
            HealthRoutineReadResponse healthRoutineReadResponse = _mapper.Map<HealthRoutineReadResponse>(healthRoutine);
            return Ok(healthRoutineReadResponse);
        }

        [HttpGet]
        public async Task<IEnumerable<HealthRoutineReadAllResponse>> FindAll()
        {
            List<HealthRoutine> healthRoutines = (List<HealthRoutine>)await _find.executeAll();
            return _mapper.Map<List<HealthRoutineReadAllResponse>>(healthRoutines);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateMinimumCaloriesBurn(Guid id, [FromBody] HealthRoutineUpdateMinimumCaloriesRequest healthRoutineData)
        {
            double newMinimum = healthRoutineData.NewMinimum;
            await _update.updateMinimumCalories(id, newMinimum);
            return NoContent();
        }

    }
}
