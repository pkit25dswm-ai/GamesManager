# Games Library Management System (C# / .NET 10)

A modular, object-oriented **Games Library Management System** built in C# using Visual Studio 2026, demonstrating OOP principles, design patterns (Repository, Factory, Strategy), manual searching/sorting algorithms, JSON persistence, TXT activity logging, CSV report export, and xUnit testing.

## Solution Structure

- `GamesLibrary/` — Main console application
  - `Models/` — Domain entities and enums (Day 2)
  - `Interfaces/` — Core contracts and abstractions (Day 1)
  - `Services/` — Repository, Factory, and business services (Day 3)
  - `UI/` — Console banner, input validation, and interactive menu (Days 1 & 4)
  - `Algorithms/` — Searching and manual sorting strategies (Day 5)
  - `Persistence/` — JSON storage, TXT activity logger, and CSV exporter (Day 6)
- `GamesLibrary.Tests/` — xUnit unit test project

## Build & Run

```powershell
dotnet build GamesLibrary.sln
dotnet test GamesLibrary.sln
dotnet run --project GamesLibrary/GamesLibrary.csproj
```
