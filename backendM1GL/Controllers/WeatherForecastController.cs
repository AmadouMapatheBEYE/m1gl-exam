using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backendM1GL.Controllers;

// ─── DTO ─────────────────────────────────────────────────────────────────────

public record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

public record UserInfoDto(string Username, string Email, string[] Roles);

// ─── Controller météo (public) ───────────────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild",
        "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    [HttpGet]
    [AllowAnonymous]
    public IEnumerable<WeatherForecast> Get() =>
        Enumerable.Range(1, 5).Select(index => new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            Summaries[Random.Shared.Next(Summaries.Length)]
        ));
}

// ─── Controller utilisateur (protégé) ───────────────────────────────────────

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    /// <summary>
    /// Retourne les informations de l'utilisateur connecté via son token Keycloak.
    /// </summary>
    [HttpGet("me")]
    public IActionResult GetMe()
    {
        var username = User.FindFirst("preferred_username")?.Value
                    ?? User.FindFirst("sub")?.Value
                    ?? "unknown";

        var email = User.FindFirst("email")?.Value ?? "";

        var roles = User.FindAll("realm_access")
                        .Select(c => c.Value)
                        .ToArray();

        // Keycloak encode les rôles dans realm_access.roles
        var realmRoles = User.Claims
            .Where(c => c.Type == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
                     || c.Type == "roles")
            .Select(c => c.Value)
            .ToArray();

        return Ok(new UserInfoDto(username, email, realmRoles));
    }

    /// <summary>
    /// Endpoint de test — renvoie les claims bruts du token.
    /// </summary>
    [HttpGet("claims")]
    public IActionResult GetClaims() =>
        Ok(User.Claims.Select(c => new { c.Type, c.Value }));
}
