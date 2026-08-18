# ATM Solution — Architecture & Design

This document explains what the application does, how it's organized, the overall approach taken to build it, and the technical choices made along the way — including the trade-offs each one carries.

## 1. What it does

A single-user ATM demo: one person, two accounts (a Primary checking account and a Savings account), four operations — check balance, deposit, withdraw, transfer between the two accounts — plus a transaction history view. No login, no account creation; the two accounts are seeded on first run.

## 2. Architecture

**Vertical Slice Architecture, driven by CQRS via MediatR.** Instead of layering the codebase horizontally (a `Controllers/` folder, a `Services/` folder, a `Repositories/` folder — each one touched by every feature), the code is organized by *feature*: everything that "Deposit" needs — its command, validator, handler, API endpoint, and UI form — lives together under `Features/Transactions/Deposit/`. Touching Transfer can't accidentally break Withdraw, because they don't share a file.

Each feature slice follows the same shape:

```
Command/Query (ATM.Shared)  →  Validator (ATM.Shared)  →  Handler (ATM.Web)  →  Endpoint (ATM.Web)  →  UI Component (ATM.Web.Client)
```

A request's journey through the system, for a write (e.g. Withdraw):

```
Razor component → AtmApiClient (typed HttpClient)
   → POST /api/transactions/withdraw
      → ValidationBehavior   (FluentValidation: is the input well-formed?)
      → TransactionBehavior  (opens a DB transaction)
         → WithdrawHandler   (business rule: sufficient funds? mutate balance, record transaction)
      → SaveChangesAsync + commit
   → 200 OK / 400 with message
```

Two cross-cutting concerns are handled once, centrally, as MediatR pipeline behaviors, rather than being repeated in every handler:

- **`ValidationBehavior`** runs FluentValidation on every request (query or command) before it reaches the handler.
- **`TransactionBehavior`** wraps every *command* (not queries — an `ICommand<TResponse>` marker interface distinguishes the two) in a database transaction, calls `SaveChangesAsync`, and commits. Handlers never call `SaveChangesAsync` themselves — that boundary lives in exactly one place.

Domain rule violations (account not found, insufficient funds) throw a `DomainException`, caught by a single exception-handling middleware in `Program.cs` and translated to HTTP 400 with the message as the body. Everything else becomes a generic 500.

## 3. Code organization

Four projects, each with one job:

| Project | Role |
|---|---|
| **`ATM.Shared`** | Commands, queries, DTOs, FluentValidation validators. Referenced by both the server and the browser client, so the exact same C# types are used on both sides — no duplicate TypeScript DTOs, no API client generation, no mapping layer. Also defines `ICommand<TResponse>`, the marker interface pipeline behaviors use to tell writes from reads. |
| **`ATM.Web`** | The server: EF Core (`AppDbContext`, migrations, seeding), MediatR handlers, minimal API endpoints, domain entities (`Account`, `Transaction`), and the pipeline behaviors. No UI pages of its own beyond the host shell and a 404 page. |
| **`ATM.Web.Client`** | The Blazor WebAssembly app. All feature UI lives here — `Dashboard.razor` plus the Deposit/Withdraw/Transfer forms, balance card, and history table — because the app runs as WASM in the browser, not server-rendered. Talks to the API through a typed `AtmApiClient`; never touches EF Core or MediatR directly. |
| **`ATM.Tests`** | xUnit + Moq + FluentAssertions. Handler tests run against a *real* SQLite `:memory:` connection rather than a mocked `DbContext` — EF Core's LINQ translation and concurrency behavior are exactly what's under test, and mocking `DbSet<T>` doesn't exercise that. |

Within `ATM.Web`, each feature slice is a folder under `Features/` containing a `*Handler.cs` and a `*Endpoint.cs`:

```
Features/
├── Accounts/GetBalance/
└── Transactions/
    ├── Deposit/
    ├── Withdraw/
    ├── Transfer/
    └── GetHistory/
```

## 4. Overall approach & strategy

The build followed a deliberate sequence: **lock down every architectural decision before writing code**, then scaffold everything at once, then verify it actually runs.

