using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceManagement.Core.Area.Login;
using ServiceManagement.Core.Model.Login;

namespace CustomerManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private IloginInterface _loginService;
        public LoginController(IloginInterface loginService)
        {
            _loginService = loginService;
        }

        [HttpPost]
        [Route("Login")]
        public IActionResult Login(LoginDTO loginDTO)
        {
            if (!string.IsNullOrWhiteSpace(loginDTO.Username) && !string.IsNullOrWhiteSpace(loginDTO.Password))
            {
                var result = _loginService.ValidateUser(loginDTO);

                if (string.IsNullOrEmpty(result.Token))
                {
                    return BadRequest("Invalid credentials");
                }

                return Ok(new JWTReturns { token = result.Token });
            }

            return BadRequest();
        }

        [HttpGet("GetUserName")]
        public async Task<ActionResult> GetUserName(int Id)
        {
            var result = await _loginService.GetUserName(Id);
            return Ok(result);
        }

        [HttpPost("SimpleLogin")]
        public async Task<ActionResult> SimpleLogin([FromBody] LoginDTO loginDTO)
        {
            try
            {
                var result = await _loginService.SimpleLogin(loginDTO);
                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }

        }
    }
    public class JWTReturns
    {
        public string token { get; set; } = string.Empty;
    }



}
