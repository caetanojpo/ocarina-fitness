using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OcarinaFitnessApi.Domain.Model;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Request;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Response;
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
        private readonly UpdateUser _update;

        public UserController(CreateUser create, FindUser find, IMapper mapper, UpdateUser update)
        {
            _create = create;
            _find = find;
            _mapper = mapper;
            _update = update;
        }

        [HttpPost]
        public async Task<IActionResult> Save([FromBody] UserCreateRequest userCreateRequest)
        {
            User user = _mapper.Map<User>(userCreateRequest);
            User createdUser = await _create.execute(user);
            UserReadResponse userReadResponse = _mapper.Map<UserReadResponse>(createdUser);
            return CreatedAtAction(nameof(FindById),
                new { id = createdUser.Id }, userReadResponse);

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> FindById(string id)
        {
            User user = await _find.executeById(id);
            UserReadResponse userReadResponse = _mapper.Map<UserReadResponse>(user);
            return Ok(userReadResponse);
        }

        [HttpGet]
        public async Task<IEnumerable<UserReadResponse>> FindAll()
        {
            List<User> users = (List<User>)await _find.executeAll();
            return _mapper.Map<List<UserReadResponse>>(users);
        }

        [HttpPatch("{id}/{newConsecutive}")]
        public async Task<IActionResult> ChangeConsecutive(string id, int newConsecutive)
        {
            User user = await _find.executeById(id);
            await _update.changeConsecutive(user, newConsecutive);  

            return NoContent();
        }
    }
}
