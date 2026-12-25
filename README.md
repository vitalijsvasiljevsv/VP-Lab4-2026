# Lab4 — SOLID, repozitorijs un MVVM

Projektu var palaist Windows vidē ar .NET 10 SDK un SQL Server Express LocalDB.

```powershell
dotnet run --project Lab3.WebAPI --launch-profile http
```

API pārbaudes saskarnes. [Swagger UI](http://localhost:5205/swagger), [ReDoc](http://localhost:5205/api-docs), [Scalar](http://localhost:5205/scalar/).

Iesniegumā iekļauts pilns darba datubāzes momentuzņēmums failā Lab2.DataAccess/SampleData/CarDb.mdf. Ja darba fails Lab2.DataAccess/CarDb.mdf vēl nav izveidots, lietotne pirmajā piekļuves reizē izveido darba kopiju no iekļautā MDF.

## Lab4 palaišana

Atveriet risinājumu Lab2.DataAccess.slnx. Iestatiet Lab4.WpfOwners kā startējamo projektu, lai skatītu īpašniekus un izvēlētā īpašnieka automašīnas. Projektā Lab4.WebAPI maršruti GET /api/Owner un GET /api/Owner/{id}/cars izmanto to pašu repozitoriju.

## Lab3 API pārbaude

- `GET /api/Owner` atgriež īpašniekus. `GET /api/Owner/1/cars` atgriež pirmā īpašnieka automašīnas.
- Ar `POST /api/Owner`, `PUT /api/Owner/{id}` un `DELETE /api/Owner/{id}` var pievienot, labot un dzēst īpašniekus. Dzēšana atgriež `409`, kamēr īpašniekam ir piesaistītas automašīnas.
- `POST /api/Car` un `PUT /api/Car/{id}` pieņem `brand`, `model`, `year` un esoša īpašnieka `ownerId`. `GET /api/Car/{id}` atbildi var izmantot kā PUT pieprasījuma ķermeni.

## Vecāka LocalDB versija

MDF fails izveidots ar SQL Server 2025 LocalDB. Vecākā LocalDB versijā var izveidot tukšu demonstrācijas datubāzi un ielādēt tos pašus testa datus ar SQL skriptu.

```powershell
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -Q "CREATE DATABASE Lab3Demo"
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -d Lab3Demo -f 65001 -i Lab2.DataAccess/SampleData/CarDb.sql
$env:ConnectionStrings__CarDb = 'Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Lab3Demo;Integrated Security=True'
dotnet run --project Lab3.WebAPI --launch-profile http
```
