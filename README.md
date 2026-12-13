# LIA1 – Kundportal

En kundportal där kundbolag kan lämna webbönskemål och följa arbetet. Första etappen innehåller webbvärden och dess hälsokontroll.

## Köra och testa lokalt

Installera .NET 10 SDK. Kör följande från repots rot.

```sh
dotnet test Kundportal.slnx
dotnet run --project src/Kundportal.Web --launch-profile http
```

Öppna `http://localhost:5093/health`. Ett friskt svar har status 200 och texten `Healthy`. Testet startar samma webbapp på en tillfällig lokal port.

## Projekt och beroenden

| Projekt | Ansvar | Refererar till |
| --- | --- | --- |
| Kundportal.Web | HTTP, vyer och registrering av tjänster | Core och Infrastructure |
| Kundportal.Core | Domänregler och användningsfall | Inga andra projekt eller ramverkspaket |
| Kundportal.Infrastructure | Här kopplas senare Identity, EF Core och PostgreSQL in | Core |
| Kundportal.Web.Tests | Anropar den startade webbappen över HTTP | Web |

Besluten för LIA1-5 finns i [datamodell och statusbyten](src/Kundportal.Core/Domain/README.md) och [användningsfall och behörigheter](src/Kundportal.Core/Application/README.md). Ett separat Kundportal.Api för webbönskemål tillkommer i LIA1-11.
