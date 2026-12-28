using AuditLog.Api.Services;
using AuditLog.Application.AuditEvents.Query;
using Microsoft.AspNetCore.DataProtection;

namespace AuditLog.IntegrationTests.Api;

public sealed class AuditEventContinuationTokenProtectorTests
{
    [Fact]
    public void ProtectAndTryUnprotect_RoundTripsBoundCursor()
    {
        var tokenProtector = new AuditEventContinuationTokenProtector(
            new EphemeralDataProtectionProvider());
        var query = new AuditEventQuery(
            new AuditEventQueryFilters(
                null,
                "account.read",
                "actor",
                "account",
                "a-1",
                new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero),
                null),
            25,
            10,
            40);

        var token = tokenProtector.Protect(query);
        var isValid = tokenProtector.TryUnprotect(token, out var decodedQuery);

        Assert.True(isValid);
        Assert.Equal(query, decodedQuery);
    }

    [Fact]
    public void TryUnprotect_WithTamperedToken_Rejects()
    {
        var tokenProtector = new AuditEventContinuationTokenProtector(
            new EphemeralDataProtectionProvider());
        var token = tokenProtector.Protect(new AuditEventQuery(
            new AuditEventQueryFilters(null, null, null, null, null, null, null),
            50,
            1,
            2));
        var replacement = token[^1] == 'A' ? 'B' : 'A';
        var tampered = token[..^1] + replacement;

        var isValid = tokenProtector.TryUnprotect(tampered, out var decodedQuery);

        Assert.False(isValid);
        Assert.Null(decodedQuery);
    }
}
