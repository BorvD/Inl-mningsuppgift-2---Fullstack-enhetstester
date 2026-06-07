En vidarebyggning av fightingsystem jag tänkte flytta över till Bork_dungeon_crawler. Fast med monster kommer vapen ha olika stats
och monster man möter kommer ha olika former av resistans mot skade typer.

MonsterBattleGame är ett fullstack-baserat spel byggt med ASP.NET core web API och Blazor server.
Projektet simulerar turbaserat strider mellan  monster som User använder ocoh en motståndare med sitt eget monster väljs av slumpen.
Där resultatet sparas och kan följas i historik.

Systemet är uppdelat i en tydlig baxkend/frontend arkitektur, där APIet hanterrar all logik och databaskommunikation.
Medan Blazor ansvarar för användargränssnittet.

Arkitektur:
Projektet är uppyggt enligt Clean Architecture och separation of concernas.

Lagerstruktur:
Domain
  - Kärnmodeller
    - User
    - Battle
    - Monster
  - Spel logik
Application
  - Services
    - UserService
    - BAttleservice
  - DTOs för dataöverföring mellan lager
Infrastructure
  - Entity Framework core
  - Repository pattern
  - SQL Server datalagring
API Presentation layer
  - Rest Controllers
  - Endpoints för User och Battle
  - Swagger dokumentation
Blazor Frontend
  - UI för användare och battle system
  - HttpClient kommunikation med API


Spelmekanik:
Spelet bygger på en enkel men utbyggbar fight system i text.
Flöde:
1. Användaren skapas via API/Ui
2. 2. Användare väljs i Blazor UI
3. Spelaren väljer monster
  - Fire
  - Water
  - Grass
4. BAttle startas via API anrop
5. Resultatet beräknas i backend
6. Resultatet sparas i databasen
7. Historik visas per user

Logik:
Battle systemet använder en enkel model där varje monster har något de är svagt/starkt mot
  - Fire > Grass
  - Grass > Warer
  - Water > Fire
Resuktatet avgörs server side för att säkerställa korrekt logik och undvika manipulation från frontend.

Testning:
- xUnit används som testframework
- Nsubstitute används för mocking
- UserService och BattleService är testade
- Fokus på logik och inte UI

Databas:
- Entity Framework core används som ORM
- SQL server som databas
- Relation mellan User och battles hanteras via Foreign Keys
  - Exempel:
    -En user kan ha många battles
    - En Battle tillhör alltid en User


  Teknologier
    - Asp.NET core Web API
    - Blazor server
    - Entity Framework Core
    - SQL Server
    - Swagger /OpenAPI
    - xUnit + NSubstitute

Starta Projektet
- Starta Backend (API)
  - Kör Monster_Battle_Game_API)
  - Kontrollera connection tring mot SQL Server
  - Öppna Swagger
    - https://localhost:7044/swagger
- Starta frontend (Blazor)
  - Öppna https://localhost:xxxx


API Endpoints:
- User:
  - GET /api/User
  - POST /api/User
  - PUT /api/User
- Battle:
  - POST 7api/Battle/start
  - Get /api/Battle/history


Designval:
Separation of Concerns:
  Frontend, API och datalager är separerade för testbarhet och underhåll.
RepositoryPattern:
  Används för att isolera databaslogik från affärslogik
DTO struktur:
  DTOs används för att undvika att exponera interna domänmodeller direkt via API
Server side validation
  Battle logik sker i backend för att säkerställa konsekvens och säkerhet.


Begränsningar:
  Väldigt simpel battle system utan avancerade val
  Ingen autentisering (Login saknas)
  Väldigt simpel UI
  User selection kan göras bättre (Just nu kan man bara skapa User och inte tex Delete eller Uppdate User.
  
