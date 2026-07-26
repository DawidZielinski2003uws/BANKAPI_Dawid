using BANKAPI.Model;

namespace BANKAPI.Data
{
    public class InMemoryStore
    {
        public List<Client> Clients { get; } = new()
    {
        new Client { Id = 1, Name = "Jan Kowalski" }
    };

        public List<Account> Accounts { get; } = new()
    {
        new Account { Id = 1, AccountNumber = "10000000000000000000000001", ClientId = 1, Balance = 1000m, Currency = "PLN" }
    };

        public List<Transaction> Transactions { get; } = new();

        private int _nextTransactionId = 1;

        public int GetNextTransactionId() => _nextTransactionId++;
    }
}
