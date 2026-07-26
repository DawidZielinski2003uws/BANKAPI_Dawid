using BANKAPI.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BANKAPI.Controllers
{
    [ApiController]
    [Route("clients")]
    [Authorize]
    public class ClientsController : ControllerBase
    {
        private readonly InMemoryStore Store;

        public ClientsController(InMemoryStore store)
        {
            Store = store;
        }

        [HttpGet]
        public IActionResult GetClients() => Ok(Store.Clients);
    }
}
