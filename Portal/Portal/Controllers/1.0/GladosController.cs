using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Portal.Filters;
using Portal.Services;

namespace Portal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiVersion(1.0)]
    [ServiceFilter(typeof(AuthorizationFilter))]
    public class GladosController : Controller
    {
        private readonly GladosService gladosService;
        private readonly SecurityProvider securityProvider;

        public GladosController(GladosService gladosService, SecurityProvider securityProvider)
        {
            this.gladosService = gladosService;
            this.securityProvider = securityProvider;
        }

        //Returns a glados quote
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { quote = gladosService.GetRandomQuote() });
        }
    }
}
