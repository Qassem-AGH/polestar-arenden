# Polestar – ärenden om garanti och goodwill

![CI](https://github.com/Qassem-AGH/polestar-arenden/actions/workflows/ci.yml/badge.svg)

Inlämningsuppgift 1, Kunskapskontroll 1. Fiktivt case inspirerat av Polestar och byggt på offentlig information. Företaget har inte beställt något, och all data är påhittad.

## Del A: Förstå kunden

- [01 Företaget](docs/01-foretaget.md)
- [02 Kundfrågor](docs/02-kundfragor.md)
- [03 Use cases](docs/03-use-cases.md)
- [04 User stories](docs/04-user-stories.md)
- [05 Design](docs/05-design/README.md)
- [06 Teknisk plan](docs/06-teknisk-plan.md)
- [AI-logg](docs/ai-logg.md)
- [Skärmdumpar av GitHub Project](docs/board/README.md)

## Del B: Bygg och leverera

### Teknik

- **Backend:** .NET 10 Web API med Controllers, Services och EF Core
- **Databas:** SQL Server (LocalDB lokalt)
- **Inloggning:** JWT med tre roller
- **Tester:** xUnit, unit tester och integrationstester med WebApplicationFactory

### Kör lokalt

Krav: .NET 10 SDK och SQL Server LocalDB.

```
dotnet run --project src/PolestarArenden.Api
```

API:et startar på http://localhost:5062. Databasen skapas och fylls med testdata första gången.

### Testkonton

Alla konton är påhittade och har lösenordet `Test123!`.

| Roll | Namn | E-post | Verkstad |
|---|---|---|---|
| Verkstadsrådgivare | Erik Andersson | erik@goteborg.verkstad.test | Verkstad Göteborg |
| Verkstadsrådgivare | Maria Nilsson | maria@molndal.verkstad.test | Verkstad Mölndal |
| Handläggare | Sara Lindberg | sara@arenden.test | – |
| Teamledare | Johan Karlsson | johan@arenden.test | – |

### Tester

```
dotnet test
```

## Länkar

- GitHub Project: [Polestar ärenden](https://github.com/users/Qassem-AGH/projects/9)
- Klickbar prototyp: [Figma](https://www.figma.com/proto/lMBeRqGJikR1y7m3jrJvBj/Polestar-%C3%A4renden-%E2%80%93-prototyp?node-id=2-2&starting-point-node-id=2%3A2&scaling=min-zoom)