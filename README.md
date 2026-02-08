\# Telekocsi beadandó



ASP.NET Core MVC alapú telekocsi alkalmazás PostgreSQL adatbázissal.



\## Követelmények

\- .NET 8 SDK

\- Docker + Docker Compose



\## Indítás



Adatbázis indítása:

docker compose up -d



Migrációk futtatása:

dotnet ef database update



Alkalmazás indítása:

dotnet run

