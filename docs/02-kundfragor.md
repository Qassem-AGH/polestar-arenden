# Kundfrågor

Mina frågor till kunden, kundens svar och vad varje svar ändrade i min lösning. Frågorna ställdes på Learnpoint 1 december. Kunden svarade 7 december.

## Mina frågor

### 1. Vilka steg går ett ärende igenom, från start till slut?

**Svar:** Utkast → Inskickat → Behöver mer information (tillbaka till verkstaden) → Beslutat. Över 20 000 kr: Väntar på teamledare innan Beslutat.

**Vad svaret ändrade:** Jag bytte mina egna statusar (Ny, Väntar på verkstaden, Beslutad) mot kundens: Utkast, Inskickat, Behöver mer information, Väntar på teamledare och Beslutat. De används nu i use cases, user stories och datamodellen.

### 2. Vad händer om verkstaden inte håller med om beslutet?

**Svar:** Verkstaden kan svara med en kommentar i ärendet. Ett nytt beslut kräver ett nytt ärende eller att handläggaren öppnar det igen.

**Vad svaret ändrade:** Ingen egen knapp för att invända. Verkstaden använder kommentarstråden, och handläggaren kan öppna ärendet igen (se fråga 10).

### 3. Får verkstaden ändra eller ta bort ett ärende efter att det är skickat?

**Svar:** Ändra: bara som utkast eller när vi bett om mer information. Ta bort: aldrig efter att det skickats.

**Vad svaret ändrade:** Verkstaden kan bara ändra ärenden med status Utkast eller Behöver mer information. Ett inskickat ärende kan inte tas bort. Det blev en missbruksberättelse.

### 4. Vem skapar konton för verkstäder och handläggare?

**Svar:** En admin hos Polestar skapar konton. Seedade konton räcker i första versionen.

**Vad svaret ändrade:** Inget admingränssnitt i första versionen (Won't). Konton för alla roller skapas som testdata (seed) i databasen.

### 5. Ser alla på samma verkstad varandras ärenden, eller bara sina egna?

**Svar:** Alla på samma verkstad ser verkstadens ärenden.

**Vad svaret ändrade:** Bekräftade UC-2: listan visar alla ärenden från den egna verkstaden. Ärenden från andra verkstäder ger 404.

### 6. Får verkstaden se interna kommentarer från handläggarna?

**Svar:** Nej. Handläggarna kan skriva interna anteckningar som verkstaden inte ser.

**Vad svaret ändrade:** Nytt: interna anteckningar för handläggare. De finns i behörighetsmatrisen, och det blev en missbruksberättelse (MB-5) att verkstaden inte får se dem.

### 7. Får teamledaren ändra ett beslut som en handläggare har tagit?

**Svar:** Nej, teamledaren godkänner eller avslår stora belopp men ändrar inte handläggarens motivering.

**Vad svaret ändrade:** Teamledaren fick en ny uppgift: godkänna beslut över 20 000 kr eller skicka tillbaka dem till handläggaren (status Väntar på teamledare, US-3.2). Teamledaren kan inte ändra motiveringen.

### 8. Ska verkstaden och handläggaren kunna chatta i ärendet, i stället för mejl och telefon?

**Svar:** Ja, en kommentarstråd i ärendet. Ingen chatt i realtid behövs.

**Vad svaret ändrade:** En kommentarstråd i ärendet för verkstad och handläggare (UC-5). Chatt i realtid är Won't.

### 9. Ska handläggaren kunna se gamla beslut för samma fel eller samma bilmodell?

**Svar:** Ja, tidigare beslut för samma modell är till stor hjälp för att svaren ska bli lika.

**Vad svaret ändrade:** Handläggaren ser tidigare beslut för samma bilmodell när hen beslutar (Should). Därför finns fältet bilmodell kvar i ärendet.

### 10. Ska man kunna öppna ett stängt ärende igen om det kommer ny information?

**Svar:** Ja, handläggaren kan öppna ett beslutat ärende igen om ny information kommer. Det syns i historiken.

**Vad svaret ändrade:** Handläggaren kan öppna ett beslutat ärende igen. Det sparas i historiken med vem och när.

## Svar på andras frågor som påverkade min lösning

| Fråga från en annan student | Svar i korthet | Vad svaret ändrade |
|---|---|---|
| Vilken information är obligatorisk? | Chassinummer, mätarställning, felbeskrivning, uppskattad kostnad och typ. Bilder är bra att ha. | Obligatoriska fält i UC-1. Bilder blev Could. |
| Vilka beslut kan handläggaren ta? | Godkänt, Delvis godkänt (med belopp) eller Avslaget. Motivering måste finnas. | "Delvis godkänt" med belopp finns i UC-3. |
| Hur mäts beslutstiden? | Från inskickat till beslut, minus tiden hos verkstaden. Mål: två arbetsdagar. | Blev mätvärde 1 i den tekniska planen. |
| Vad är viktigast? | Skapa ärende, besluta med motivering och se beslutstiden. | Detta är mina Must-stories. |
| Hur får handläggaren sina ärenden? | Gemensam kö, äldst först. Bilen står kvar: de ärendena går först. | Ny kryssruta "Bilen står kvar" och sortering i kön. |
| Vem bestämmer garanti eller goodwill? | Verkstaden föreslår, handläggaren bestämmer. Goodwill: yngre än 5 år och under 100 000 km. | Handläggaren kan ändra typ. Ärendet fick fältet registreringsår, och riktlinjen visas i vyn Ärende – beslut med en markering om bilen inte uppfyller den (US-2.7, Should). |
| Vilka mönster vill ni se? | Samma fel på samma modell, antal ärenden per verkstad och beslutstid. | Teamledarens översikt (UC-4). |
| Utkast? | Ja. | Status Utkast i UC-1. |
| Flera ärenden på samma bil? | Visa en varning om ett öppet ärende finns på samma chassinummer. | Varning i UC-1 (Could). |
| Notiser? | En notislista i appen räcker. | Notiser är Could. |
| Kan ärenden flyttas? | Ja, teamledaren kan flytta ett ärende till en annan handläggare. | Could för teamledaren. |
| Sök och filter? | Sök på chassinummer, filtrera på status, typ, verkstad och datum. | Sök och filter är Could. |
| Förtydligande: vem ser beslutstid per handläggare? | Bara teamledaren. Handläggare ser inte varandras siffror, och verkstäder ser ingen statistik alls. | Står i behörighetsmatrisen i den tekniska planen: bara teamledaren ser statistik och beslutstid per handläggare. |
