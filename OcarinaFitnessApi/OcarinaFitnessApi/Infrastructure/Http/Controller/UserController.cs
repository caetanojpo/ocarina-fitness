using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Request.User;
using OcarinaFitnessApi.UseCase.User;

namespace OcarinaFitnessApi.Infrastructure.Http.Controller
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : ControllerBase
    {

        private readonly CreateUser _create;
        private readonly FindUser _find;
        private readonly IMapper _mapper;

        public UserController(CreateUser create, FindUser find, IMapper mapper)
        {
            _create = create;
            _find = find;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] UserCreateRequest userCreateRequest)
        {
            User user = _mapper.Map<User>(userCreateRequest);
            await _create.execute(user);
            return CreatedAtAction(nameof(FindById),
                new { id = user.Id }, user);

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> FindById(Guid id)
        {
            User user = await _find.executeById(id);
            return Ok(user);
        }
    }
}
