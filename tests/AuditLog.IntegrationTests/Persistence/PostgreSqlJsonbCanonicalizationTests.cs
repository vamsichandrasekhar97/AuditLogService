using System.Text.Json;
using AuditLog.Infrastructure.Hashing;
using Npgsql;
using NpgsqlTypes;

namespace AuditLog.IntegrationTests.Persistence;

public sealed class PostgreSqlJsonbCanonicalizationTests
{
    private readonly AuditEventCanonicalizer _canonicalizer = new();

    public static IEnumerable<object[]> JsonCases =>
    [
        [
            "Nested objects and array ordering",
            """{"z":[{"b":2,"a":1},3],"a":{"y":2,"x":1}}"""
        ],
        [
            "Unicode and escaped strings",
            """{"emoji":"\ud83d\ude00","text":"\u20ac$\u000f\u000aA'\u0042\u0022\u005c\\\"\/"}"""
        ],
        [
            "Property ordering with Unicode names",
            """{"€":"Euro","1":"One","\u0080":"Control","😀":"Emoji","ö":"Latin"}"""
        ],
        [
            "JCS number formatting",
            """{"values":[333333333.33333329,1E30,4.50,2e-3,0.000000000000000000000000001]}"""
        ],
        [
            "Finite binary64 boundary numbers",
            """{"maximum":1.7976931348623157e308,"minimum":5e-324,"zero":0}"""
        ],
        [
            "Nested JSON literals",
            """{"values":[null,true,false,{"empty":[]}]}"""
        ]
    ];

    [Theory]
    [MemberData(nameof(JsonCases))]
    public async Task JsonbRoundTrip_PreservesJcsCanonicalUtf8(
        string caseName,
        string originalJson)
    {
        var connectionString =
            PostgreSqlTestDatabaseFixture.GetJsonbRoundTripConnectionString();
        using var originalDocument = JsonDocument.Parse(originalJson);
        var originalCanonicalBytes =
            _canonicalizer.CanonicalizeToUtf8(originalDocument.RootElement);

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();

        await using (var createTable = new NpgsqlCommand(
                         "CREATE TEMP TABLE jcs_jsonb_round_trip (payload jsonb NOT NULL) " +
                         "ON COMMIT DROP",
                         connection,
                         transaction))
        {
            await createTable.ExecuteNonQueryAsync();
        }

        await using (var insert = new NpgsqlCommand(
                         "INSERT INTO jcs_jsonb_round_trip (payload) VALUES (@payload)",
                         connection,
                         transaction))
        {
            insert.Parameters.Add(new NpgsqlParameter("payload", NpgsqlDbType.Jsonb)
            {
                Value = originalJson
            });
            await insert.ExecuteNonQueryAsync();
        }

        string retrievedJson;
        await using (var select = new NpgsqlCommand(
                         "SELECT payload::text FROM jcs_jsonb_round_trip",
                         connection,
                         transaction))
        {
            retrievedJson = (string)(await select.ExecuteScalarAsync())!;
        }

        using var retrievedDocument = JsonDocument.Parse(retrievedJson);
        var retrievedCanonicalBytes =
            _canonicalizer.CanonicalizeToUtf8(retrievedDocument.RootElement);

        Assert.True(
            originalCanonicalBytes.AsSpan().SequenceEqual(retrievedCanonicalBytes),
            $"PostgreSQL JSONB changed canonical UTF-8 bytes for case '{caseName}'.");
    }
}
