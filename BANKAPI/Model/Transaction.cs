namespace BANKAPI.Model
{
    public class Transaction
    {
        public int Id { get; set; }
        public string FromAccountId { get; set; } = "";
        public string ToAccountId { get; set; } = "";
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "PLN";
        public DateTime Date { get; set; } = DateTime.UtcNow;
    }

    public record LoginRequest(string Username, string Password);

    public record LoginResponse(string AccessToken);

    public record PartnerLoginResponse(string Token);
}
