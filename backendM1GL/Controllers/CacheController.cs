using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using StackExchange.Redis;
using System.Text.Json;

namespace backendM1GL.Controllers;

// ─── DTOs ─────────────────────────────────────────────────────────────────────

public record CacheSetRequest(string Key, string Value, int TtlSeconds = 60);
public record CacheEntry(string Key, string? Value, bool Found, DateTime? ExpiresAt);
public record CacheStats(string Status, long KeyCount, string Memory, string Version);

// ─── Controller ───────────────────────────────────────────────────────────────

/// <summary>
/// Démontre l'utilisation de Redis comme cache distribué.
/// Conforme au guide : IDistributedCache + StackExchange.Redis
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CacheController(IDistributedCache cache, IConnectionMultiplexer redis) : ControllerBase
{
    // ── GET /api/cache/{key} ──────────────────────────────────────────────────
    [HttpGet("{key}")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(string key)
    {
        var value = await cache.GetStringAsync(key);

        if (value is null)
            return NotFound(new CacheEntry(key, null, false, null));

        return Ok(new CacheEntry(key, value, true, DateTime.UtcNow.AddSeconds(60)));
    }

    // ── POST /api/cache ───────────────────────────────────────────────────────
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Set([FromBody] CacheSetRequest request)
    {
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(request.TtlSeconds)
        };

        await cache.SetStringAsync(request.Key, request.Value, options);

        return Ok(new
        {
            Message  = $"Clé '{request.Key}' mise en cache pour {request.TtlSeconds}s",
            Key      = request.Key,
            Value    = request.Value,
            ExpiresIn = $"{request.TtlSeconds} secondes"
        });
    }

    // ── DELETE /api/cache/{key} ───────────────────────────────────────────────
    [HttpDelete("{key}")]
    [Authorize]
    public async Task<IActionResult> Delete(string key)
    {
        await cache.RemoveAsync(key);
        return Ok(new { Message = $"Clé '{key}' supprimée du cache" });
    }

    // ── GET /api/cache/stats ──────────────────────────────────────────────────
    /// <summary>Statistiques Redis (connexion directe via IConnectionMultiplexer)</summary>
    [HttpGet("stats")]
    [AllowAnonymous]
    public async Task<IActionResult> Stats()
    {
        try
        {
            var server = redis.GetServers().FirstOrDefault();
            if (server is null)
                return StatusCode(503, new { Error = "Redis non disponible" });

            var info   = await server.InfoAsync("all");
            var keyCount = server.DatabaseSize();

            var usedMemory = info
                .SelectMany(g => g)
                .FirstOrDefault(kv => kv.Key == "used_memory_human").Value ?? "N/A";

            var version = info
                .SelectMany(g => g)
                .FirstOrDefault(kv => kv.Key == "redis_version").Value ?? "N/A";

            return Ok(new CacheStats(
                Status:   "connected",
                KeyCount: keyCount,
                Memory:   usedMemory,
                Version:  version
            ));
        }
        catch (Exception ex)
        {
            return StatusCode(503, new { Error = "Redis non disponible", Detail = ex.Message });
        }
    }

    // ── GET /api/cache/demo ───────────────────────────────────────────────────
    /// <summary>Démo : simule un appel DB coûteux avec mise en cache</summary>
    [HttpGet("demo")]
    [AllowAnonymous]
    public async Task<IActionResult> Demo()
    {
        const string cacheKey = "demo:expensive-query";
        var cached = await cache.GetStringAsync(cacheKey);

        if (cached is not null)
        {
            var cachedData = JsonSerializer.Deserialize<object>(cached);
            return Ok(new { Source = "CACHE ⚡", Data = cachedData });
        }

        // Simule une requête DB lente
        await Task.Delay(500);
        var freshData = new
        {
            GeneratedAt = DateTime.UtcNow,
            Data        = Enumerable.Range(1, 5).Select(i => new
            {
                Id   = i,
                Name = $"Item {i}",
                Value = Random.Shared.Next(100, 999)
            })
        };

        await cache.SetStringAsync(
            cacheKey,
            JsonSerializer.Serialize(freshData),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
            });

        return Ok(new { Source = "DATABASE 🗄️ (mis en cache 30s)", Data = freshData });
    }
}
