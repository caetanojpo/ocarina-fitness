using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Request;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Response;
using OcarinaFitnessApi.UseCase.Exercise;

namespace OcarinaFitnessApi.Infrastructure.Http.Controller
{
    [ApiController]
    [Route("[controller]")]
    public class ExerciseController : ControllerBase
    {

        private readonly CreateExercise _create;
        private readonly FindExercise _find;
        private readonly IMapper _mapper;

        public ExerciseController(CreateExercise create, FindExercise find, IMapper mapper)
        {
            _create = create;
            _find = find;
            _mapper = mapper;
        }

        [HttpPost("{userId}")]
        public async Task<IActionResult> Save(string userId, [FromBody] ExerciseCreateRequest exerciseCreateRequest)
        {
            Exercise exercise = _mapper.Map<Exercise>(exerciseCreateRequest);
            Exercise createdExercise = await _create.execute(userId, exercise);
            ExerciseReadResponse exerciseReadResponse = _mapper.Map<ExerciseReadResponse>(createdExercise);
            return CreatedAtAction(nameof(FindById),
                new { id = createdExercise.Id }, exerciseReadResponse);

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> FindById(Guid id)
        {
            Exercise exercise = await _find.executeById(id);
            ExerciseReadResponse exerciseReadResponse = _mapper.Map<ExerciseReadResponse>(exercise);
            return Ok(exerciseReadResponse);
        }
        [HttpGet("healthroutine/{healthRoutineId}")]
        public async Task<IEnumerable<ExerciseReadResponse>> FindByHealthRoutineId(Guid healthRoutineId)
        {
            List<Exercise> exercises = (List<Exercise>)await _find.executeByHealthRoutineId(healthRoutineId);
            return _mapper.Map<List<ExerciseReadResponse>>(exercises);
        }

        [HttpGet]
        public async Task<IEnumerable<ExerciseReadResponse>> FindAll()
        {
            List<Exercise> exercises = (List<Exercise>)await _find.executeAll();
            return _mapper.Map<List<ExerciseReadResponse>>(exercises);
        }
    }
}
