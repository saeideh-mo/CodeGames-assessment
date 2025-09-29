# MiniSimulator

## Description

A small football simulator built with **.NET 8** and **Entity Framework Core**.  
The simulator creates fixtures, simulates matches based on team strengths, and calculates group standings with tie-break rules.

## Features
- Define teams with different strengths.
- Generate a round-robin group stage (4 teams → 6 matches).
- Simulate matches with randomized score generation based on team strength.
- Track results and update team standings.
- Apply tie-breaker rules (points, goal difference, goals for, head-to-head).

## Project Structure
```
MiniSimulator.sln
├── MiniSimulator.Domain/          # Core business logic (pure C#)
│     ├── Entities/
│     ├── LogicService/
│     └── LogicServiceContract/
│
├── MiniSimulator.Application/     # Application services (use cases)
│     ├── Dtos/
|     ├── QueryContracts/
|     ├── ServiceContracts/
│     └── Services/
│
├── MiniSimulator.Infrastructure/  # Data, persistence, EF Core
│     ├── Migrations/
│     ├── Queries/
│     ├── Adapter/
│     └── Configuration/
│
├── MiniSimulator.WebApi/          # Entry point (API)
│     ├── Controllers/
│     ├── appsettings.json/
│     └── Program.cs/
│
└── Tests/                         # Unit Tests

```

## Technologies Used

- **Backend**: .NET 8, Entity Framework Core 8 with Migrations
- **Database**: SQL Server 2022

## How to Run
1. Clone the repository and open `MiniSimulator.sln` in Visual Studio.
2. Ensure you have **.NET 8 SDK** installed.
3. Default connection string is configured for SQL Server LocalDB (you can change it in appsettings.json).
   Update the connection string as needed for your environment.
   Apply migrations to create the database schema:
   ```bash
   dotnet ef database update
   ```
   To add a new migration:
 - open a terminal in the project directory and run:
   ```bash
   dotnet ef migrations add Initial -p MiniSimulator.Infrastructure -s MiniSimulator.WebApi
   dotnet ef database update -p MiniSimulator.Infrastructure -s MiniSimulator.WebApi
   ``` 
   This will create tables for:
   - Teams with seeding data
   - Matches
   - MatchResults
   - TeamStatuses

4. Restore dependencies and Run application:
   ```bash
   dotnet restore
   dotnet build
   dotnet run --project MiniSimulator.WebApi
   ```
## API Execution Order
The order of executing the endpoints is important to generate valid results.
- Schedule Matches
- `GET /api/matchScheduler/schedule`: Schedules 6 matches in 3 rounds based on Teams (you don't need Create teams).
- Simulate Matches
- `GET /api/matchSimulator/simulate`: Simulates 2 matches per round. Run this endpoint 3 times (for 3 rounds) to generate all results.
- View Team Standings
- `GET /api/teamPositions/positions`: Returns the calculated team standings after all rounds are simulated.


## Contact
For any questions or issues, please contact moshtagh.saeideh@gmail.com.