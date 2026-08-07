using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;

namespace backendM1GL.Services;

public interface IMinioService
{
    Task<bool> EnsureBucketExistsAsync(string bucketName);
    Task<string> UploadFileAsync(string bucketName, string key, Stream content, string contentType);
    Task<Stream> DownloadFileAsync(string bucketName, string key);
    Task<List<S3FileInfo>> ListFilesAsync(string bucketName, string? prefix = null);
    Task DeleteFileAsync(string bucketName, string key);
    Task<string> GetPresignedUrlAsync(string bucketName, string key, int expiryMinutes = 60);
}

public record S3FileInfo(string Key, long Size, DateTime LastModified, string ETag);

public class MinioService(IAmazonS3 s3Client, IConfiguration config, ILogger<MinioService> logger)
    : IMinioService
{
    private readonly string _defaultBucket = config["MinIO:BucketName"] ?? "m1gl-documents";

    // ── Créer le bucket s'il n'existe pas ─────────────────────────────────────
    public async Task<bool> EnsureBucketExistsAsync(string bucketName)
    {
        try
        {
            var exists = await Amazon.S3.Util.AmazonS3Util
                .DoesS3BucketExistV2Async(s3Client, bucketName);

            if (!exists)
            {
                await s3Client.PutBucketAsync(new PutBucketRequest
                {
                    BucketName = bucketName,
                    UseClientRegion = true
                });
                logger.LogInformation("Bucket MinIO cree: {Bucket}", bucketName);
            }
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erreur creation bucket {Bucket}", bucketName);
            return false;
        }
    }

    // ── Upload fichier ────────────────────────────────────────────────────────
    public async Task<string> UploadFileAsync(
        string bucketName, string key, Stream content, string contentType)
    {
        await EnsureBucketExistsAsync(bucketName);

        var request = new PutObjectRequest
        {
            BucketName  = bucketName,
            Key         = key,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false
        };

        await s3Client.PutObjectAsync(request);
        logger.LogInformation("Fichier uploade vers MinIO: {Bucket}/{Key}", bucketName, key);

        return $"http://localhost:9000/{bucketName}/{key}";
    }

    // ── Download fichier ──────────────────────────────────────────────────────
    public async Task<Stream> DownloadFileAsync(string bucketName, string key)
    {
        var response = await s3Client.GetObjectAsync(new GetObjectRequest
        {
            BucketName = bucketName,
            Key        = key
        });

        logger.LogInformation("Fichier telecharge depuis MinIO: {Bucket}/{Key}", bucketName, key);
        return response.ResponseStream;
    }

    // ── Lister les fichiers ───────────────────────────────────────────────────
    public async Task<List<S3FileInfo>> ListFilesAsync(string bucketName, string? prefix = null)
    {
        var request = new ListObjectsV2Request
        {
            BucketName = bucketName,
            Prefix     = prefix
        };

        var response = await s3Client.ListObjectsV2Async(request);

        return response.S3Objects.Select(o => new S3FileInfo(
            Key:          o.Key,
            Size:         o.Size,
            LastModified: o.LastModified,
            ETag:         o.ETag
        )).ToList();
    }

    // ── Supprimer fichier ─────────────────────────────────────────────────────
    public async Task DeleteFileAsync(string bucketName, string key)
    {
        await s3Client.DeleteObjectAsync(new DeleteObjectRequest
        {
            BucketName = bucketName,
            Key        = key
        });
        logger.LogInformation("Fichier supprime de MinIO: {Bucket}/{Key}", bucketName, key);
    }

    // ── URL présignée (accès temporaire sans auth) ────────────────────────────
    public async Task<string> GetPresignedUrlAsync(
        string bucketName, string key, int expiryMinutes = 60)
    {
        var request = new GetPreSignedUrlRequest
        {
            BucketName = bucketName,
            Key        = key,
            Expires    = DateTime.UtcNow.AddMinutes(expiryMinutes),
            Verb       = HttpVerb.GET
        };

        var url = await Task.FromResult(s3Client.GetPreSignedURL(request));
        return url;
    }
}
