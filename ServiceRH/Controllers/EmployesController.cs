using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceRH.Data;
using ServiceRH.Models;

namespace ServiceRH.Controllers;

[ApiController]
[Route("rh/employes")]
public class EmployesController(RhDbContext db) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Employes.OrderBy(e => e.Nom).ToListAsync());

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(Guid id)
    {
        var e = await db.Employes.FindAsync(id);
        return e is null ? NotFound() : Ok(e);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] Employe employe)
    {
        employe.Id = Guid.NewGuid();
        employe.CreatedAt = employe.UpdatedAt = DateTime.UtcNow;
        db.Employes.Add(employe);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = employe.Id }, employe);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(Guid id, [FromBody] Employe updated)
    {
        var e = await db.Employes.FindAsync(id);
        if (e is null) return NotFound();
        e.Nom = updated.Nom; e.Prenom = updated.Prenom;
        e.Departement = updated.Departement; e.Poste = updated.Poste;
        e.Salaire = updated.Salaire; e.Statut = updated.Statut;
        e.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(e);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        var e = await db.Employes.FindAsync(id);
        if (e is null) return NotFound();
        db.Employes.Remove(e);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("stats")]
    [AllowAnonymous]
    public async Task<IActionResult> Stats() => Ok(new
    {
        Service     = "ServiceRH",
        Total       = await db.Employes.CountAsync(),
        Actifs      = await db.Employes.CountAsync(e => e.Statut == "actif"),
        ParDept     = await db.Employes
                        .GroupBy(e => e.Departement)
                        .Select(g => new { Dept = g.Key, Count = g.Count() })
                        .ToListAsync()
    });
}
