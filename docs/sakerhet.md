# Säkerhet

## Hemligheter

- JWT-nyckeln och connection string för produktionen ligger i `appsettings.Production.json`. Filen finns bara på min dator och på servern. `.gitignore` håller den utanför Git.
- Publiceringsprofilen innehåller ett lösenord och finns inte heller i Git.
- Nyckeln i `appsettings.Development.json` används bara lokalt. En token som skapas med den fungerar inte i produktionen.
- Testkontonas lösenord står i README med flit. Kontona är påhittade.

## Lösenord

Lösenord sparas aldrig som text, bara som hash. `PasswordHasher` i ASP.NET Core använder PBKDF2 med ett slumpat salt för varje lösenord.

## Token

- En JWT gäller i 60 minuter. Den är signerad, så den kan läsas men inte ändras.
- Webbappen sparar token i `sessionStorage`, så den försvinner när fliken stängs. Om någon kan köra eget JavaScript på sidan (XSS) kan token läsas. React visar text som text, och projektet använder inte `dangerouslySetInnerHTML`.

## Behörighet

- `[Authorize(Roles = ...)]` på varje endpoint: utan token blir det 401 och med fel roll 403.
- Verkstaden tas från token, inte från anropet. En annan verkstads ärende ger 404, så att man inte ens får veta att det finns.

## Gräns för inloggning

- 5 försök per minut och IP-adress. Det sjätte ger 429.
- Den skyddar inte mot försök från många IP-adresser. Användare bakom samma IP-adress delar på gränsen.

## Validering och fel

- API:t kontrollerar all data. Kontrollen i webbappen är bara till för användaren, eftersom man kan anropa API:t direkt.
- Vid ett oväntat fel (500) står det bara "Något gick fel". Detaljerna loggas på servern men skickas aldrig till webbläsaren.
- EF Core skickar värden som parametrar. Det skyddar mot SQL injection.

## HTTPS

I produktion används HSTS och omdirigering till HTTPS. På MonsterASP:s gratisplan är det supporten som aktiverar certifikatet. Det är beställt men inte aktiverat än, så den publicerade webbappen körs på http så länge. Utan HTTPS skickas lösenord och token okrypterade, men kontona och datan är påhittade.

## Data

All data är påhittad: namnen, e-postadresserna på `.test` och chassinumren som börjar på `FAKE`. Inloggningssidan och README säger att webbappen inte har någon koppling till Polestar.

## Det här skulle jag lägga till i ett riktigt projekt

- Refresh token och en kortare token, eller token i en httpOnly-cookie som JavaScript inte kan läsa.
- Hemligheterna i en tjänst för hemligheter, till exempel Azure Key Vault.
- En logg över misslyckade inloggningar och spärr per konto, inte bara per IP-adress.
- Interna anteckningar (MB-5) är inte byggda. När de byggs måste de testas noga, så att verkstaden aldrig kan se dem.
