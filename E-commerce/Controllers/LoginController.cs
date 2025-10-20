using E_commerce.AppDb;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly AuthSirvice _authService;
        private readonly AppDbContext _context;
        public LoginController(AuthSirvice authService, AppDbContext context)
        {
            _authService = authService;
            _context = context;
        }
        [HttpPost("login")]

        public async Task<IActionResult> Login(string Email, string Password)
        {
          var user =  _context.customers.FirstOrDefault(u => u.Email == Email && u.Password== Password );
            if(user == null)
            {
                return Unauthorized("Invalid Credentials");

            }
            var l =  _authService.Geneeratetoken();
            return Ok("Login Success");
        }
    }
}
