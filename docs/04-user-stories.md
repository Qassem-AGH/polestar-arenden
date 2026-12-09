# User stories

Prioritet enligt MoSCoW: Must, Should, Could och Won't. Must-stories löser kundens huvudproblem: skapa ärende, besluta med motivering och se beslutstiden (kundens svar 7 december). US-3.2 är också Must, eftersom ärenden över 20 000 kr annars fastnar i status "Väntar på teamledare".

## Epic 1: Skapa och följa ärenden

### US-1.1: Skapa och skicka in ärende

Som verkstadsrådgivare vill jag skapa ett ärende och skicka in det till Polestar så att jag snabbt får ett beslut om garanti eller goodwill.

**Prioritet:** Must · **Use case:** UC-1 · **Vy:** Nytt ärende · **Issue:** [#12](https://github.com/Qassem-AGH/polestar-arenden/issues/12)

**Acceptanskriterier:**

- Givet att jag är inloggad som verkstadsrådgivare, när jag fyller i alla obligatoriska fält och klickar på "Skicka in", så sparas ärendet med status "Inskickat" och jag ser ärendenumret.
- Givet att ett obligatoriskt fält saknas, när jag klickar på "Skicka in", så sparas ingenting och jag ser vilket fält som saknas.
- Givet att jag är inloggad som handläggare, när jag försöker skapa ett ärende, så nekas jag med 403.

### US-1.2: Se verkstadens ärenden

Som verkstadsrådgivare vill jag se alla ärenden från min verkstad med status, beslut och motivering så att jag vet hur långt varje ärende har kommit och kan svara kunden.

**Prioritet:** Must · **Use case:** UC-2 · **Vy:** Verkstadens ärenden, Ärende · **Issue:** [#13](https://github.com/Qassem-AGH/polestar-arenden/issues/13)

**Acceptanskriterier:**

- Givet att jag är inloggad som verkstadsrådgivare, när jag öppnar "Verkstadens ärenden", så ser jag alla ärenden från min verkstad och status för varje ärende.
- Givet att ett ärende har fått beslut, när jag öppnar det, så ser jag beslutet, beloppet och motiveringen.
- Givet att ett ärende tillhör en annan verkstad, när jag försöker öppna det, så får jag 404 och ser ingen data.

### US-1.3: Spara utkast

Som verkstadsrådgivare vill jag spara ett ärende som utkast så att jag kan samla information under dagen och skicka in det senare.

**Prioritet:** Should · **Use case:** UC-1 · **Vy:** Nytt ärende · **Issue:** [#14](https://github.com/Qassem-AGH/polestar-arenden/issues/14)

**Acceptanskriterier:**

- Givet att jag fyller i formuläret, när jag klickar på "Spara utkast", så sparas ärendet med status "Utkast" även om alla fält inte är ifyllda.
- Givet ett utkast, när jag fyller i det som saknas och klickar på "Skicka in", så får ärendet status "Inskickat".
- Givet ett utkast, när en handläggare öppnar kön, så syns utkastet inte där.

### US-1.4: Komplettera ärende

Som verkstadsrådgivare vill jag komplettera ett ärende när handläggaren ber om mer information så att ärendet kan beslutas.

**Prioritet:** Should · **Use case:** UC-2 · **Vy:** Ärende · **Issue:** [#15](https://github.com/Qassem-AGH/polestar-arenden/issues/15)

**Acceptanskriterier:**

- Givet ett ärende med status "Behöver mer information", när jag öppnar det, så ser jag vad handläggaren saknar.
- Givet ett ärende med status "Behöver mer information", när jag ändrar det och klickar på "Skicka in", så får det status "Inskickat" igen.
- Givet ett ärende med status "Inskickat", när jag försöker ändra det, så nekas jag med 403.

## Epic 2: Beslut om ärenden

### US-2.1: Se kön

Som handläggare vill jag se alla inskickade ärenden i en gemensam kö så att jag vet vilket ärende jag ska ta härnäst.

**Prioritet:** Must · **Use case:** UC-3 · **Vy:** Kö · **Issue:** [#16](https://github.com/Qassem-AGH/polestar-arenden/issues/16)

**Acceptanskriterier:**

- Givet att jag är inloggad som handläggare, när jag öppnar kön, så ser jag alla ärenden med status "Inskickat" från alla verkstäder, äldst först.
- Givet att ett ärende är markerat med "Bilen står kvar", när jag öppnar kön, så visas det överst.
- Givet att jag är inloggad som verkstadsrådgivare, när jag försöker öppna kön, så nekas jag med 403.

### US-2.2: Fatta beslut med motivering

Som handläggare vill jag godkänna, delvis godkänna eller avslå ett ärende med en motivering så att verkstaden får ett tydligt svar.

**Prioritet:** Must · **Use case:** UC-3 · **Vy:** Ärende – beslut · **Issue:** [#17](https://github.com/Qassem-AGH/polestar-arenden/issues/17)

**Acceptanskriterier:**

- Givet ett inskickat ärende, när jag väljer ett beslut, skriver en motivering och klickar på "Spara beslut", så får ärendet status "Beslutat" och historiken visar vem som beslutade och när.
- Givet att motiveringen är tom, när jag klickar på "Spara beslut", så sparas inget beslut och jag ser ett felmeddelande.
- Givet att jag väljer "Delvis godkänt", när beloppet saknas eller är större än den uppskattade kostnaden, så sparas inget beslut.
- Givet att Polestar betalar mer än 20 000 kr, när jag klickar på "Spara beslut", så får ärendet status "Väntar på teamledare" i stället för "Beslutat" (se US-3.2).

### US-2.3: Begära mer information

Som handläggare vill jag begära mer information från verkstaden så att jag kan fatta ett rättvist beslut.

**Prioritet:** Should · **Use case:** UC-3 · **Vy:** Ärende · **Issue:** [#18](https://github.com/Qassem-AGH/polestar-arenden/issues/18)

**Acceptanskriterier:**

- Givet ett inskickat ärende, när jag klickar på "Begär mer information" och skriver vad som saknas, så får ärendet status "Behöver mer information".
- Givet att ärendet ligger hos verkstaden, när beslutstiden räknas, så räknas den tiden inte med.

### US-2.4: Se tidigare beslut för samma bilmodell

Som handläggare vill jag se tidigare beslut för samma bilmodell så att liknande ärenden får liknande beslut.

**Prioritet:** Should · **Use case:** UC-3 · **Vy:** Ärende · **Issue:** [#19](https://github.com/Qassem-AGH/polestar-arenden/issues/19)

**Acceptanskriterier:**

- Givet ett ärende för en Polestar 2, när jag öppnar det, så ser jag de senaste besluten för Polestar 2 med beslut och motivering.
- Givet att det inte finns tidigare beslut för modellen, när jag öppnar ärendet, så ser jag texten "Inga tidigare beslut".

### US-2.5: Kommentarer och interna anteckningar

Som handläggare vill jag skriva kommentarer till verkstaden och interna anteckningar så att vi slipper mejl och telefon.

**Prioritet:** Should · **Use case:** UC-5 · **Vy:** Ärende · **Issue:** [#20](https://github.com/Qassem-AGH/polestar-arenden/issues/20)

**Acceptanskriterier:**

- Givet ett ärende, när jag skriver en kommentar och klickar på "Skicka", så ser både verkstaden och Polestar kommentaren med namn och tid.
- Givet att jag markerar kommentaren som "Intern anteckning", när verkstaden öppnar ärendet, så syns anteckningen inte.
- Givet en tom kommentar, när jag klickar på "Skicka", så sparas ingenting.

### US-2.6: Öppna ett beslutat ärende igen

Som handläggare vill jag öppna ett beslutat ärende igen när ny information kommer så att beslutet kan ändras på ett spårbart sätt.

**Prioritet:** Could · **Use case:** UC-3 · **Vy:** Ärende · **Issue:** [#21](https://github.com/Qassem-AGH/polestar-arenden/issues/21)

**Acceptanskriterier:**

- Givet ett beslutat ärende, när jag klickar på "Öppna igen", så får det status "Inskickat" och historiken visar vem som öppnade det och när.
- Givet att ärendet öppnas igen, när jag tittar i historiken, så finns det gamla beslutet kvar.

### US-2.7: Se riktlinjen för goodwill

Som handläggare vill jag se Polestars riktlinje för goodwill när jag beslutar så att jag bedömer goodwill på samma sätt varje gång.

**Prioritet:** Should · **Use case:** UC-1, UC-3 · **Vy:** Nytt ärende, Ärende – beslut · **Issue:** [#38](https://github.com/Qassem-AGH/polestar-arenden/issues/38)

**Acceptanskriterier:**

- Givet att verkstaden skapar ett ärende, när den fyller i formuläret, så kan den ange bilens registreringsår.
- Givet ett ärende, när jag öppnar det för beslut, så ser jag riktlinjen: bilen ska vara yngre än 5 år och ha gått under 100 000 km.
- Givet att bilen är 5 år eller äldre eller har gått 100 000 km eller mer, när jag öppnar ärendet, så ser jag att bilen inte uppfyller riktlinjen.
- Givet att registreringsår saknas, när jag öppnar ärendet, så ser jag att åldern inte kan kontrolleras.
- Givet att bilen inte uppfyller riktlinjen, när jag väljer goodwill, så kan jag ändå spara beslutet, eftersom riktlinjen är ett stöd.

## Epic 3: Översikt och godkännande

### US-3.1: Se beslutstider

Som teamledare vill jag se hur lång tid besluten tar så att jag kan följa om vi når målet på två arbetsdagar.

**Prioritet:** Must · **Use case:** UC-4 · **Vy:** Översikt · **Issue:** [#22](https://github.com/Qassem-AGH/polestar-arenden/issues/22)

**Acceptanskriterier:**

- Givet att det finns beslutade ärenden, när jag öppnar "Översikt", så ser jag den genomsnittliga beslutstiden och andelen beslut inom två arbetsdagar.
- Givet att inga ärenden har beslutats, när jag öppnar "Översikt", så ser jag texten "Inga beslut ännu".
- Givet att jag är inloggad som verkstadsrådgivare eller handläggare, när jag försöker öppna översikten, så nekas jag med 403.

### US-3.2: Godkänna beslut över 20 000 kr

Som teamledare vill jag godkänna beslut över 20 000 kr eller skicka tillbaka dem till handläggaren så att stora belopp alltid granskas av två personer.

**Prioritet:** Must · **Use case:** UC-6 · **Vy:** Översikt, Ärende – teamledare · **Issue:** [#23](https://github.com/Qassem-AGH/polestar-arenden/issues/23)

**Acceptanskriterier:**

- Givet att en handläggare godkänner mer än 20 000 kr, när beslutet sparas, så får ärendet status "Väntar på teamledare".
- Givet ett ärende som väntar på mig, när jag klickar på "Godkänn", så får det status "Beslutat" och historiken visar mitt namn och tiden.
- Givet ett ärende som väntar på mig, när jag klickar på "Skicka tillbaka" och skriver en kommentar, så går ärendet tillbaka till status "Inskickat" och det gamla beslutet finns kvar i historiken.

### US-3.3: Se mönster

Som teamledare vill jag se de vanligaste felen per bilmodell och antal ärenden per verkstad så att vi kan upptäcka mönster.

**Prioritet:** Should · **Use case:** UC-4 · **Vy:** Översikt · **Issue:** [#24](https://github.com/Qassem-AGH/polestar-arenden/issues/24)

**Acceptanskriterier:**

- Givet beslutade ärenden, när jag öppnar översikten, så ser jag de vanligaste feltyperna per bilmodell.
- Givet ärenden från flera verkstäder, när jag öppnar översikten, så ser jag antal ärenden per verkstad.
- Givet att jag väljer en period, när översikten laddas om, så räknas bara ärenden från den perioden.

## Epic 4: Inloggning och behörighet

### US-4.1: Logga in med roll

Som användare vill jag logga in med e-post och lösenord så att jag bara ser det som min roll får se.

**Prioritet:** Must · **Use case:** förvillkor i UC-1 till UC-6 · **Vy:** Logga in · **Issue:** [#25](https://github.com/Qassem-AGH/polestar-arenden/issues/25)

**Acceptanskriterier:**

- Givet ett seedat konto, när jag loggar in med rätt e-post och lösenord, så kommer jag till startsidan för min roll.
- Givet fel lösenord, när jag försöker logga in, så nekas jag och ser ett felmeddelande.
- Givet att jag inte är inloggad, när jag anropar API:t, så får jag 401.

## Missbruksberättelser

### MB-1: Se en annan verkstads ärenden

Som inloggad verkstadsrådgivare på verkstad A försöker jag öppna ett ärende från verkstad B genom att ändra id:t i adressen.

**Use case:** UC-2 · **Issue:** [#26](https://github.com/Qassem-AGH/polestar-arenden/issues/26)

**Det här ska nekas:**

- Givet att jag är inloggad som verkstadsrådgivare på verkstad A, när jag anropar GET /api/cases/{id} för ett ärende från verkstad B, så får jag 404 och ingen data.
- Givet att jag är inloggad på verkstad A, när jag hämtar listan med GET /api/cases, så innehåller den bara ärenden från verkstad A.

### MB-2: Verkstaden beslutar själv

Som verkstadsrådgivare försöker jag godkänna mitt eget ärende genom att anropa API:t direkt.

**Use case:** UC-3 · **Issue:** [#27](https://github.com/Qassem-AGH/polestar-arenden/issues/27)

**Det här ska nekas:**

- Givet att jag är inloggad som verkstadsrådgivare, när jag anropar POST /api/cases/{id}/decision, så får jag 403 och ärendet ändras inte.

### MB-3: Ta bort eller ändra ett inskickat ärende

Som verkstadsrådgivare försöker jag ta bort eller ändra ett ärende efter att det har skickats in.

**Use case:** UC-2 · **Issue:** [#28](https://github.com/Qassem-AGH/polestar-arenden/issues/28)

**Det här ska nekas:**

- Givet ett ärende med status "Inskickat", när jag anropar DELETE /api/cases/{id}, så får jag 403 och ärendet finns kvar.
- Givet ett ärende med status "Inskickat", när jag anropar PUT /api/cases/{id}, så får jag 403 och ingenting ändras.

### MB-4: Ändra ett beslut utan att det syns

Som handläggare försöker jag ändra ett beslut i efterhand utan att det syns i historiken.

**Use case:** UC-3 · **Issue:** [#29](https://github.com/Qassem-AGH/polestar-arenden/issues/29)

**Det här ska nekas:**

- Givet ett ärende med status "Beslutat", när jag anropar POST /api/cases/{id}/decision igen, så får jag 409 och beslutet ändras inte.
- Givet att ett ärende har öppnats igen, när jag tittar i historiken, så syns det gamla beslutet, vem som öppnade ärendet och när.

### MB-5: Läsa interna anteckningar

Som verkstadsrådgivare försöker jag läsa handläggarnas interna anteckningar genom att anropa API:t direkt.

**Use case:** UC-5 · **Issue:** [#37](https://github.com/Qassem-AGH/polestar-arenden/issues/37)

**Det här ska nekas:**

- Givet ett ärende med interna anteckningar, när jag som verkstadsrådgivare anropar GET /api/cases/{id}, så finns inga interna anteckningar i svaret.
- Givet att jag är verkstadsrådgivare, när jag försöker spara en intern anteckning med POST /api/cases/{id}/comments, så får jag 403.

## Övriga önskemål från kunden

Dessa är inte user stories i första versionen, men de är prioriterade:

| Önskemål | Prioritet | Varför |
|---|---|---|
| Bifoga bilder | Could | Kunden: "bra att ha" |
| Varning vid öppet ärende på samma chassinummer | Could | Hjälper, men stoppar inget |
| Sök på chassinummer och filter | Could | Behövs först när det finns många ärenden |
| Notiser i appen | Could | Kunden: en notislista räcker |
| Flytta ärende till annan handläggare | Could | Teamledaren gör det sällan |
| Admingränssnitt för konton | Won't | Kunden: seedade konton räcker |
| E-post och chatt i realtid | Won't | Kunden behöver det inte |
