# Design

## Skisser

Skisser på papper av alla sju vyer, ritade 7 december efter kundens svar.

![Skisser på papper](skisser.jpg)

## Wireframes

Wireframes i Figma, gjorda utifrån skisserna. Alla namn, ärenden och siffror är påhittade.

Efter lärarens feedback 9 december lades vy 8 (Ärende – teamledare), fältet registreringsår i vy 3 och riktlinjen för goodwill i vy 6 till.

Vyn "Ärende" i user stories har två varianter: verkstadens vy (4) och handläggarens vy med beslut (6).

### 1. Logga in (alla roller)

![Logga in](01-logga-in.png)

Inloggning med e-post och lösenord. I prototypen finns tre knappar under "Testa som" för att testa varje roll. (US-4.1)

### 2. Verkstadens ärenden (verkstadsrådgivare)

![Verkstadens ärenden](02-verkstadens-arenden.png)

Verkstaden ser bara sina egna ärenden och status för varje ärende. (US-1.2)

### 3. Nytt ärende (verkstadsrådgivare)

![Nytt ärende](03-nytt-arende.png)

Formulär med chassinummer, bilmodell, registreringsår, mätarställning, feltyp, kostnad, föreslagen typ och felbeskrivning. Registreringsår är valfritt men behövs för riktlinjen för goodwill. Ärendet kan sparas som utkast eller skickas in. (US-1.1, US-1.3, US-2.7)

### 4. Ärende – verkstadens vy (verkstadsrådgivare)

![Ärende – verkstadens vy](04-arende-verkstad.png)

Beslut med motivering, kommentarer och historik. Interna anteckningar visas aldrig för verkstaden. (US-1.2, US-2.5)

### 5. Kö (handläggare)

![Kö](05-ko.png)

Inskickade ärenden från alla verkstäder. Bilar som står kvar på verkstaden visas först, sedan äldst först. (US-2.1)

### 6. Ärende – beslut (handläggare)

![Ärende – beslut](06-arende-beslut.png)

Handläggaren väljer typ, beslut och belopp och skriver en motivering. Tidigare beslut för samma bilmodell och feltyp visas som stöd. Handläggaren kan också begära mer information och skriva en intern anteckning. Rutan "Riktlinje för goodwill" visar om bilen är yngre än 5 år och har gått under 100 000 km. Belopp över 20 000 kr går till teamledaren. (US-2.2, US-2.3, US-2.4, US-2.5, US-2.7)

### 7. Översikt (teamledare)

![Översikt](07-oversikt.png)

Beslutstid, andel beslut inom två arbetsdagar, lika beslut och vanliga fel. Delen "Väntar på ditt godkännande" är vyn Väntar på teamledare, där teamledaren godkänner eller skickar tillbaka beslut över 20 000 kr. Bara teamledaren ser beslutstid per handläggare. (US-3.1, US-3.2, US-3.3)

### 8. Ärende – teamledare (teamledare)

![Ärende – teamledare](08-arende-teamledare.png)

Teamledaren ser ärendet, handläggarens beslut, belopp och motivering. Teamledaren kan godkänna beslutet eller skicka tillbaka det till handläggaren med en kommentar, men inte ändra motiveringen. (UC-6, US-3.2)

## Klickbar prototyp

Länk: [Figma](https://www.figma.com/proto/lMBeRqGJikR1y7m3jrJvBj/Polestar-%C3%A4renden-%E2%80%93-prototyp?node-id=2-2&starting-point-node-id=2%3A2&scaling=min-zoom)

Starta på Logga in och välj en roll under "Testa som".

Huvudflöde per roll:

- **Verkstadsrådgivare:** Logga in → Verkstadens ärenden → Nytt ärende → Skicka in → Verkstadens ärenden → ärende 1002 → Ärende (verkstadens vy)
- **Handläggare:** Logga in → Kö → ärende 1001 → Ärende – beslut → Spara beslut → Kö
- **Teamledare:** Logga in → Översikt → ärende 0998 → Ärende – teamledare → Godkänn → Översikt
- På alla skärmar går **Logga ut** tillbaka till Logga in.
