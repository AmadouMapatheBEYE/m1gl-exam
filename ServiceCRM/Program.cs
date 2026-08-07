using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using ServiceCRM.Data;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] [ServiceCRM] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("Démarrage ServiceCRM sur http://localhost:5170");

    var builder = WebApplication.CreateBuilder(args);
    builder.WebHost.UseUrls("http://localhost:5170");
    builder.Host.UseSerilog();

    builder.Services.AddCors(o => o.AddPolicy("MicroservicePolicy",
        p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(opt =>
        {
            opt.Authority            = builder.Configuration["Keycloak:Authority"];
            opt.RequireHttpsMetadata = false;
            opt.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true, ValidIssuer = builder.Configuration["Keycloak:Authority"],
                ValidateAudience = false, ValidateLifetime = true
            };
            opt.MapInboundClaims = false;
        });

    builder.Services.AddAuthorization();
    builder.Services.AddDbContext<CrmDbContext>(opt =>
        opt.UseNpgsql(builder.Configuration.GetConnectionString("AppDb")));
    builder.Services.AddControllers();
    builder.Services.AddOpenApi();

    var app = builder.Build();
    app.UseSerilogRequestLogging();
    app.UseCors("MicroservicePolicy");
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapOpenApi();
    app.MapControllers();
    app.Run();
}
catch (Exception ex) { Log.Fatal(ex, "Erreur fatale ServiceCRM"); }
finally { Log.CloseAndFlush(); }
