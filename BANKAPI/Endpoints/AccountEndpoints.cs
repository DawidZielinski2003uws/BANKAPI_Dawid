using BANKAPI.Data;

namespace BANKAPI.Endpoints
{
    public static class AccountEndpoints
    {
        public static void MapAccountEndpoints(this WebApplication app)
        {
            app.MapGet("/accounts", (InMemoryStore store) => store.Accounts)
               .RequireAuthorization();
        }
    }
}
