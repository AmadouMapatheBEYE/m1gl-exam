using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backendM1GL.Data;
using backendM1GL.Models;

namespace backendM1GL.Controllers;

/// <summary>
/// CRUD sur la base PostgreSQL applicative via Entity Framework Core.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DatabaseController(AppDbContext db) : ControllerBase
{
    // ── GET /api/database/health ──────────────────────────────────────────────
    [HttpGet("health")]
    [AllowAnonymous]
    public async Task<IActionResult> Health()
    {
        try
        {
            var canConnect = await db.Database.CanConnectAsync();
            var employes   = await db.Employes.CountAsync();
            var clients    = await db.Clients.CountAsync();
            var produits   = await db.Produits.CountAsync();

            return Ok(new
            {
                Status      = "connected",
                Database    = "m1gl_app",
                CanConnect  = canConnect,
                Stats = new { Employes = employes, Clients = clients, Produits = produits }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(503, new { Status = "error", Error = ex.Message });
        }
    }

    // ── EMPLOYES ──────────────────────────────────────────────────────────────

    [HttpGet("employes")]
    [AllowAnonymous]
    public async Task<IActionResult> GetEmployes() =>
        Ok(await db.Employes.OrderBy(e => e.Nom).ToListAsync());

    [HttpGet("employes/{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetEmploye(Guid id)
    {
        var e = await db.Employes.FindAsync(id);
        return e is null ? NotFound() : Ok(e);
    }

    [HttpPost("employes")]
    [Authorize]
    public async Task<IActionResult> CreateEmploye([FromBody] Employe employe)
    {
        employe.Id        = Guid.NewGuid();
        employe.CreatedAt = DateTime.UtcNow;
        employe.UpdatedAt = DateTime.UtcNow;
        db.Employes.Add(employe);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetEmploye), new { id = employe.Id }, employe);
    }

    // ── CLIENTS ───────────────────────────────────────────────────────────────

    [HttpGet("clients")]
    [AllowAnonymous]
    public async Task<IActionResult> GetClients() =>
        Ok(await db.Clients.OrderByDescending(c => c.ChiffreAffaires).ToListAsync());

    [HttpPost("clients")]
    [Authorize]
    public async Task<IActionResult> CreateClient([FromBody] Client client)
    {
        client.Id        = Guid.NewGuid();
        client.CreatedAt = DateTime.UtcNow;
        client.UpdatedAt = DateTime.UtcNow;
        db.Clients.Add(client);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetClients), new { id = client.Id }, client);
    }

    // ── PRODUITS ──────────────────────────────────────────────────────────────

    [HttpGet("produits")]
    [AllowAnonymous]
    public async Task<IActionResult> GetProduits() =>
        Ok(await db.Produits.Where(p => p.Actif).OrderBy(p => p.Nom).ToListAsync());

    // ── AUDIT ─────────────────────────────────────────────────────────────────

    [HttpGet("audit")]
    [Authorize]
    public async Task<IActionResult> GetAudit([FromQuery] int limit = 20) =>
        Ok(await db.AuditEvents
            .OrderByDescending(a => a.CreatedAt)
            .Take(limit)
            .ToListAsync());

    [HttpPost("audit")]
    [AllowAnonymous]
    public async Task<IActionResult> AddAudit([FromBody] AuditEvent evt)
    {
        evt.Id        = Guid.NewGuid();
        evt.CreatedAt = DateTime.UtcNow;
        evt.IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        db.AuditEvents.Add(evt);
        await db.SaveChangesAsync();
        return Ok(evt);
    }

    // ── STATS TABLEAU DE BORD ─────────────────────────────────────────────────

    [HttpGet("stats")]
    [AllowAnonymous]
    public async Task<IActionResult> Stats() => Ok(new
    {
        Employes  = await db.Employes.CountAsync(),
        Clients   = await db.Clients.CountAsync(),
        Produits  = await db.Produits.CountAsync(),
        Commandes = await db.Commandes.CountAsync(),
        ChiffreAffaires = await db.Clients.SumAsync(c => c.ChiffreAffaires),
        ParTypeClient = await db.Clients
            .GroupBy(c => c.TypeClient)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync()
    });
}
