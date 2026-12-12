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

### Webbappen live

**http://qassem-arenden.runasp.net**

Logga in med ett av testkontona nedan. Knapparna under "Testa som" fyller i e-post och lösenord. Webbappen är en skoluppgift och har ingen koppling till Polestar.

### Teknik

- **Backend:** .NET 10 Web API med Controllers, Services och EF Core
- **Databas:** SQL Server (LocalDB lokalt)
- **Inloggning:** JWT med tre roller
- **Webbapp:** React 19, TypeScript, Vite och React Router
- **Tester:** xUnit med unit tester och integrationstester (WebApplicationFactory). Vitest och Testing Library för webbappen.
- **CI:** GitHub Actions bygger och testar API:t och webbappen vid varje pull request.
- **Drift:** MonsterASP.NET

### Struktur

| Mapp | Innehåll |
|---|---|
| `src/PolestarArenden.Api` | API:t: Controllers, Services, Dtos, Models, Errors och Data (DbContext, migreringar och seed) |
| `tests/PolestarArenden.UnitTests` | Unit tester för services och affärsregler |
| `tests/PolestarArenden.IntegrationTests` | Integrationstester som anropar API:t med WebApplicationFactory |
| `frontend` | Webbappen. En mapp per del under `src/features`: auth, cases, queue och overview |
| `docs` | Dokumentationen från Del A |

### Kör lokalt

Krav: .NET 10 SDK, SQL Server LocalDB och Node.js 24.

**1. Starta API:t**

```
dotnet run --project src/PolestarArenden.Api
```

API:t startar på http://localhost:5062. Första gången skapas databasen och fylls med testkonton och 8 påhittade demoärenden.

**2. Starta webbappen** i en ny terminal

```
cd frontend
npm install
npm run dev
```

Öppna http://localhost:5173. Vite skickar alla anrop till `/api` vidare till API:t.

Du kan också köra allt från API:t: kör `npm run build` i `frontend`. Då hamnar webbappen i API:ts `wwwroot` och öppnas på http://localhost:5062.

### Testkonton

Alla konton är påhittade och har lösenordet `Test123!`.

| Roll | Namn | E-post | Verkstad |
|---|---|---|---|
| Verkstadsrådgivare | Erik Andersson | erik@goteborg.verkstad.test | Verkstad Göteborg |
| Verkstadsrådgivare | Maria Nilsson | maria@molndal.verkstad.test | Verkstad Mölndal |
| Handläggare | Sara Lindberg | sara@arenden.test | – |
| Teamledare | Johan Karlsson | johan@arenden.test | – |

Maria har ingen knapp på inloggningssidan, så hennes e-post och lösenord skrivs in för hand. Med henne syns det att en verkstad bara ser sin egen verkstads ärenden.

### Tester

API:t:

```
dotnet test
```

Webbappen:

```
cd frontend
npm test
npm run lint
npm run format:check
```

### Driftsättning

- Webbappen och API:t körs som en enda app hos MonsterASP.NET, på en gratisplan med IIS och SQL Server.
- `npm run build` lägger webbappen i API:ts `wwwroot`. API:t skickar `index.html` för alla adresser som inte börjar med `/api`, så att React Router fungerar när man laddar om sidan.
- API:t publiceras med Web Deploy från Visual Studio. Migreringarna körs när API:t startar.
- Connection string och JWT-nyckel ligger i `appsettings.Production.json`. Filen finns bara på min dator och på servern, aldrig i Git. Publiceringsprofilen finns inte heller i Git.
- I produktion används HSTS och omdirigering till HTTPS. På MonsterASP:s gratisplan aktiverar supporten certifikatet. Det är beställt men inte aktiverat än, så länken ovan använder http.
- Planen var Azure, men Azure for Students kunde inte bekräfta mitt student-id. Därför valde jag MonsterASP.NET, som har en gratisplan utan kreditkort.

### Inte byggt

Alla Must-stories är byggda. US-2.4, US-2.5, US-2.6, US-2.7, US-3.3 och MB-5 är inte byggda. Mer om det i [Reflektion](docs/reflektion.md).

### Säkerhet och reflektion

- [Säkerhet](docs/sakerhet.md)
- [Reflektion](docs/reflektion.md)

## Länkar

- GitHub Project: [Polestar ärenden](https://github.com/users/Qassem-AGH/projects/9)
- Klickbar prototyp: [Figma](https://www.figma.com/proto/lMBeRqGJikR1y7m3jrJvBj/Polestar-%C3%A4renden-%E2%80%93-prototyp?node-id=2-2&starting-point-node-id=2%3A2&scaling=min-zoom)
