using Asp.Versioning;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Portal.Models;
using Portal.Services;
using System.Security.Claims;

namespace Portal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiVersion(1.0)]
    public class LoginController : Controller
    {
        private readonly SecurityProvider securityProvider;
        private readonly UserDatabase userDatabase;

        public LoginController(SecurityProvider securityProvider, UserDatabase userDatabase)
        {
            this.securityProvider = securityProvider;
            this.userDatabase = userDatabase;
        }

        //Post request for logging in
        [HttpPost]
        public IActionResult Post([FromBody] UserModel userModel)
        {
            //Makes sure username and password were given
            if (userModel == null ||
                string.IsNullOrEmpty(userModel.Username) ||
                string.IsNullOrEmpty(userModel.Password))
            {
                return BadRequest(new { message = "Username and password required" });
            }

            //Checks if username exists
            if (!userDatabase.checkUsername(userModel.Username))
            {
                return Unauthorized(new { message = "Invalid Username/Password" });
            }

            //Checks if password given matches correct password
            if (!userDatabase.checkPassword(userModel.Username, userModel.Password))
            {
                return Unauthorized(new { message = "Invalid Username/Password" });
            }

            //Creates new token and returns
            var claims = new List<Claim>() { new Claim("username", userModel.Username) };
            var token = securityProvider.GetToken(claims);

            return Ok(new { Token = token });
        }
    }
}
