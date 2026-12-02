# Use cases

## Use case-diagram

(kommer)

## UC-1: Skapa ärende

**Aktör:** Verkstadsrådgivare

**Förvillkor:** Verkstadsrådgivaren är inloggad. En kund har lämnat in en bil med ett fel som kanske täcks av garanti eller goodwill.

**Huvudflöde:**

1. Verkstadsrådgivaren klickar på "Nytt ärende".
2. Systemet visar ett formulär.
3. Verkstadsrådgivaren fyller i chassinummer, bilmodell, mätarställning, beskrivning av felet, uppskattad kostnad och om ärendet gäller garanti eller goodwill.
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
- 4a. Handläggaren har inte fattat något beslut än. Systemet visar status "Väntar på beslut" i stället för beslut och motivering.

**Felflöden:**

- 1a. Användaren är inte inloggad. Systemet nekar med 401.
- 3a. Verkstadsrådgivaren försöker öppna ett ärende från en annan verkstad, till exempel genom att ändra numret i adressen. Systemet svarar med 404 och visar ingen data.

## UC-3: [namn]

**Aktör:**

**Förvillkor:**

**Huvudflöde:**

1.
2.
3.

**Alternativa flöden:**

-

**Felflöden:**

-

## UC-4: [namn]

**Aktör:**

**Förvillkor:**

**Huvudflöde:**

1.
2.
3.

**Alternativa flöden:**

-

**Felflöden:**

-
