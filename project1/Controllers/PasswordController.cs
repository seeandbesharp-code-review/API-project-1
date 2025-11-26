using Microsoft.AspNetCore.Mvc;
using Model;
using Services;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordController : ControllerBase
    {
        private readonly IPasswordService _passwordService;
        public PasswordController(IPasswordService ip)
        {
            _passwordService = ip;
        }
        // POST api/<PasswordController>
        [HttpPost("pass")]
        
        public PassWord Post([FromBody] PassWord p)
        {
            return _passwordService.getStrengthByPassword(p);
        }
    }
}
