using Microsoft.AspNetCore.Mvc;
using ServerAPI.Models;

namespace ServerAPI.Controllers
{
    [ApiController]
    [Route("api/server-state")]
    public class ServerStateController(ILogger<ServerStateModel> logger) : ControllerBase
    {
        private readonly ILogger<ServerStateModel> _logger = logger;

        [HttpGet]
        public ActionResult<ServerStateModel> Get()
        {
            //_logger.LogInformation($"Server state: ok");

            return Ok();
        }
    }
}
