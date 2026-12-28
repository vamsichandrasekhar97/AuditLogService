using AuditLog.Application.AuditEvents.Verification;
using AuditLog.Infrastructure.Hashing;
using AuditLog.Infrastructure.Persistence;
using AuditLog.Infrastructure.Persistence.Verification;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("AuditLog");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Runtime database configuration is missing. Set ConnectionStrings:AuditLog " +
        "(for example, through the ConnectionStrings__AuditLog environment variable).");
}

builder.Services.AddDbContext<AuditLogDbContext>(
    options => options.UseNpgsql(connectionString));
builder.Services.AddSingleton<AuditEventCanonicalizer>();
builder.Services.AddSingleton<AuditEventHashCalculator>();
builder.Services.AddScoped<IAuditChainVerifier, AuditChainVerifier>();
builder.Services.AddScoped<VerifyAuditChainUseCase>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();
