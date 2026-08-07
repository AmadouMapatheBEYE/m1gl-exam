using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Sinks.Elasticsearch;
using Amazon.S3;
using Amazon.Runtime;
using backendM1GL.Data;
using backendM1GL.Services;

// ── Serilog : configuration avant le builder ──────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", Serilog.Events.LogEventLevel.Information)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithThreadId()
    .WriteTo.Console(outputTemplate:
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    .WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri("http://localhost:9200"))
    {
        AutoRegisterTemplate     = true,
        AutoRegisterTemplateVersion = AutoRegisterTemplateVersion.ESv8,
        IndexFormat              = "m1gl-logs-{0:yyyy.MM.dd}",
        NumberOfReplicas         = 0,
        NumberOfShards           = 1,
        FailureCallback          = (logEvent, ex) =>
            Console.Error.WriteLine($"[Serilog] Echec envoi Elasticsearch: {ex?.Message}")
    })
    .CreateLogger();

try
{
    Log.Information("Démarrage du backend M1GL...");

    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog(); // Remplace le logger ASP.NET par Serilog

    // ── CORS ──────────────────────────────────────────────────────────────────
    var allowedOrigins = builder.Configuration
        .GetSection("Cors:AllowedOrigins")
        .Get<string[]>() ?? [];

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AngularApps", policy =>
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials());
    });

    // ── Authentication JWT (Keycloak) ─────────────────────────────────────────
    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.Authority            = builder.Configuration["Keycloak:Authority"];
            options.Audience             = builder.Configuration["Keycloak:Audience"];
            options.RequireHttpsMetadata = builder.Configuration.GetValue<bool>("Keycloak:RequireHttpsMetadata");
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer   = true,
                ValidIssuer      = builder.Configuration["Keycloak:Authority"],
                ValidateAudience = false,
                ValidateLifetime = true,
                ClockSkew        = TimeSpan.FromSeconds(30)
            };
            options.MapInboundClaims = false;
        });

    builder.Services.AddAuthorization();

    // ── Redis (Cache distribué) ───────────────────────────────────────────────
    var redisConn     = builder.Configuration["Redis:ConnectionString"]!;
    var redisInstance = builder.Configuration["Redis:InstanceName"]!;

    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = redisConn;
        options.InstanceName  = redisInstance;
    });

    builder.Services.AddSingleton<StackExchange.Redis.IConnectionMultiplexer>(
        StackExchange.Redis.ConnectionMultiplexer.Connect(redisConn));

    // ── MinIO (Object Storage S3-compatible) ──────────────────────────────────
    var minioEndpoint  = builder.Configuration["MinIO:Endpoint"]!;
    var minioAccessKey = builder.Configuration["MinIO:AccessKey"]!;
    var minioSecretKey = builder.Configuration["MinIO:SecretKey"]!;
    var minioUseSSL    = builder.Configuration.GetValue<bool>("MinIO:UseSSL");

    var s3Config = new AmazonS3Config
    {
        ServiceURL       = $"{(minioUseSSL ? "https" : "http")}://{minioEndpoint}",
        ForcePathStyle   = true,   // Obligatoire pour MinIO
        AuthenticationRegion = "us-east-1"
    };
    var credentials = new BasicAWSCredentials(minioAccessKey, minioSecretKey);
    builder.Services.AddSingleton<IAmazonS3>(_ => new AmazonS3Client(credentials, s3Config));
    builder.Services.AddScoped<IMinioService, MinioService>();

    // ── PostgreSQL (Entity Framework Core) ───────────────────────────────────
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("AppDb")));

    // ── Contrôleurs & OpenAPI ─────────────────────────────────────────────────
    builder.Services.AddControllers();
    builder.Services.AddOpenApi();
    builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(o =>
    {
        o.MultipartBodyLengthLimit = 100 * 1024 * 1024; // 100 MB max upload
    });

    var app = builder.Build();

    // ── Middleware Serilog : log chaque requête HTTP ───────────────────────────
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate =
            "HTTP {RequestMethod} {RequestPath} répondu {StatusCode} en {Elapsed:0.0000} ms";
    });

    if (app.Environment.IsDevelopment())
        app.MapOpenApi();

    app.UseCors("AngularApps");
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    Log.Information("Backend M1GL démarré sur {Urls}", string.Join(", ", builder.WebHost.GetSetting("urls") ?? "http://localhost:5167"));
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Erreur fatale au démarrage du backend M1GL");
}
finally
{
    Log.CloseAndFlush();
}
