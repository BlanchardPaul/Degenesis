using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API.Middleware;

public sealed class SlidingJwtRefreshMiddleware(RequestDelegate next, IConfiguration configuration)
{
    private const string RefreshTokenHeader = "X-Auth-Token";

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            if (context.User.Identity?.IsAuthenticated != true
                || context.Response.StatusCode is < StatusCodes.Status200OK or >= StatusCodes.Status300MultipleChoices)
            {
                return Task.CompletedTask;
            }

            var key = configuration["Jwt:Key"];
            if (string.IsNullOrWhiteSpace(key))
                throw new InvalidOperationException("JWT signing key is not configured.");

            var claims = new List<Claim>();
            var name = context.User.Identity.Name;
            if (!string.IsNullOrWhiteSpace(name))
                claims.Add(new Claim(ClaimTypes.Name, name));

            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrWhiteSpace(userId))
                claims.Add(new Claim(ClaimTypes.NameIdentifier, userId));

            claims.AddRange(context.User.Claims
                .Where(claim => claim.Type == ClaimTypes.Role || claim.Type == "role")
                .Select(claim => new Claim(ClaimTypes.Role, claim.Value))
                .DistinctBy(claim => claim.Value));

            var tokenHandler = new JwtSecurityTokenHandler();
            var authorization = context.Request.Headers.Authorization.ToString();
            var currentExpiry = DateTime.MinValue;
            if (authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                var currentToken = tokenHandler.ReadJwtToken(authorization[7..]);
                currentExpiry = currentToken.ValidTo;
            }

            var refreshedExpiry = DateTime.UtcNow.AddHours(1);
            if (currentExpiry > refreshedExpiry)
                refreshedExpiry = currentExpiry;

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256Signature);
            var token = new JwtSecurityToken(
                claims: claims,
                expires: refreshedExpiry,
                signingCredentials: credentials);

            context.Response.Headers[RefreshTokenHeader] = tokenHandler.WriteToken(token);
            return Task.CompletedTask;
        });

        await next(context);
    }
}
