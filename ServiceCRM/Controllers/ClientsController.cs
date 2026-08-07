using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceCRM.Data;
using ServiceCRM.Models;

namespace ServiceCRM.Controllers;

[ApiController]
[Route("crm/clients")]
public class ClientsController(CrmDbContext db) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Clients.OrderByDescending(c => c.ChiffreAffaires).ToListAsync());

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(Guid id)
    {
        var c = await db.Clients.FindAsync(id);
        return c is null ? NotFound() : Ok(c);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] Client client)
    {
        client.Id = Guid.NewGuid();
        client.CreatedAt = client.UpdatedAt = DateTime.UtcNow;
        db.Clients.Add(client);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = client.Id }, client);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(Guid id, [FromBody] Client updated)
    {
        var c = await db.Clients.FindAsync(id);
        if (c is null) return NotFound();
        c.Nom = updated.Nom; c.Email = updated.Email;
        c.TypeClient = updated.TypeClient;
        c.ChiffreAffaires = updated.ChiffreAffaires;
        c.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(c);
    }

    [HttpGet("stats")]
    [AllowAnonymous]
    public async Task<IActionResult> Stats() => Ok(new
    {
        Service         = "ServiceCRM",
        TotalClients    = await db.Clients.CountAsync(),
        ChiffreAffaires = await db.Clients.SumAsync(c => c.ChiffreAffaires),
        ParType         = await db.Clients
                            .GroupBy(c => c.TypeClient)
                            .Select(g => new { Type = g.Key, Count = g.Count() })
                            .ToListAsync(),
        Interactions    = await db.Interactions.CountAsync()
    });
}

[ApiController]
[Route("crm/interactions")]
public class InteractionsController(CrmDbContext db) : ControllerBase
{
    [HttpGet("{clientId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByClient(Guid clientId) =>
        Ok(await db.Interactions
            .Where(i => i.ClientId == clientId)
            .OrderByDescending(i => i.DateInteraction)
            .ToListAsync());

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] Interaction interaction)
    {
        interaction.Id = Guid.NewGuid();
        interaction.DateInteraction = DateTime.UtcNow;
        db.Interactions.Add(interaction);
        await db.SaveChangesAsync();
        return Ok(interaction);
    }
}
