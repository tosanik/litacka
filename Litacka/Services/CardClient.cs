using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;

namespace LitackaCardService.Services;

public sealed class CardClient
{
    private readonly HttpClient _http;

    public CardClient(HttpClient http) => _http = http;

    public async Task<(DateOnly validTo, string state)> GetCardInfoAsync(string cardNumber, CancellationToken ct)
    {
        // 1) validity
        var validityJson = await _http.GetFromJsonAsync<JsonElement>($"/cards/{Uri.EscapeDataString(cardNumber)}/validity", ct);
        var validTo = ParseValidTo(validityJson);

        // 2) state
        var stateJson = await _http.GetFromJsonAsync<JsonElement>($"/cards/{Uri.EscapeDataString(cardNumber)}/state", ct);
        var state = ParseState(stateJson);

        return (validTo, state);
    }

    private static DateOnly ParseValidTo(JsonElement root)
    {
        var s =
            TryGetString(root, "validTo") ??
            TryGetString(root, "validUntil") ??
            TryGetString(root, "expiration") ??
            TryGetString(root, "end") ??
            TryGetFirstStringValue(root);

        if (string.IsNullOrWhiteSpace(s))
            throw new InvalidOperationException("Validity response did not contain a date.");

        // Pokus o parse více formátů
        var formats = new[]
        {
            "yyyy-MM-dd",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-ddTHH:mm:ssZ",
            "dd.MM.yyyy",
            "d.M.yyyy"
        };

        foreach (var f in formats)
        {
            if (DateTime.TryParseExact(s, f, CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var dt))
                return DateOnly.FromDateTime(dt);
        }

        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var dt2))
            return DateOnly.FromDateTime(dt2);

        throw new InvalidOperationException($"Could not parse validity date: '{s}'.");
    }

    private static string ParseState(JsonElement root)
    {
        return
            TryGetString(root, "state") ??
            TryGetString(root, "status") ??
            TryGetFirstStringValue(root) ??
            root.ToString();
    }

    private static string? TryGetString(JsonElement root, string propertyName)
    {
        if (root.ValueKind == JsonValueKind.Object &&
            root.TryGetProperty(propertyName, out var p) &&
            p.ValueKind == JsonValueKind.String)
            return p.GetString();

        return null;
    }

    private static string? TryGetFirstStringValue(JsonElement root)
    {
        if (root.ValueKind == JsonValueKind.String)
            return root.GetString();

        if (root.ValueKind == JsonValueKind.Object)
        {
            foreach (var prop in root.EnumerateObject())
            {
                if (prop.Value.ValueKind == JsonValueKind.String)
                    return prop.Value.GetString();
            }
        }

        return null;
    }
}
