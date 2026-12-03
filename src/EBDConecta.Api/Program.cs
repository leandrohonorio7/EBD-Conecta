using EBDConecta.Api.Auth;
using EBDConecta.Api.Middleware;
using EBDConecta.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console();

    var seqServerUrl = context.Configuration["Seq:ServerUrl"];
    if (!string.IsNullOrWhiteSpace(seqServerUrl))
    {
        configuration.WriteTo.Seq(seqServerUrl);
    }
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();

var jwtSigningKey = builder.Configuration["Jwt:SigningKey"]
    ?? (builder.Environment.IsEnvironment("Testing")
        ? "integration-test-key-at-least-32-characters"
        : null);
var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? (builder.Environment.IsEnvironment("Testing") ? "http://localhost:8080" : null);
var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? (builder.Environment.IsEnvironment("Testing") ? "ebd-conecta-pwa" : null);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(jwtSigningKey ?? throw new InvalidOperationException("Jwt:SigningKey não configurado.")))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddScoped<PasswordHasher>();
builder.Services.AddScoped<DatabaseSeeder>();
builder.Services.AddSingleton<TokenService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("EbdConectaWeb", policy =>
        policy
            .WithOrigins(
                "http://localhost:5173",
                "https://app.leoapp.cloud",
                "https://lsee.leoapp.cloud")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var postgresConnection = builder.Configuration.GetConnectionString("DefaultConnection");
var redisConnection = builder.Configuration["Redis:ConnectionString"];

if (!string.IsNullOrWhiteSpace(postgresConnection))
{
    builder.Services.AddDbContext<EBDConectaDbContext>(options =>
        options.UseNpgsql(postgresConnection));
}

var healthChecks = builder.Services.AddHealthChecks()
    .AddCheck("api", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());

if (!string.IsNullOrWhiteSpace(postgresConnection))
{
    healthChecks.AddNpgSql(postgresConnection, name: "postgresql");
}

if (!string.IsNullOrWhiteSpace(redisConnection))
{
    healthChecks.AddRedis(redisConnection, name: "redis");
}

var app = builder.Build();

var seedTestAccounts = app.Configuration.GetValue<bool>("SeedTestAccounts");
if (!app.Environment.IsEnvironment("Testing")
    && (app.Environment.IsDevelopment() || seedTestAccounts))
{
    using var scope = app.Services.CreateScope();
    var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
    await seeder.SeedAsync();
}

app.UseSerilogRequestLogging();
app.UseExceptionHandler();
app.UseCors("EbdConectaWeb");
app.UseMiddleware<ApiMetadataMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.RoutePrefix = "swagger";
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "EBD-Conecta API v1");
});

if (!app.Environment.IsEnvironment("Testing"))
{
    app.UseHttpsRedirection();
}
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
static Task WriteHealthReportAsync(HttpContext context, Microsoft.Extensions.Diagnostics.HealthChecks.HealthReport report)
{
    context.Response.ContentType = "application/json";
    var payload = new
    {
        status = report.Status.ToString(),
        duration = report.TotalDuration,
        checks = report.Entries.ToDictionary(
            item => item.Key,
            item => new
            {
                status = item.Value.Status.ToString(),
                description = item.Value.Description,
                duration = item.Value.Duration
            })
    };
    return context.Response.WriteAsync(JsonSerializer.Serialize(payload, new JsonSerializerOptions(JsonSerializerDefaults.Web)));
}

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = WriteHealthReportAsync
});
app.MapHealthChecks("/api/v1/health", new HealthCheckOptions
{
    ResponseWriter = WriteHealthReportAsync
});
app.MapGet("/api/v1/meta", () => Results.Ok(new
{
    name = "EBD-Conecta API",
    version = "1.0.0",
    prefix = "/api/v1",
    status = "running"
}));

try
{
    app.Run();
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program;
