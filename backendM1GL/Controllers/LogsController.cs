using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace backendM1GL.Controllers;

/// <summary>
/// Reçoit les logs front-end Angular et les envoie vers Elasticsearch via Serilog.
/// Conforme au guide : interceptor HTTP Angular → POST /api/logs
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class LogsController : ControllerBase
{
    private static readonly Serilog.ILogger _log = Log.ForContext<LogsController>();

    public record FrontendLogEntry(
        string Level,
        string Message,
        string? Url,
        string? UserAgent,
        object? Extra
    );

    // ── POST /api/logs ────────────────────────────────────────────────────────
    /// <summary>Reçoit un log envoyé par l'interceptor HTTP Angular</summary>
    [HttpPost]
    [AllowAnonymous]
    public IActionResult PostLog([FromBody] FrontendLogEntry entry)
    {
        var level = entry.Level.ToUpperInvariant();

        switch (level)
        {
            case "ERROR":
                _log.Error("[FRONT-END] {Message} | Url: {Url} | UA: {UserAgent} | Extra: {@Extra}",
                    entry.Message, entry.Url, entry.UserAgent, entry.Extra);
                break;
            case "WARN":
                _log.Warning("[FRONT-END] {Message} | Url: {Url}",
                    entry.Message, entry.Url);
                break;
            default:
                _log.Information("[FRONT-END] {Message} | Url: {Url}",
                    entry.Message, entry.Url);
                break;
        }

        return Ok(new { Received = true, Level = level });
    }

    // ── POST /api/logs/batch ──────────────────────────────────────────────────
    /// <summary>Envoie plusieurs logs en une seule requête</summary>
    [HttpPost("batch")]
    [AllowAnonymous]
    public IActionResult PostBatch([FromBody] List<FrontendLogEntry> entries)
    {
        foreach (var entry in entries)
        {
            _log.Information("[FRONT-END BATCH] {Level} | {Message}", entry.Level, entry.Message);
        }
        return Ok(new { Received = entries.Count });
    }

    // ── GET /api/logs/test ────────────────────────────────────────────────────
    /// <summary>Génère des logs de test à tous les niveaux</summary>
    [HttpGet("test")]
    [AllowAnonymous]
    public IActionResult Test()
    {
        _log.Information("Test log INFO — M1GL Backend {@Data}", new { Timestamp = DateTime.UtcNow, App = "M1GL" });
        _log.Warning("Test log WARNING — seuil de performance dépassé");
        _log.Error("Test log ERROR — simulation d'erreur applicative");

        return Ok(new
        {
            Message = "3 logs envoyés vers Elasticsearch",
            KibanaUrl = "http://localhost:5601",
            Index = $"m1gl-logs-{DateTime.UtcNow:yyyy.MM.dd}"
        });
    }
}
