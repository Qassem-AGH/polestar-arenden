# Teknisk plan

Planen bygger på use cases, user stories och kundens svar 7 december. Koden skrivs på engelska, därför har tabeller och endpoints engelska namn.

## Domänmodell (ER-diagram)

```mermaid
erDiagram
    WORKSHOP ||--o{ USER : "har anställda"
    WORKSHOP ||--o{ CASE : "skapar"
    USER ||--o{ CASE : "skapade"
    CASE ||--o{ DECISION : "får"
    CASE ||--o{ COMMENT : "har"
    CASE ||--o{ CASE_EVENT : "har historik"
    USER ||--o{ DECISION : "fattar"
    USER ||--o{ COMMENT : "skriver"
    USER ||--o{ CASE_EVENT : "gör"

    WORKSHOP {
        int Id PK
        string Name
        string City
    }
    USER {
        int Id PK
        string Email
        string PasswordHash
        string Name
        string Role "Verkstadsrådgivare, Handläggare eller Teamledare"
        int WorkshopId FK "bara för verkstadsrådgivare"
    }
    CASE {
        int Id PK "ärendenummer, börjar på 1001"
        int WorkshopId FK
        int CreatedById FK
        string Vin "chassinummer"
        string CarModel
        int RegistrationYear "registreringsår, valfritt"
        int Mileage "saknas i ett utkast som inte är ifyllt"
        string FaultType
        string FaultDescription
        decimal EstimatedCost "saknas i ett utkast som inte är ifyllt"
        string ProposedType "garanti eller goodwill"
        string DecidedType
        bool CarAtWorkshop
        string Status
        datetime CreatedAt
        datetime SubmittedAt
    }
    DECISION {
        int Id PK
        int CaseId FK
        int HandlerId FK
        string Outcome "Godkänt, Delvis godkänt eller Avslaget"
        decimal ApprovedAmount
        string Motivation
        datetime DecidedAt
        int TeamLeaderId FK "vid belopp över 20 000 kr"
        datetime TeamLeaderApprovedAt
    }
    COMMENT {
        int Id PK
        int CaseId FK
        int AuthorId FK
        string Text
        bool IsInternal "intern anteckning"
        datetime CreatedAt
    }
    CASE_EVENT {
        int Id PK
        int CaseId FK
        int UserId FK
        string FromStatus
        string ToStatus
        string Note
        datetime CreatedAt
    }
```

**Förklaring:**

- **Status** har fem värden: Utkast, Inskickat, Behöver mer information, Väntar på teamledare och Beslutat.
- Ett ärende kan få **flera beslut**, eftersom handläggaren kan öppna det igen. Gamla beslut tas aldrig bort (MB-4).
- **CASE_EVENT** sparar varje statusbyte med vem och när. Därifrån räknas beslutstiden och historiken visas.
- **IsInternal** styr om en kommentar är en intern anteckning som verkstaden aldrig får se.

## Arkitektur

```mermaid
flowchart LR
    subgraph Klient
        A[React + Vite]
    end
    subgraph Server[".NET 10 Web API"]
        B[Controllers] --> C[Services]
        C --> D[EF Core DbContext]
    end
    A -->|HTTP + JWT| B
        D --> E[(SQL Server)]
```

| Lager | Ansvar |
|---|---|
| **React** | Vyerna. Skickar JWT i varje anrop. Visar laddning och fel. |
| **Controllers** | Tar emot anrop, kontrollerar roll med `[Authorize]` och returnerar DTO:er. |
| **Services** | Affärsreglerna: statusbyten, regeln om 20 000 kr, att verkstaden bara ser sin egen data. |
| **EF Core** | Databasen med migreringar och seedade konton och testdata. |

**Databas:** SQL Server. Lokalt körs den med LocalDB, och i drift hos MonsterASP.NET. Planen var först Azure SQL Database, men Azure for Students kunde inte bekräfta mitt student-id.

## API-endpoints

