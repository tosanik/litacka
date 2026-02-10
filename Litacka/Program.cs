using LitackaCardService.Models;
using LitackaCardService.Services;

var builder = WebApplication.CreateBuilder(args);

// HttpClient pro mock API
builder.Services.AddHttpClient<CardClient>(client =>
{
    var baseUrl = builder.Configuration["CardApi:BaseUrl"];
    if (string.IsNullOrWhiteSpace(baseUrl))
        throw new InvalidOperationException("Missing configuration: CardApi:BaseUrl");

    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

// API-key middleware (ochrání vše kromì /health)
app.UseMiddleware<ApiKeyAuth>();

// 1) public endpoint
app.MapGet("/health", () => Results.Text("OK"));

// 3) secured endpoint
app.MapGet("/cards/{cardNumber}", async (string cardNumber, CardClient client, CancellationToken ct) =>
{
    var (validTo, state) = await client.GetCardInfoAsync(cardNumber, ct);

    // formát: den.mìsíc.rok (bez nul) => d.M.yyyy
    var validUntil = validTo.ToString("d.M.yyyy");

    return Results.Ok(new CardResultDto(
        CardNumber: cardNumber,
        ValidUntil: validUntil,
        State: state
    ));
});

app.Run();
