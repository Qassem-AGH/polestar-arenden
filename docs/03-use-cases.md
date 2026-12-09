# Use cases

Use cases är uppdaterade efter kundens svar 7 december.

## Use case-diagram

```mermaid
flowchart LR
    VR["👤 Verkstadsrådgivare"]
    HL["👤 Handläggare"]
    TL["👤 Teamledare"]

    subgraph System["Ärendesystem för garanti och goodwill"]
        UC1(["UC-1: Skapa ärende"])
        UC2(["UC-2: Följa ärende"])
        UC3(["UC-3: Fatta beslut med motivering"])
        UC4(["UC-4: Se handläggningstider"])
        UC5(["UC-5: Kommentera ärende"])
        UC6(["UC-6: Godkänna stora belopp"])
    end

    VR --- UC1
    VR --- UC2
    VR --- UC5
    HL --- UC3
    HL --- UC5
    TL --- UC4
    TL --- UC5
    TL --- UC6
```

## Statusar

```mermaid
stateDiagram-v2
    state "Behöver mer information" as Info
    state "Väntar på teamledare" as Teamledare
    [*] --> Utkast
    Utkast --> Inskickat: Verkstaden skickar in
    Inskickat --> Info: Handläggaren begär mer information
    Info --> Inskickat: Verkstaden kompletterar
    Inskickat --> Beslutat: Handläggaren beslutar
    Inskickat --> Teamledare: Beslut över 20 000 kr
    Teamledare --> Beslutat: Teamledaren godkänner
    Teamledare --> Inskickat: Teamledaren skickar tillbaka
    Beslutat --> Inskickat: Handläggaren öppnar igen
```

## UC-1: Skapa ärende

**Aktör:** Verkstadsrådgivare

**Förvillkor:** Verkstadsrådgivaren är inloggad. En kund har lämnat in en bil med ett fel som kanske täcks av garanti eller goodwill.

**Huvudflöde:**

1. Verkstadsrådgivaren klickar på "Nytt ärende".
2. Systemet visar ett formulär.
3. Verkstadsrådgivaren fyller i chassinummer, bilmodell, registreringsår, mätarställning, feltyp, felbeskrivning, uppskattad kostnad, föreslagen typ (garanti eller goodwill) och om bilen står kvar på verkstaden.
4. Verkstadsrådgivaren klickar på "Skicka in".
5. Systemet kontrollerar att de obligatoriska fälten är ifyllda: chassinummer, mätarställning, felbeskrivning, uppskattad kostnad och typ.
6. Systemet sparar ärendet med status "Inskickat", sparar tiden och visar ärendenumret.

Registreringsår är valfritt, eftersom kunden inte nämnde det bland de obligatoriska fälten. Det behövs för att visa riktlinjen för goodwill i UC-3.

**Alternativa flöden:**

- 4a. Verkstadsrådgivaren klickar på "Spara utkast". Systemet sparar ärendet med status "Utkast". Verkstadsrådgivaren kan ändra utkastet senare och skicka in det.
- 5a. Det finns redan ett öppet ärende med samma chassinummer. Systemet visar en varning, men verkstadsrådgivaren kan ändå skicka in ärendet.

**Felflöden:**

- 1a. Användaren är inte inloggad. Systemet nekar med 401.
- 1b. Användaren är inloggad som handläggare eller teamledare. Systemet nekar med 403, eftersom bara verkstadsrådgivare får skapa ärenden.
- 5b. Ett obligatoriskt fält saknas. Systemet visar vilket fält som saknas och sparar inte ärendet.
- 5c. Chassinumret har fel format. Systemet visar ett felmeddelande och sparar inte ärendet.

## UC-2: Följa ärende

**Aktör:** Verkstadsrådgivare

**Förvillkor:** Verkstadsrådgivaren är inloggad.

**Huvudflöde:**

1. Verkstadsrådgivaren öppnar sidan "Verkstadens ärenden".
2. Systemet visar alla ärenden från verkstadsrådgivarens verkstad, med status för varje ärende.
3. Verkstadsrådgivaren klickar på ett ärende.
4. Systemet visar ärendets status, beslut och motivering, kommentarer och historiken. Interna anteckningar visas inte.

**Alternativa flöden:**

- 2a. Verkstaden har inga ärenden än. Systemet visar texten "Inga ärenden ännu".
- 4a. Handläggaren har inte fattat något beslut än. Systemet visar texten "Inget beslut än".
- 4b. Ärendet har status "Behöver mer information". Verkstadsrådgivaren ändrar ärendet, skriver en kommentar och skickar in det igen. Systemet ändrar status till "Inskickat".

**Felflöden:**

- 1a. Användaren är inte inloggad. Systemet nekar med 401.
- 3a. Verkstadsrådgivaren försöker öppna ett ärende från en annan verkstad, till exempel genom att ändra numret i adressen. Systemet svarar med 404 och visar ingen data.
- 4c. Verkstadsrådgivaren försöker ändra eller ta bort ett inskickat ärende. Systemet nekar med 403.

## UC-3: Fatta beslut med motivering

**Aktör:** Handläggare

**Förvillkor:** Handläggaren är inloggad. Det finns ett ärende med status "Inskickat".

**Huvudflöde:**

