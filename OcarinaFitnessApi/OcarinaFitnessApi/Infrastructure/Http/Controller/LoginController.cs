using AutoMapper;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using OcarinaFitnessApi.Infrastructure.Http.Dto.Request;
using OcarinaFitnessApi.UseCase.User;

namespace OcarinaFitnessApi.Infrastructure.Http.Controller
{
    [ApiController]
    [Route("[controller]")]
    public class LoginController : ControllerBase
    {

        private LoginService _login;
        private IMapper _mapper;

        public LoginController(LoginService login, IMapper mapper)
        {
            _login = login;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> login(LoginDataRequest request)
        {
           var response = await _login.execute(request.Username, request.Password);

            return Ok(response);
        }
    }
}
