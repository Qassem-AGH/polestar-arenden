# Reflektion

## Det som fungerade bra

- Planeringen i Del A. User stories och boarden gjorde Del B lättare. Jag byggde Must-storyna först och sedan några av Should-storyna.
- Driftsättningen. Webbappen ligger ute, och vem som helst kan prova den med testkontona.

## Det som var svårast

- Behörighet och roller: att hålla isär 401, 403 och 404, och att en verkstad bara ska se sina egna ärenden. Jag gjorde fel i några av mina egna tester först och lärde mig av det.
- Driftsättningen. Azure for Students kunde inte bekräfta mitt student-id, så jag bytte till MonsterASP.NET. Sedan behövde jag lösa hemligheterna i produktionen och HTTPS.

## Det här skulle jag göra annorlunda

- Planera driftsättningen tidigare. Nu kom problemen med Azure och HTTPS den sista veckan.
- Börja med webbappen tidigare, i stället för att bygga hela API:t först.

## Det här lärde jag mig

- EF Core-migreringar: att läsa en migrering innan den körs, och att den körs i produktionen när API:t startar.
- Integrationstester med WebApplicationFactory: att testa hela API:t med inloggning och roller, inte bara en metod.

## AI

AI gjorde arbetet snabbare, men det tog mig också bort från att skriva själv. Texterna blev klara fortare, men de är mindre mina egna ord. Vad jag använde AI till står i [AI-loggen](ai-logg.md).

## Det som inte blev byggt

Alla Must-stories är byggda. De här Should- och Could-storyna blev inte byggda: US-2.4, US-2.5, US-2.6, US-2.7, US-3.3 och MB-5. Jag byggde US-1.3, US-1.4 och US-2.3 först, eftersom de gör flödet mellan verkstaden och handläggaren komplett.
