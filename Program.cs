using System.Globalization;
using System.Numerics;

var builder = WebApplication.CreateBuilder(args);

// Read PORT from environment (required by Render and most cloud hosts)
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

// Replace with your sanitized email route:
app.MapGet("/kamillazarapova_gmail_com", (HttpContext context) =>
{
    var xRaw = context.Request.Query["x"].ToString();
    var yRaw = context.Request.Query["y"].ToString();

    if (!TryParseNatural(xRaw, out var x) || !TryParseNatural(yRaw, out var y))
    {
        return Results.Text("NaN", "text/plain");
    }

    var gcd = BigInteger.GreatestCommonDivisor(x, y);
    var lcm = (x / gcd) * y; // Divide first to avoid unnecessary intermediate growth

    return Results.Text(lcm.ToString(), "text/plain");
});

// Simple health/wake-up endpoint
app.MapGet("/", () => Results.Text("OK", "text/plain"));

app.Run();

static bool TryParseNatural(string input, out BigInteger value)
{
    value = default;
    if (string.IsNullOrEmpty(input))
        return false;

    // NumberStyles.None allows digits only (rejects spaces, '+', '-', decimals, etc.)
    if (!BigInteger.TryParse(input, NumberStyles.None, CultureInfo.InvariantCulture, out value))
        return false;

    return value > 0;
}
