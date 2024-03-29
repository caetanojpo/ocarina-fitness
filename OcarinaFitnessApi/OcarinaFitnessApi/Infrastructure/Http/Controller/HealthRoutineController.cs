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

        public HealthRoutineController(FindHealthRoutine find, IMapper mapper, UpdateHealthRoutine update)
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

        [HttpGet]
        public async Task<IEnumerable<HealthRoutineReadAllResponse>> FindAll([FromQuery] string? orderBy = "")
        {
            List<HealthRoutine> healthRoutines = (List<HealthRoutine>)await _find.executeAll(orderBy);
            return _mapper.Map<List<HealthRoutineReadAllResponse>>(healthRoutines);
        }

        [HttpPatch("consecutive/{id}")]
        public async Task<IActionResult> ChangeConsecutiveDays(Guid id, [FromBody] int days)
        {
            await _update.executeChangeDays(id, days);
            
            return NoContent();
        }
    }
}
