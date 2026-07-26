using BANKAPI.Data;
using BANKAPI.Model;
using BANKAPI.Services;

namespace BANKAPI.Endpoints
{
    public static class TransactionEndpoints
    {
        public static void MapTransactionEndpoints(this WebApplication app)
        {
            app.MapPost("/transactions", async (
                Transaction tx,
                InMemoryStore store,
                PartnerAuthService partnerAuth) =>
            {
                var fromAccount = store.Accounts.FirstOrDefault(a => a.AccountNumber == tx.FromAccountId);
                if (fromAccount is null)
                    return Results.NotFound("Nie znaleziono konta źródłowego.");

                if (fromAccount.Balance < tx.Amount)
                    return Results.BadRequest("Za mało środków na koncie.");

                tx.Id = store.GetNextTransactionId();
                tx.Date = DateTime.UtcNow;

                var toAccount = store.Accounts.FirstOrDefault(a => a.AccountNumber == tx.ToAccountId);

                fromAccount.Balance -= tx.Amount;
                store.Transactions.Add(tx);

                if (toAccount is not null)
                {
                    toAccount.Balance += tx.Amount;
                    return Results.Ok(new { saved = tx, forwardedToPartner = false, note = "Przelew wewnętrzny" });
                }

                try
                {
                    var client = await partnerAuth.GetAuthenticatedClientAsync();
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
                        store.Transactions.Remove(tx);
                        return Results.BadRequest($"API partnera odrzuciło transakcję (HTTP {(int)response.StatusCode}).");
                    }

                    return Results.Ok(new { saved = tx, forwardedToPartner = true });
                }
                catch (HttpRequestException)
                {
                    fromAccount.Balance += tx.Amount;
                    store.Transactions.Remove(tx);
                    return Results.BadRequest("Nie udało się połączyć z API partnera.");
                }
                catch (Exception ex)
                {
                    fromAccount.Balance += tx.Amount;
                    store.Transactions.Remove(tx);
                    return Results.BadRequest($"Błąd komunikacji z API partnera: {ex.Message}");
                }
            }).RequireAuthorization();

            app.MapGet("/transactions", (InMemoryStore store) => store.Transactions)
               .RequireAuthorization();

            app.MapPost("/transaction", (Transaction incoming, InMemoryStore store) =>
            {
                var receiver = store.Accounts.FirstOrDefault(a => a.AccountNumber == incoming.ToAccountId);
                if (receiver is null)
                    return Results.NotFound("Nie znaleziono konta odbiorcy.");

                incoming.Id = store.GetNextTransactionId();
                incoming.Date = DateTime.UtcNow;

                receiver.Balance += incoming.Amount;
                store.Transactions.Add(incoming);

                return Results.Ok(new { received = incoming });
            }).RequireAuthorization();
        }
    }
}
