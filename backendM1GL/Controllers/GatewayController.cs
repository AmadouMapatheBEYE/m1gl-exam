using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace backendM1GL.Controllers;

/// <summary>
/// Expose les informations transmises par Kong API Gateway.
/// Kong forward les headers X-Forwarded-* et X-Consumer-*.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class GatewayController : ControllerBase
{
    private static readonly Serilog.ILogger _log = Log.ForContext<GatewayController>();

    // ── GET /api/gateway/info ────────────────────────────────────────────────
    /// <summary>Retourne les headers Kong reçus par le backend</summary>
    [HttpGet("info")]
    [AllowAnonymous]
    public IActionResult Info()
    {
        // Kong injecte ces headers automatiquement
        var forwarded = new
        {
            // Headers standard
            XForwardedFor    = Request.Headers["X-Forwarded-For"].ToString(),
            XForwardedProto  = Request.Headers["X-Forwarded-Proto"].ToString(),
            XForwardedHost   = Request.Headers["X-Forwarded-Host"].ToString(),
            XRealIp          = Request.Headers["X-Real-IP"].ToString(),

            // Headers Kong spécifiques
            XConsumerId      = Request.Headers["X-Consumer-ID"].ToString(),
            XConsumerUsername = Request.Headers["X-Consumer-Username"].ToString(),
            XKongRequestId   = Request.Headers["X-Request-ID"].ToString(),

            // Infos de la requête
            RemoteIp         = HttpContext.Connection.RemoteIpAddress?.ToString(),
            Host             = Request.Host.ToString(),
            Path             = Request.Path.ToString(),
            Via              = Request.Headers["Via"].ToString(),
        };

        var routedViaKong = !string.IsNullOrEmpty(forwarded.XForwardedFor)
                         || !string.IsNullOrEmpty(forwarded.Via);

        _log.Information("Gateway info request — via Kong: {ViaKong}", routedViaKong);

        return Ok(new
        {
            RoutedViaKong = routedViaKong,
            Message       = routedViaKong
                ? "✅ Requête routée via Kong API Gateway"
                : "⚠️ Accès direct (pas via Kong)",
            Headers       = forwarded
        });
    }

    // ── GET /api/gateway/health ───────────────────────────────────────────────
    [HttpGet("health")]
    [AllowAnonymous]
    public IActionResult Health() => Ok(new
    {
        Status    = "healthy",
        Service   = "backend-m1gl",
        Timestamp = DateTime.UtcNow,
        Version   = "1.0.0"
    });
}
