# ServiceDesk | VB.NET Asset & Incident Management

An AI-assisted desktop portfolio project for tracking IT assets and support tickets. Built with VB.NET, Windows Forms, .NET 8 and SQLite through Microsoft.Data.Sqlite.

## Run on Windows
Install the .NET 8 SDK, then:
```sh
dotnet run --project src/ServiceDesk
dotnet test tests/ServiceDesk.Tests
```
The database is created under LocalApplicationData/ServiceDesk. The UI has separate asset and ticket tabs. Select an existing record to update or delete it; use Clear to enter a new record. Search filters the displayed rows; Export saves the current view to CSV.

## Design
The Windows Forms application calls a reusable VB.NET data-access library. Parameterized SQL prevents SQL injection through record fields. SQLite constraints enforce valid ticket status and required fields. Tests use temporary databases.

## Scope
Local single-user learning prototype; no authentication, network service, or production deployment. CSV export prefixes formula-like values to reduce spreadsheet formula injection risks. Windows GUI execution and CI results have not yet been verified. Personally run, test and modify the project before claiming VB.NET experience.
