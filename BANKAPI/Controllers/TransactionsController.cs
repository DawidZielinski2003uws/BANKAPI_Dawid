using BANKAPI.Data;
using BANKAPI.Model;
using BANKAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BANKAPI.Controllers
{
    [ApiController]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly InMemoryStore Store;
        private readonly PartnerAuthService PartnerAuth;

        public TransactionsController(InMemoryStore store, PartnerAuthService partnerAuth)
        {
            Store = store;
            PartnerAuth = partnerAuth;
        }
        [HttpPost("/transactions")]
        public async Task<IActionResult> SendTransaction([FromBody] Transaction tx)
        {
            var fromAccount = Store.Accounts.FirstOrDefault(a => a.AccountNumber == tx.FromAccountId);
            if (fromAccount is null)
                return NotFound("Nie znaleziono konta źródłowego.");

            if (fromAccount.Balance < tx.Amount)
                return BadRequest("Za mało środków na koncie.");

            tx.Id = Store.GetNextTransactionId();
            tx.Date = DateTime.UtcNow;

            var toAccount = Store.Accounts.FirstOrDefault(a => a.AccountNumber == tx.ToAccountId);

            fromAccount.Balance -= tx.Amount;
            Store.Transactions.Add(tx);

            if (toAccount is not null)
            {
                toAccount.Balance += tx.Amount;
                return Ok(new { saved = tx, forwardedToPartner = false, note = "Przelew wewnętrzny" });
            }

            
            try
            {
                var client = await PartnerAuth.GetAuthenticatedClientAsync();
                const string receivePath = "api/transaction/receive";

                var payload = new
                {
                    fromAccountId = tx.FromAccountId,
                    toAccountId = tx.ToAccountId,
                    amount = tx.Amount
                };

                var response = await client.PostAsJsonAsync(receivePath, payload);

                if (!response.IsSuccessStatusCode)
                {
                    fromAccount.Balance += tx.Amount;
                    Store.Transactions.Remove(tx);
                    return BadRequest($"API partnera odrzuciło transakcję (HTTP {(int)response.StatusCode}).");
                }

                return Ok(new { saved = tx, forwardedToPartner = true });
            }
            catch (HttpRequestException)
            {
                fromAccount.Balance += tx.Amount;
                Store.Transactions.Remove(tx);
                return BadRequest("Nie udało się połączyć z API partnera.");
            }
            catch (Exception ex)
            {
                fromAccount.Balance += tx.Amount;
                Store.Transactions.Remove(tx);
                return BadRequest($"Błąd komunikacji z API partnera: {ex.Message}");
            }
        }

        [HttpGet("/transactions")]
        public IActionResult GetTransactions() => Ok(Store.Transactions);

        [HttpPost("/transaction")]
        public IActionResult ReceiveTransaction([FromBody] Transaction incoming)
        {
            var receiver = Store.Accounts.FirstOrDefault(a => a.AccountNumber == incoming.ToAccountId);
            if (receiver is null)
                return NotFound("Nie znaleziono konta odbiorcy.");

            incoming.Id = Store.GetNextTransactionId();
            incoming.Date = DateTime.UtcNow;

            receiver.Balance += incoming.Amount;
            Store.Transactions.Add(incoming);

            return Ok(new { transactionStatus = 1 });
        }
    }
}
