//Эта строчка подключает в ваш файл библиотеку с готовыми стандартными ответами сервера (HTTP-результатами).
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Services;
using ClassLibrary.Entities;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController: ControllerBase
    {
        private readonly AuthService _authService;

        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Log(User userdata) 
        {
            var user = await _authService.Login(userdata.Name,userdata.Role,userdata.Password);
            if (user == null)
                return Unauthorized("Неверные данные для входа");
            else
                return Ok(user);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User userdata) 
        {
            var registered = await _authService.Registration(userdata.Name, userdata.Password, userdata.Mail);
            
            return registered ? Ok("Успешная регистрация") : BadRequest("Уже существует");
            
        }

    }
}
