# Use cases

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
    end

    VR --- UC1
    VR --- UC2
    HL --- UC3
    TL --- UC4
```

## UC-1: Skapa ärende

**Aktör:** Verkstadsrådgivare

**Förvillkor:** Verkstadsrådgivaren är inloggad. En kund har lämnat in en bil med ett fel som kanske täcks av garanti eller goodwill.

**Huvudflöde:**

1. Verkstadsrådgivaren klickar på "Nytt ärende".
2. Systemet visar ett formulär.
3. Verkstadsrådgivaren fyller i chassinummer, bilmodell, mätarställning, feltyp (till exempel batteri, laddning eller elektronik), beskrivning av felet, uppskattad kostnad och om ärendet gäller garanti eller goodwill.
4. Verkstadsrådgivaren klickar på "Skicka".
5. Systemet kontrollerar att alla obligatoriska fält är ifyllda.
6. Systemet sparar ärendet med status "Ny" och visar ärendenumret.

**Alternativa flöden:**

- 4a. Verkstadsrådgivaren klickar på "Avbryt" i stället. Systemet sparar ingenting och visar listan med ärenden.

**Felflöden:**

- 1a. Användaren är inte inloggad. Systemet nekar med 401.
- 1b. Användaren är inloggad som handläggare eller teamledare. Systemet nekar med 403, eftersom bara verkstadsrådgivare får skapa ärenden.
- 5a. Ett obligatoriskt fält saknas. Systemet visar vilket fält som saknas och sparar inte ärendet.
- 5b. Chassinumret har fel format. Systemet visar ett felmeddelande och sparar inte ärendet.

## UC-2: Följa ärende

**Aktör:** Verkstadsrådgivare

**Förvillkor:** Verkstadsrådgivaren är inloggad.

**Huvudflöde:**

1. Verkstadsrådgivaren öppnar sidan "Verkstadens ärenden".
2. Systemet visar en lista med alla ärenden från verkstadsrådgivarens verkstad, med status för varje ärende.
3. Verkstadsrådgivaren klickar på ett ärende.
4. Systemet visar ärendets status, beslut och motivering samt historiken (vem gjorde vad och när).

**Alternativa flöden:**

- 2a. Verkstaden har inga ärenden än. Systemet visar texten "Inga ärenden ännu".
- 4a. Handläggaren har inte fattat något beslut än. Systemet visar texten "Inget beslut än" i stället för beslut och motivering.

**Felflöden:**

- 1a. Användaren är inte inloggad. Systemet nekar med 401.
- 3a. Verkstadsrådgivaren försöker öppna ett ärende från en annan verkstad, till exempel genom att ändra numret i adressen. Systemet svarar med 404 och visar ingen data.

## UC-3: Fatta beslut med motivering

**Aktör:** Handläggare

**Förvillkor:** Handläggaren är inloggad. Det finns ett ärende med status "Ny".

**Huvudflöde:**

1. Handläggaren öppnar listan med nya ärenden.
2. Handläggaren klickar på ett ärende.
3. Systemet visar all information om ärendet.
4. Handläggaren väljer ett beslut: godkänt eller avslaget.
5. Handläggaren skriver en motivering och klickar på "Spara beslut".
6. Systemet sparar beslutet, ändrar status till "Beslutad" och sparar i historiken vem som beslutade och när.

**Alternativa flöden:**

- 4a. Det saknas information i ärendet. Handläggaren klickar på "Begär komplettering" och skriver vad som saknas. Systemet ändrar status till "Väntar på verkstaden". När verkstaden har lagt till informationen fortsätter flödet från steg 3.

**Felflöden:**

- 1a. Användaren är inte inloggad. Systemet nekar med 401.
- 1b. Användaren är inloggad som verkstadsrådgivare. Systemet nekar med 403, eftersom bara handläggare får fatta beslut.
- 5a. Motiveringen saknas. Systemet visar ett felmeddelande och sparar inte beslutet.
- 5b. Ärendet har redan ett beslut. Systemet nekar och visar att ärendet redan är beslutat.

## UC-4: Se handläggningstider

**Aktör:** Teamledare

**Förvillkor:** Teamledaren är inloggad.

**Huvudflöde:**

1. Teamledaren öppnar sidan "Översikt".
2. Systemet visar den genomsnittliga handläggningstiden (från att ärendet skapades till beslutet), antal ärenden per status och de vanligaste feltyperna.
3. Teamledaren väljer en period, till exempel de senaste 30 dagarna.
4. Systemet visar siffrorna för den valda perioden.

**Alternativa flöden:**

- 2a. Inga ärenden har fått beslut än. Systemet visar texten "Inga beslut ännu" i stället för handläggningstiden.

**Felflöden:**

- 1a. Användaren är inte inloggad. Systemet nekar med 401.
- 1b. Användaren är inloggad som verkstadsrådgivare eller handläggare. Systemet nekar med 403, eftersom bara teamledare får se översikten.
