using AuditLog.Api.Services;
using AuditLog.Api.Validation;
using AuditLog.Application.AuditEvents.Append;
using AuditLog.Application.AuditEvents.ClientAccountAccess;
using AuditLog.Application.AuditEvents.Export;
using AuditLog.Application.AuditEvents.Query;
using AuditLog.Application.AuditEvents.Verification;
using AuditLog.Infrastructure.Hashing;
using AuditLog.Infrastructure.Persistence;
using AuditLog.Infrastructure.Persistence.Verification;
using Microsoft.AspNetCore.DataProtection;

namespace AuditLog.Api.DependencyInjection;

public static class AuditLogApiServiceCollectionExtensions
{
    public static IServiceCollection AddAuditLogApiServices(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton<AuditEventCanonicalizer>();
        services.AddSingleton<AuditEventHashCalculator>();
        services.AddScoped<IAuditEventAppender, AuditEventAppender>();
        services.AddScoped<AppendAuditEventUseCase>();
        services.AddScoped<RecordClientAccountAccessUseCase>();
        services.AddSingleton<AppendAuditEventRequestValidator>();
        services.AddSingleton<RecordClientAccountAccessRequestValidator>();
        services.AddSingleton<TimeProvider>(TimeProvider.System);
        services.AddScoped<IAuditEventQueryReader, AuditEventQueryReader>();
        services.AddScoped<QueryAuditEventsUseCase>();
        services.AddScoped<ExportAuditEventsUseCase>();
        services.AddScoped<IAuditChainVerifier, AuditChainVerifier>();
        services.AddScoped<VerifyAuditChainUseCase>();
        services.AddSingleton<AuditEventQueryRequestValidator>();
        services.AddSingleton<IAuditEventContinuationTokenProtector,
            AuditEventContinuationTokenProtector>();
        services.AddDataProtection()
            .SetApplicationName("AuditLogService");

        return services;
    }
}
