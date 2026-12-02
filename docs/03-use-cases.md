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

## UC-2: [namn]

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