1. Handläggaren öppnar kön.
2. Systemet visar inskickade ärenden, äldst först. Ärenden där bilen står kvar på verkstaden visas överst.
3. Handläggaren klickar på ett ärende.
4. Systemet visar all information om ärendet, historiken, tidigare beslut för samma bilmodell och riktlinjen för goodwill: bilen ska vara yngre än 5 år och ha gått under 100 000 km. Systemet markerar om bilen inte uppfyller riktlinjen, eller om registreringsår saknas.
5. Handläggaren bestämmer typ (garanti eller goodwill) och väljer ett beslut: godkänt, delvis godkänt eller avslaget.
6. Handläggaren skriver en motivering och klickar på "Spara beslut".
7. Systemet sparar beslutet, ändrar status till "Beslutat" och sparar i historiken vem som beslutade och när.

**Alternativa flöden:**

- 5a. Det saknas information. Handläggaren klickar på "Begär mer information" och skriver vad som saknas. Systemet ändrar status till "Behöver mer information". Tiden hos verkstaden räknas inte i beslutstiden.
- 5b. Handläggaren väljer "delvis godkänt" och skriver hur stort belopp Polestar betalar.
- 6a. Handläggaren skriver en intern anteckning som verkstaden inte ser.
- 7a. Beloppet som Polestar betalar är över 20 000 kr. Systemet ändrar status till "Väntar på teamledare" i stället för "Beslutat" (se UC-6).
- 3a. Ärendet har redan status "Beslutat" och ny information har kommit. Handläggaren klickar på "Öppna igen". Systemet ändrar status till "Inskickat" och sparar det i historiken.

**Felflöden:**

- 1a. Användaren är inte inloggad. Systemet nekar med 401.
- 1b. Användaren är inloggad som verkstadsrådgivare. Systemet nekar med 403, eftersom bara handläggare får fatta beslut.
- 6b. Motiveringen saknas. Systemet visar ett felmeddelande och sparar inte beslutet.
- 6c. Beslutet är "delvis godkänt" men beloppet saknas eller är större än den uppskattade kostnaden. Systemet visar ett felmeddelande och sparar inte beslutet.

## UC-4: Se handläggningstider

**Aktör:** Teamledare

**Förvillkor:** Teamledaren är inloggad.

**Huvudflöde:**

1. Teamledaren öppnar sidan "Översikt".
2. Systemet visar den genomsnittliga beslutstiden (från att ärendet skickades in till beslutet, minus tiden hos verkstaden), andelen beslut inom två arbetsdagar, antal ärenden per verkstad och de vanligaste felen per bilmodell.
3. Teamledaren väljer en period, till exempel de senaste 30 dagarna.
4. Systemet visar siffrorna för den valda perioden.

**Alternativa flöden:**

- 2a. Inga ärenden har fått beslut än. Systemet visar texten "Inga beslut ännu".

**Felflöden:**

- 1a. Användaren är inte inloggad. Systemet nekar med 401.
- 1b. Användaren är inloggad som verkstadsrådgivare eller handläggare. Systemet nekar med 403, eftersom bara teamledare får se översikten.

## UC-5: Kommentera ärende

**Aktör:** Verkstadsrådgivare, handläggare och teamledare

**Förvillkor:** Användaren är inloggad och kan se ärendet.

**Huvudflöde:**

1. Användaren öppnar ett ärende.
2. Användaren skriver en kommentar och klickar på "Skicka".
3. Systemet sparar kommentaren med namn och tid och visar den i ärendets kommentarstråd.

**Alternativa flöden:**

- 2a. Handläggaren eller teamledaren markerar kommentaren som "Intern anteckning". Systemet visar den bara för Polestar.

**Felflöden:**

- 1a. Användaren är inte inloggad. Systemet nekar med 401.
- 2b. Kommentaren är tom. Systemet sparar ingenting och visar ett felmeddelande.
- 3a. En verkstadsrådgivare försöker läsa interna anteckningar, till exempel direkt via API:t. Systemet skickar aldrig interna anteckningar till verkstaden (MB-5).

## UC-6: Godkänna stora belopp

**Aktör:** Teamledare

**Förvillkor:** Teamledaren är inloggad. Det finns ett ärende med status "Väntar på teamledare".

**Huvudflöde:**

1. Teamledaren öppnar listan "Väntar på ditt godkännande" i översikten.
2. Teamledaren klickar på ett ärende.
3. Systemet visar vyn "Ärende – teamledare" med ärendet, handläggarens beslut, belopp och motivering.
4. Teamledaren klickar på "Godkänn".
5. Systemet ändrar status till "Beslutat" och sparar i historiken vem som godkände och när.

**Alternativa flöden:**

- 4a. Teamledaren klickar på "Skicka tillbaka" och skriver en kommentar. Systemet ändrar status till "Inskickat", så att handläggaren kan fatta ett nytt beslut. Det gamla beslutet finns kvar i historiken.

**Felflöden:**

- 1a. Användaren är inte inloggad. Systemet nekar med 401.
- 1b. Användaren är inloggad som verkstadsrådgivare eller handläggare. Systemet nekar med 403.
- 4b. Teamledaren försöker ändra handläggarens motivering. Systemet nekar med 403, eftersom teamledaren inte får ändra motiveringen.
