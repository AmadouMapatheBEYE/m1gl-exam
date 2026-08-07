using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceERP.Data;
using ServiceERP.Models;

namespace ServiceERP.Controllers;

[ApiController]
[Route("erp/produits")]
public class ProduitsController(ErpDbContext db) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Produits.Where(p => p.Actif).OrderBy(p => p.Nom).ToListAsync());

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> Get(Guid id)
    {
        var p = await db.Produits.FindAsync(id);
        return p is null ? NotFound() : Ok(p);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] Produit produit)
    {
        produit.Id = Guid.NewGuid();
        produit.CreatedAt = produit.UpdatedAt = DateTime.UtcNow;
        db.Produits.Add(produit);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = produit.Id }, produit);
    }

    [HttpGet("stats")]
    [AllowAnonymous]
    public async Task<IActionResult> Stats() => Ok(new
    {
        Service        = "ServiceERP",
        TotalProduits  = await db.Produits.CountAsync(p => p.Actif),
        TotalCommandes = await db.Commandes.CountAsync(),
        StockFaible    = await db.Produits.CountAsync(p => p.Stock <= p.StockMin),
        ParCategorie   = await db.Produits
                           .GroupBy(p => p.Categorie)
                           .Select(g => new { Cat = g.Key, Count = g.Count() })
                           .ToListAsync()
    });
}

[ApiController]
[Route("erp/commandes")]
public class CommandesController(ErpDbContext db) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll() =>
        Ok(await db.Commandes.OrderByDescending(c => c.DateCommande).ToListAsync());

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] Commande commande)
    {
        commande.Id = Guid.NewGuid();
        commande.DateCommande = commande.CreatedAt = DateTime.UtcNow;
        commande.Numero = $"CMD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
        db.Commandes.Add(commande);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = commande.Id }, commande);
    }
}