1. **Decide the shape first.** Before any code existed, every structural choice was pinned down explicitly: Blazor render mode (WASM, which implies an API boundary since the browser can't touch EF Core directly), how the client calls the server (minimal API endpoints, chosen for slice-cohesion over MVC controllers), project split (3 projects so the client doesn't drag in server-only dependencies), .NET version, Tailwind build strategy, migration strategy, seed data, the overdraft rule, where validation responsibility splits between FluentValidation and handler logic, transaction-behavior scope, the transaction-history schema, UI layout, and test strategy. Getting these settled up front meant the scaffolding step had no open questions to improvise on.
2. **Scaffold the whole solution in one pass** — solution file, all four projects, package references, project references — then fill in the code slice by slice: shared contracts first, then domain entities and `DbContext`, then pipeline behaviors, then each handler/endpoint pair, then the UI, then tests.
3. **Verify by running it, not just building it.** `dotnet build` passing doesn't mean the app works — it was actually started and driven end-to-end with real HTTP requests (balance, deposit, withdraw, transfer, history, plus the two error paths: validation failure and insufficient funds) before calling it done. This caught two real runtime bugs that a clean build had hidden: MediatR was scanning the wrong assembly for handlers (registered `ATM.Shared`, but the handlers live in `ATM.Web`), and the WASM dashboard threw on every page load because Blazor's server-side prerendering pass ran the component through the *server's* DI container, which doesn't have `AtmApiClient` registered (that's only registered in the WASM host's own container).
4. **Review, then fix for real.** A dedicated code-review pass turned up four issues — a race condition allowing lost updates on concurrent withdrawals, an unstable transaction-history sort order, an avoidable extra database round-trip in Transfer, and duplicated account metadata in the UI — each fixed and covered by a new or adjusted test, not just noted.

## 5. Technical choices & trade-offs

| Choice | Why | Trade-off accepted |
|---|---|---|
| **Blazor Web App, WASM interactivity** | Single C# codebase end-to-end; no separate frontend framework, no TypeScript DTO duplication. | Every UI action pays an HTTP round-trip to the server, since WASM can't touch EF Core/MediatR directly — an Interactive Server render mode would avoid that latency at the cost of a persistent SignalR connection per user. |
| **3-project split (`Shared` / `Web` / `Web.Client`)** | The WASM client gets typed contracts without pulling in EF Core or MediatR as transitive dependencies. | One more project to keep wired correctly (references, assembly scanning) than the simpler 2-project template default. |
| **Minimal API endpoints, not MVC controllers** | Each endpoint lives inside its feature folder — a `MapDeposit()` extension next to `DepositHandler.cs` — keeping the vertical slice intact end-to-end. | Slightly more boilerplate per endpoint than a shared controller with multiple actions; a non-issue at 5 endpoints, would need a convention if this grew to dozens. |
| **MediatR + FluentValidation pipeline behaviors** | Validation and transaction-boundary logic are written once and apply uniformly, instead of being copy-pasted into every handler. | MediatR v13+ is dual-licensed (commercial for production use) — free for this exercise's dev/test scope; a real deployment would need a license or a pin to the last free v11.x release. |
| **SQLite + EF Core** | Zero external database install; migrations and seeding are pure C#. | SQLite has no native rowversion/timestamp type, so optimistic concurrency (`Account.RowVersion`) is a manual workaround — a `SaveChangesAsync` override regenerates the token on every write — rather than something the database does natively the way SQL Server's `rowversion` column would. |
| **Two accounts, no account-creation feature** | Matches the stated single-user scope exactly; avoids building a feature nothing exercises. | The account list is hardcoded in two places (`DbSeeder` on the server, `KnownAccounts` in `Dashboard.razor`) rather than fetched from an API — acceptable at 2 fixed accounts, would need a real "list accounts" endpoint if that ever changes. |
| **No overdraft, reject on insufficient funds** | Standard ATM behavior; a clear, simple business rule to enforce and test. | Enforced only in application code (handler-level check), not as a database constraint — the optimistic-concurrency fix (below) is what actually keeps this rule intact under concurrent requests, not the check itself. |
| **Optimistic concurrency on `Account.Balance`** | Two concurrent writes to the same account (e.g. a double-tap, or two browser tabs) previously both read the same balance, both passed the funds check, and the second commit silently overwrote the first — a real lost-update bug caught in review. | Adds a `RowVersion` column and a `DbUpdateConcurrencyException → 400` translation step; a concurrent request now fails loudly (asking the client to retry) rather than silently losing money, but there's no automatic retry — the caller has to resubmit. |
| **Tailwind CSS via standalone CLI binary** | No Node.js/npm dependency — fits the "one ecosystem" goal — and it wires into the build as an MSBuild pre-build step. | The binary that was fetched is Tailwind **v4**, which uses CSS-native configuration (`@import`/`@source`) instead of the more commonly-referenced `tailwind.config.js` — and the ~107MB binary itself isn't committed to git, so a fresh clone needs one manual download step before it'll build. |
| **In-memory SQLite for handler tests, not mocked `DbContext`** | Handlers are tested against real EF Core query translation and (after the concurrency fix) real optimistic-concurrency behavior — a mocked `DbSet<T>` can't reproduce either. | Each test class opens its own SQLite connection for isolation, which is marginally slower than a fully in-memory mock but catches an entire category of bugs mocks would miss (the concurrency test added during review is a direct example). |
