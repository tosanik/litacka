# LitackaCardService

## Požadavky
- .NET SDK 8+ (doporuèeno 8 nebo 9)

## Konfigurace
API key je v `appsettings.json`:

- Auth:ApiKey = `dev-secret-key`
- CardApi:BaseUrl = `http://private-264465-litackaapi.apiary-mock.com`

Volitelnì lze pøepsat env promìnnými:
- `Auth__ApiKey`
- `CardApi__BaseUrl`

## Spuštìní
```bash
dotnet restore
dotnet run
