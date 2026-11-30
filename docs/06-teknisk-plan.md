# Teknisk plan

## Domänmodell

(kommer)

## Arkitektur

```mermaid
flowchart LR
  A[React] -->|HTTP + JWT| B[.NET 10 Web API]
  B -->|EF Core| C[(Databas)]
```

## API-endpoints

| Metod | Endpoint | Vad den gör | Vem får anropa |
|---|---|---|---|
| | | | |

## Behörighetsmatris

### Vad får varje roll göra?

| Handling | Verkstadsrådgivare | Handläggare | Teamledare |
|---|---|---|---|
| | | | |

### Vilken data ser varje roll?

| Roll | Ser |
|---|---|
| Verkstadsrådgivare | |
| Handläggare | |
| Teamledare | |

## Mätvärden

1. [mätvärde]: [hur det mäts]
2. [mätvärde]: [hur det mäts]
