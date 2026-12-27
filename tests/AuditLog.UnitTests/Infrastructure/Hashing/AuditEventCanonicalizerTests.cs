using System.Text;
using System.Text.Json;
using AuditLog.Infrastructure.Hashing;
using Jcs.Net;

namespace AuditLog.UnitTests.Infrastructure.Hashing;

public class AuditEventCanonicalizerTests
{
    private readonly AuditEventCanonicalizer _canonicalizer = new();

    [Fact]
    public void CanonicalizeToUtf8_WithRfc8785Example_ReturnsExactCanonicalBytes()
    {
        const string input = """
            {
              "numbers": [333333333.33333329, 1E30, 4.50, 2e-3, 0.000000000000000000000000001],
              "string": "\u20ac$\u000F\u000aA'\u0042\u0022\u005c\\\"\/",
              "literals": [null, true, false]
            }
            """;
        const string expected =
            """{"literals":[null,true,false],"numbers":[333333333.3333333,1e+30,4.5,0.002,1e-27],"string":"€$\u000f\nA'B\"\\\\\"/"}""";

        var actual = Canonicalize(input);

        Assert.Equal(expected, Encoding.UTF8.GetString(actual));
        Assert.Equal(Encoding.UTF8.GetBytes(expected), actual);
        Assert.False(
            actual.Length >= 3 &&
            actual[0] == 0xEF &&
            actual[1] == 0xBB &&
            actual[2] == 0xBF);
    }

    [Fact]
    public void CanonicalizeToUtf8_WithRfc8785SortingExample_UsesUtf16CodeUnitOrdering()
    {
        const string input =
            """{"\u20ac":"Euro Sign","\r":"Carriage Return","\ufb33":"Hebrew Letter Dalet With Dagesh","1":"One","\ud83d\ude00":"Emoji: Grinning Face","\u0080":"Control","\u00f6":"Latin Small Letter O With Diaeresis"}""";
        var expected =
            "{\"\\r\":\"Carriage Return\",\"1\":\"One\",\"" +
            '\u0080' +
            "\":\"Control\",\"ö\":\"Latin Small Letter O With Diaeresis\",\"€\":\"Euro Sign\",\"😀\":\"Emoji: Grinning Face\",\"דּ\":\"Hebrew Letter Dalet With Dagesh\"}";

        Assert.Equal(expected, Encoding.UTF8.GetString(Canonicalize(input)));
    }

    [Fact]
    public void CanonicalizeToUtf8_WithNestedObjectsAndArrays_SortsObjectsAndPreservesArrayOrder()
    {
        const string input = """{"z":[{"b":2,"a":1},3],"a":{"y":2,"x":1}}""";

        Assert.Equal(
            """{"a":{"x":1,"y":2},"z":[{"a":1,"b":2},3]}""",
            Encoding.UTF8.GetString(Canonicalize(input)));
    }

    [Theory]
    [InlineData("""{"a":1,"a":2}""")]
    [InlineData("""{"outer":{"a":1,"\u0061":2}}""")]
    public void CanonicalizeToUtf8_WithDuplicatePropertyNames_ThrowsJcsException(string json)
    {
        Assert.Throws<JcsException>(() => Canonicalize(json));
    }

    [Theory]
    [InlineData("-0")]
    [InlineData("-0.0")]
    [InlineData("-0e0")]
    public void CanonicalizeToUtf8_WithNegativeZero_ThrowsArgumentException(string json)
    {
        Assert.Throws<ArgumentException>(() => Canonicalize(json));
    }

    [Theory]
    [InlineData("1e400")]
    [InlineData("-1e400")]
    [InlineData("1e-324")]
    public void CanonicalizeToUtf8_WithNumberOutsideFiniteBinary64Range_ThrowsArgumentException(
        string json)
    {
        Assert.Throws<ArgumentException>(() => Canonicalize(json));
    }

    [Theory]
    [InlineData("1.7976931348623157e308")]
    [InlineData("5e-324")]
    [InlineData("0")]
    [InlineData("0.000e-999")]
    public void CanonicalizeToUtf8_WithFiniteBinary64BoundaryNumber_Succeeds(string json)
    {
        Assert.NotEmpty(Canonicalize(json));
    }

    [Theory]
    [InlineData("""{"value":"\u0000"}""")]
    [InlineData("""{"\u0000":"value"}""")]
    [InlineData("""{"outer":{"value":"\u0000"}}""")]
    [InlineData("""{"outer":[{"\u0000":"value"}]}""")]
    public void CanonicalizeToUtf8_WithU0000_ThrowsArgumentException(string json)
    {
        var exception = Assert.Throws<ArgumentException>(() => Canonicalize(json));

        Assert.Equal("element", exception.ParamName);
    }

    [Fact]
    public void CanonicalizeToUtf8_WithMaximumNestingDepth_Succeeds()
    {
        Assert.NotEmpty(Canonicalize(NestedArrays(64)));
    }

    [Fact]
    public void CanonicalizeToUtf8_WithNestingBeyondMaximumDepth_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Canonicalize(NestedArrays(65)));
    }

    private byte[] Canonicalize(string json)
    {
        using var document = JsonDocument.Parse(
            json,
            new JsonDocumentOptions { MaxDepth = 128 });

        return _canonicalizer.CanonicalizeToUtf8(document.RootElement);
    }

    private static string NestedArrays(int depth)
    {
        return string.Concat(Enumerable.Repeat("[", depth)) +
               "0" +
               string.Concat(Enumerable.Repeat("]", depth));
    }
}
