using BANKAPI.Model;
using BANKAPI.Services;
using System.Security.Claims;

namespace BANKAPI.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this WebApplication app)
        {
            app.MapPost("/auth/login", (LoginRequest req, JwtService jwtService) =>
            {
                if (req.Username != "admin" || req.Password != "admin123")
                    return Results.Unauthorized();

                var accessToken = jwtService.GenerateToken(req.Username);
                return Results.Ok(new LoginResponse(accessToken));
            });

            app.MapGet("/auth/me", (ClaimsPrincipal user) =>
            {
                var username = user.Identity?.Name;
                return Results.Ok(new { username });
            }).RequireAuthorization();
        }
    }
}
