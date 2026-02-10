# LitackaCardService

## Požadavky
- .NET SDK 8+ (doporučeno 8 nebo 9)

## Konfigurace
API key je v `appsettings.json`:

- Auth:ApiKey = `dev-secret-key`
- CardApi:BaseUrl = `http://private-264465-litackaapi.apiary-mock.com`

Volitelně lze přepsat env proměnnými:
- `Auth__ApiKey`
- `CardApi__BaseUrl`

## Spuštění
```bash
dotnet restore
dotnet run
