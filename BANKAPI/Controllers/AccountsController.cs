using BANKAPI.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BANKAPI.Controllers
{
    [ApiController]
    [Route("accounts")]
    [Authorize]
    public class AccountsController : ControllerBase
    {
        private readonly InMemoryStore Store;

        public AccountsController(InMemoryStore store)
        {
            Store = store;
        }

        [HttpGet]
        public IActionResult GetAccounts() => Ok(Store.Accounts);
    }
}