| Metod | Endpoint | Vad den gör | Vem får anropa | Story |
|---|---|---|---|---|
| POST | /api/auth/login | Loggar in och returnerar en JWT | Alla | US-4.1 |
| GET | /api/cases | Listar ärenden. Verkstaden får bara sin egen verkstads. | Alla inloggade | US-1.2, MB-1 |
| GET | /api/cases/{id} | Ett ärende med beslut, kommentarer, historik och riktlinjen för goodwill | Alla inloggade (verkstad bara egna, annars 404) | US-1.2, US-2.7, MB-1, MB-5 |
| POST | /api/cases | Skapar ett ärende som utkast eller inskickat | Verkstadsrådgivare | US-1.1, US-1.3 |
| PUT | /api/cases/{id} | Ändrar ett utkast eller ett ärende som behöver mer information. Med `"submit": true` skickas det in. | Verkstadsrådgivare | US-1.3, US-1.4, MB-3 |
| DELETE | /api/cases/{id} | Tar bort ett utkast. Inskickade ärenden ger 403. | Verkstadsrådgivare | MB-3 |
| GET | /api/queue | Kön: inskickade ärenden, bilen står kvar först, sedan äldst först | Handläggare, teamledare | US-2.1 |
| POST | /api/cases/{id}/decision | Fattar beslut med motivering | Handläggare | US-2.2, MB-2, MB-4 |
| POST | /api/cases/{id}/request-info | Begär mer information från verkstaden | Handläggare | US-2.3 |
| GET | /api/cases/{id}/similar-decisions | Tidigare beslut för samma bilmodell | Handläggare | US-2.4 |
| POST | /api/cases/{id}/comments | Skriver en kommentar, eller en intern anteckning (bara Polestar) | Alla inloggade som får se ärendet | US-2.5, MB-5 |
| POST | /api/cases/{id}/reopen | Öppnar ett beslutat ärende igen | Handläggare | US-2.6 |
| GET | /api/teamleader/pending | Ärenden som väntar på teamledaren | Teamledare | US-3.2 |
| POST | /api/cases/{id}/teamleader-approval | Godkänner eller skickar tillbaka ett beslut över 20 000 kr | Teamledare | US-3.2 |
| GET | /api/stats | Beslutstider och mönster för en period | Teamledare | US-3.1, US-3.3 |

Felkoder: **400** vid valideringsfel, **401** om användaren inte är inloggad, **403** vid fel roll eller fel status, **404** för en annan verkstads data och **409** om ärendet redan har ett beslut.

## Behörighetsmatris

### Vad får varje roll göra?

| Funktion | Verkstadsrådgivare | Handläggare | Teamledare |
|---|---|---|---|
| Logga in | ✅ | ✅ | ✅ |
| Skapa ärende och spara utkast | ✅ | ❌ | ❌ |
| Ändra eller komplettera ärende | ✅ bara Utkast eller Behöver mer information | ❌ | ❌ |
| Ta bort ärende | ✅ bara utkast | ❌ | ❌ |
| Se kön | ❌ | ✅ | ✅ |
| Fatta beslut | ❌ | ✅ | ❌ |
| Begära mer information | ❌ | ✅ | ❌ |
| Öppna ett beslutat ärende igen | ❌ | ✅ | ❌ |
| Skriva kommentar | ✅ | ✅ | ✅ |
| Skriva intern anteckning | ❌ | ✅ | ✅ |
| Godkänna eller skicka tillbaka beslut över 20 000 kr | ❌ | ❌ | ✅ |
| Ändra en sparad motivering | ❌ | ❌ | ❌ |
| Se översikt och statistik | ❌ | ❌ | ✅ |

### Vilken data ser varje roll?

| Data | Verkstadsrådgivare | Handläggare | Teamledare |
|---|---|---|---|
| Ärenden | Bara den egna verkstadens | Alla utom utkast, även beslutade | Alla utom utkast, även beslutade |
| Utkast | Bara den egna verkstadens | Nej | Nej |
| Beslut och motivering | Den egna verkstadens ärenden | Alla | Alla |
| Kommentarer | Den egna verkstadens ärenden | Alla | Alla |
| Interna anteckningar | Aldrig | Alla | Alla |
| Historik | Den egna verkstadens ärenden | Alla | Alla |
| Statistik och beslutstider | Nej | Nej | Ja |
| Beslutstid per handläggare | Nej | Nej | Ja, bara som stöd |

Handläggare och teamledare ser alla ärenden som har skickats in, både de som väntar på beslut och de som redan är beslutade. Utkast syns bara för den egna verkstaden.

Allt annat nekas: **401** utan inloggning, **403** för fel roll och **404** för en annan verkstads ärenden, så att verkstaden inte ens får veta att ärendet finns.

## Mätvärden

### Mätvärde 1: Beslut inom två arbetsdagar

- **Vad mäts:** Andelen ärenden som får beslut inom två arbetsdagar.
- **Hur det mäts:** Från CASE_EVENT: tiden från Inskickat till Beslutat, minus tiden med status Behöver mer information. Visas för teamledaren i översikten.
- **Mål:** Kundens mål är beslut inom två arbetsdagar. Mitt förslag är att minst 90 % av ärendena ska klara det.

### Mätvärde 2: Lika beslut i lika ärenden

- **Vad mäts:** Hur ofta ärenden med samma bilmodell och feltyp får samma beslut.
- **Hur det mäts:** Från DECISION och CASE: gruppera besluten på bilmodell och feltyp, och räkna andelen som har gruppens vanligaste beslut.
- **Mål:** Andelen ska öka efter att handläggarna ser tidigare beslut för samma modell (US-2.4). Den första månaden blir utgångsläget.

Mätvärde 1 visar om beslutstiden blir kortare. Mätvärde 2 visar om problemet "svaren blir olika beroende på vem som svarar" blir mindre.