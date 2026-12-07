# Företaget: Polestar

## Om företaget

Polestar är ett svenskt företag som designar och tillverkar elbilar. Företaget fokuserar på modern teknik, prestanda och hållbarhet. Huvudkontoret ligger i Göteborg. Bilarna säljs till stor del digitalt, via Polestars webbplats.

Polestar har inga egna verkstäder. Service och reparationer görs i stället på auktoriserade serviceställen i samarbete med Volvo Cars.

Samarbetet gör att Polestar kan använda ett stort servicenätverk som redan finns, i stället för att bygga ett eget. Det sänker kostnaderna, gör det lättare att växa och ger kunderna pålitlig service. På så sätt kan Polestar fokusera på att utveckla bilar, teknik och marknadsföring.

Eftersom verkstäderna tillhör andra företag kan vårt system inte bara vara för Polestar. Det måste också omfatta de auktoriserade verkstäderna, eftersom de är en viktig del av service och reparationer för kunderna. Verkstäderna behöver kommunicera med Polestar för att få beslut om garanti och goodwill.

Källor:

- [Polestar invigde huvudkontoret i Göteborg](https://www.media.volvocars.com/uk/en-gb/media/pressreleases/239741/polestar-inaugurates-new-headquarters-in-sweden)
- [Polestar: serviceställen](https://www.polestar.com/se/owning-a-polestar/service-points/)
- [Polestar: hållbarhetsrapport 2025](https://www.polestar.com/global/news/no-headlines-sustainability-report-2025/)

## Intressenter

Intressenter är alla personer och organisationer som påverkas av systemet eller dess beslut, oavsett om de använder det direkt eller inte.

- **Verkstadsrådgivare** (servicerådgivare eller servicetekniker, använder systemet): vill enkelt skicka ärenden om garanti eller goodwill till Polestar, med den information som behövs för beslutet.
- **Handläggare på Polestar** (använder systemet): vill få tydlig och komplett information om ärendena för att kunna fatta snabba och rättvisa beslut om att godkänna eller avslå.
- **Teamledare på Polestar** (använder systemet): vill följa handläggarnas beslut och se hur lång tid varje beslut tar, så att arbetet blir effektivt.
- **Kunden, bilägaren** (använder inte systemet): vill veta om reparationen täcks av garanti eller goodwill och slippa vänta länge på beslutet.
- **Polestar som företag** (använder inte systemet direkt): vill att besluten om garanti och goodwill blir mer lika, och vill se mönster för att förstå orsakerna till återkommande ärenden och kostnader.
- **Verkstadsföretaget** (använder systemet genom sina anställda): vill få tydliga och snabba beslut från Polestar, så att de kan informera kunden och fortsätta med reparationen.

## Personas

### Erik Andersson, 38, verkstadsrådgivare

Erik har jobbat på en auktoriserad verkstad i Göteborg i 10 år och är van vid datorer. Han vill kunna skicka ärenden om garanti och goodwill till Polestar snabbt. I dag stör han sig på att svaren via mejl blir olika och att han inte vet hur långt ärendet har kommit. Han behöver ett system där det är lätt att skicka ärenden och följa dem.

### Sara Lindberg, 34, handläggare på Polestar

Sara har jobbat på Polestar i 6 år och är van vid datorer. Hon vill granska ärenden om garanti och goodwill och fatta snabba och rättvisa beslut. I dag stör hon sig på att information saknas och att ärendena är utspridda i olika mejl. Hon behöver ett system som samlar alla ärenden och all information på ett ställe.

### Johan Karlsson, 45, teamledare på Polestar

Johan har varit teamledare för kundärenden på Polestar i 8 år. Han vill följa sitt teams arbete och se hur lång tid det tar att hantera ärendena. I dag är det svårt för honom att följa besluten och förstå varför vissa ärenden tar lång tid. Han behöver ett system som tydligt visar ärendenas status och hur lång tid besluten tar.

## Problemet i en mening

I dag hanteras ärenden om garanti och goodwill via mejl och telefon mellan verkstäderna och Polestar, vilket gör att besluten blir olika, att det är svårt att följa ärendena och att Polestar inte kan se mönster.

## Scope

Projektet handlar om ärenden om garanti och goodwill, om beslut och om uppföljning. Det handlar inte om att driva verkstäder eller utföra service.

**Med:**

- Verkstaden skapar ärenden om garanti och goodwill, kan spara dem som utkast och skickar dem till Polestar.
- Handläggaren tar ärenden från en gemensam kö och beslutar att godkänna, delvis godkänna eller avslå, alltid med en motivering.
- Handläggaren kan begära mer information från verkstaden och öppna ett beslutat ärende igen.
- Beslut över 20 000 kr måste godkännas av teamledaren.
- En kommentarstråd i varje ärende, och interna anteckningar som bara Polestar ser.
- Systemet sparar historiken: vem gjorde vad och när.
- Teamledaren ser beslutstider, antal ärenden per verkstad och de vanligaste felen per bilmodell.
- Inloggning med roller. Varje verkstad ser bara sina egna ärenden.

**Inte med:**

- Riktiga betalningar eller överföringar av pengar (belopp är bara siffror)
- Riktiga bilar, chassinummer eller kunder (allt är påhittat)
- Inloggning för bilägaren
- Admingränssnitt för konton (konton skapas som testdata i första versionen)
- E-post och chatt i realtid
- Bokning av servicetider eller fördelning av arbete till mekaniker på verkstaden
- Reparationer eller automatisk felsökning av bilar
