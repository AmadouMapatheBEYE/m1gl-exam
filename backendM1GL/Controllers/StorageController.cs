using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backendM1GL.Services;

namespace backendM1GL.Controllers;

/// <summary>
/// Gestion des fichiers via MinIO (S3-compatible).
/// Zone Stockage de l'architecture M1GL.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class StorageController(IMinioService minio, IConfiguration config) : ControllerBase
{
    private readonly string _bucket = config["MinIO:BucketName"] ?? "m1gl-documents";

    // ── GET /api/storage/buckets/init ─────────────────────────────────────────
    /// <summary>Initialise le bucket principal M1GL</summary>
    [HttpGet("buckets/init")]
    [AllowAnonymous]
    public async Task<IActionResult> InitBucket()
    {
        var ok = await minio.EnsureBucketExistsAsync(_bucket);
        return Ok(new
        {
            Success    = ok,
            BucketName = _bucket,
            Message    = ok ? $"Bucket '{_bucket}' pret" : "Erreur creation bucket",
            MinioUI    = "http://localhost:9001"
        });
    }

    // ── GET /api/storage/files ─────────────────────────────────────────────────
    /// <summary>Liste tous les fichiers du bucket</summary>
    [HttpGet("files")]
    [AllowAnonymous]
    public async Task<IActionResult> ListFiles([FromQuery] string? prefix = null)
    {
        try
        {
            var files = await minio.ListFilesAsync(_bucket, prefix);
            return Ok(new
            {
                Bucket = _bucket,
                Count  = files.Count,
                Files  = files
            });
        }
        catch (Exception ex)
        {
            return StatusCode(503, new { Error = "MinIO non disponible", Detail = ex.Message });
        }
    }

    // ── POST /api/storage/upload ───────────────────────────────────────────────
    /// <summary>Upload un fichier vers MinIO</summary>
    [HttpPost("upload")]
    [Authorize]
    public async Task<IActionResult> Upload(IFormFile file, [FromQuery] string? folder = null)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { Error = "Fichier manquant ou vide" });

        var key = string.IsNullOrEmpty(folder)
            ? $"{DateTime.UtcNow:yyyy/MM/dd}/{file.FileName}"
            : $"{folder}/{DateTime.UtcNow:yyyy/MM/dd}/{file.FileName}";

        await using var stream = file.OpenReadStream();
        var url = await minio.UploadFileAsync(_bucket, key, stream, file.ContentType);

        return Ok(new
        {
            Message     = "Fichier uploade avec succes",
            Key         = key,
            FileName    = file.FileName,
            Size        = file.Length,
            ContentType = file.ContentType,
            Url         = url
        });
    }

    // ── GET /api/storage/download/{key} ──────────────────────────────────────
    /// <summary>Télécharge un fichier depuis MinIO</summary>
    [HttpGet("download/{*key}")]
    [Authorize]
    public async Task<IActionResult> Download(string key)
    {
        try
        {
            var stream = await minio.DownloadFileAsync(_bucket, key);
            var fileName = Path.GetFileName(key);
            return File(stream, "application/octet-stream", fileName);
        }
        catch (Exception ex)
        {
            return NotFound(new { Error = $"Fichier '{key}' introuvable", Detail = ex.Message });
        }
    }

    // ── GET /api/storage/presigned/{key} ──────────────────────────────────────
    /// <summary>Génère une URL temporaire d'accès (60 min)</summary>
    [HttpGet("presigned/{*key}")]
    [Authorize]
    public async Task<IActionResult> Presigned(string key, [FromQuery] int minutes = 60)
    {
        var url = await minio.GetPresignedUrlAsync(_bucket, key, minutes);
        return Ok(new
        {
            Key        = key,
            Url        = url,
            ExpiresIn  = $"{minutes} minutes",
            ExpiresAt  = DateTime.UtcNow.AddMinutes(minutes)
        });
    }

    // ── DELETE /api/storage/files/{key} ──────────────────────────────────────
    /// <summary>Supprime un fichier du bucket</summary>
    [HttpDelete("files/{*key}")]
    [Authorize]
    public async Task<IActionResult> Delete(string key)
    {
        await minio.DeleteFileAsync(_bucket, key);
        return Ok(new { Message = $"Fichier '{key}' supprime", Key = key });
    }

    // ── GET /api/storage/info ─────────────────────────────────────────────────
    [HttpGet("info")]
    [AllowAnonymous]
    public IActionResult Info() => Ok(new
    {
        Service   = "MinIO Object Storage",
        Endpoint  = config["MinIO:Endpoint"],
        Bucket    = _bucket,
        ConsoleUI = "http://localhost:9001",
        S3Api     = "http://localhost:9000"
    });
}
