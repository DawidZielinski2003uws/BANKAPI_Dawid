using BANKAPI.Data;

namespace BANKAPI.Endpoints
{
    public static class ClientEndpoints
    {
        public static void MapClientEndpoints(this WebApplication app)
        {
            app.MapGet("/clients", (InMemoryStore store) => store.Clients)
               .RequireAuthorization();
        }
    }
}
