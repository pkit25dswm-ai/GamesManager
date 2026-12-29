# Games Library Management System (C# / .NET 10)

A modular, object-oriented **Games Library Management System** built in C# (.NET 10 / Visual Studio 2026), demonstrating OOP principles, **3 core design patterns** (Repository, Factory, Strategy), manual searching/sorting algorithms, resilient JSON persistence, TXT activity logging, CSV report export, xUnit testing, and GitHub Actions CI/CD.

---

## 1. System Design & File Structure

```text
GamesLibrary.sln
├── .github/workflows/dotnet-ci.yml     # GitHub Actions CI/CD pipeline
├── GamesLibrary/                       # Main Console Application
│   ├── Interfaces/                     # Pure contracts (IGameEntity, IRepository, ISortStrategy, ISearchService, IPersistenceService, IActivityLogger)
│   ├── Models/                         # Domain entities (Game, DigitalGame, PhysicalGame, LibraryStatistics) & enums
│   ├── Services/                       # InMemoryGameRepository, GameFactory, IdGenerator, GameLibraryService
│   ├── Algorithms/                     # ManualMergeSortStrategy, BuiltInSortStrategy, GameSearchService (Linear & Binary Search)
│   ├── Persistence/                    # JsonGamePersistenceService, TxtActivityLogger, CsvReportExporter
│   ├── UI/                             # AppBanner, InputValidator, ConsoleMenu
│   └── Program.cs                      # Composition root (auto-load, dependency wiring, menu loop)
└── GamesLibrary.Tests/                 # 35 xUnit unit & integration tests (Day 1 – Day 7)
```

---

## 2. Design Patterns Used (3 Patterns) & Why

1. **Repository Pattern** (`IRepository<Game>` → `InMemoryGameRepository`)
   - **Why used:** Decouples business logic (`GameLibraryService`) from how games are stored in memory (`Dictionary<string, Game>` for $O(1)$ ID lookup + `List<Game>` for insertion order). Storage can be swapped to SQL/SQLite without modifying service or UI code.
2. **Factory Pattern** (`GameFactory` + `IdGenerator`)
   - **Why used:** Centralizes creation of `DigitalGame` and `PhysicalGame` instances and guarantees unique sequential IDs (`GM-001`, `GM-002`, ...) synchronized with persisted JSON data via `IdGenerator.SyncWithExisting`.
3. **Strategy Pattern** (`ISortStrategy<T>` → `ManualMergeSortStrategy<T>`, `BuiltInSortStrategy<T>`)
   - **Why used:** Encapsulates interchangeable sorting algorithms behind one contract so `ConsoleMenu` and `GameSearchService` can switch between our manual recursive Merge Sort ($O(n \log n)$, stable) and .NET's built-in IntroSort at runtime.

---

## 3. UML Diagrams

### Class Diagram
```mermaid
classDiagram
    class IGameEntity {
        <<interface>>
        +string Id
        +string Title
        +DateTime DateAdded
        +GetSummary() string
    }
    class Game {
        <<abstract>>
        +string Id
        +string Title
        +GameGenre Genre
        +GamePlatform Platform
        +int ReleaseYear
        +double Rating
        +decimal Price
        +double PlayTimeHours
        +CompletionStatus Status
        +FormatType()* string
        +CalculateEstimatedValue()* decimal
        +GetFormatDetails()* string
        +LogPlaytime(hours) void
        +MarkCompleted() void
    }
    class DigitalGame {
        +string Storefront
        +double FileSizeGb
        +bool HasDrm
    }
    class PhysicalGame {
        +PhysicalCondition Condition
        +bool IncludesOriginalCase
        +string StorageLocation
    }
    class IRepository~T~ { <<interface>> }
    class InMemoryGameRepository
    class GameFactory
    class GameLibraryService
    class ISortStrategy~T~ { <<interface>> }
    class ManualMergeSortStrategy~T~
    class BuiltInSortStrategy~T~
    class GameSearchService

    IGameEntity <|.. Game
    Game <|-- DigitalGame
    Game <|-- PhysicalGame
    IRepository <|.. InMemoryGameRepository
    GameLibraryService --> IRepository
    GameLibraryService --> GameFactory
    ISortStrategy <|.. ManualMergeSortStrategy
    ISortStrategy <|.. BuiltInSortStrategy
    GameSearchService --> ISortStrategy
```

### Sequence Diagram (Binary Search & Auto-Save)
```mermaid
sequenceDiagram
    actor User
    participant Menu as ConsoleMenu
    participant Search as GameSearchService
    participant Sort as ManualMergeSortStrategy
    participant Service as GameLibraryService
    participant Json as JsonGamePersistenceService

    User->>Menu: Choose 10 (Binary Search)
    Menu->>Service: GetAllGames()
    Service-->>Menu: IReadOnlyList~Game~
    Menu->>Search: BinarySearchByExactTitle(games, title)
    Search->>Sort: Sort(games, TitleComparison)
    Sort-->>Search: Sorted List~Game~
    Search-->>Menu: Match or null
    Menu-->>User: Display result
    User->>Menu: Choose 0 (Exit)
    Menu->>Json: Save(games, "Data/games.json")
```

---

## 4. How Others Can Use This Project

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or Visual Studio 2026)

### Clone, Build, Test & Run
```powershell
git clone https://github.com/pkit25dswm-ai/GamesManager.git
cd GamesManager
dotnet restore GamesLibrary.sln
dotnet build GamesLibrary.sln --no-restore
dotnet test GamesLibrary.sln --no-build
dotnet run --project GamesLibrary/GamesLibrary.csproj
```

### Interactive Menu Capabilities
- **CRUD & Workflows (1–9):** Add Digital/Physical games, view all or by ID, update details, log playtime, mark completed, delete with confirmation, view library statistics.
- **Algorithms (10–11):** Linear Search (keyword/genre), Binary Search (exact title), and sorting via Manual Merge Sort or Built-in .NET Sort.
- **Persistence & Reports (12–14):** Auto-load/save `Data/games.json` (with corrupted-file `.bak` recovery), export `Data/games_report.csv`, and view `Data/activity.log`.

---

## 5. CI/CD & Testing

- **CI/CD:** Configured in [.github/workflows/dotnet-ci.yml](.github/workflows/dotnet-ci.yml) — automatically restores, builds (`Release`), and runs all **35 xUnit tests** on every push or pull request to `main`.
- **Test Naming Convention:** `MethodOrFeature_Scenario_ExpectedResult` across `Day1AbstractionsTests` through `Day7IntegrationTests`.
