# ATM Solution

A single-user ATM demo built as a .NET 10 Blazor Web App (WebAssembly client) using Vertical Slice Architecture with CQRS/MediatR, FluentValidation, and EF Core over SQLite.

See [ARCHITECTURE.md](ARCHITECTURE.md) for design decisions and trade-offs.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- (Windows x64 only, for now) internet access to fetch the standalone Tailwind CLI binary — see setup step 2

## Setup

### 1. Clone and restore

```
git clone <this-repo>
cd atm-solution
dotnet restore
```

### 2. Download the Tailwind CLI binary

CSS is compiled by a standalone `tailwindcss.exe` binary that lives in `src/ATM.Web/` but is **not committed to git** (it's ~107MB). Download it once:

```
curl -fsSL -o src/ATM.Web/tailwindcss.exe https://github.com/tailwindlabs/tailwindcss/releases/latest/download/tailwindcss-windows-x64.exe
```

`dotnet build` runs this binary automatically on every build (an MSBuild pre-build target), regenerating `src/ATM.Web/wwwroot/css/output.css`. If you're not on Windows x64, grab the matching binary for your platform from the [Tailwind releases page](https://github.com/tailwindlabs/tailwindcss/releases) and update the `Exec` command in `ATM.Web.csproj` accordingly.

### 3. Build

```
dotnet build
```

### 4. Run

```
dotnet run --project src/ATM.Web/ATM.Web.csproj
```

On first run, the app automatically applies EF Core migrations and seeds two accounts:

| Account | Number | Starting Balance |
|---|---|---|
| Primary | 1001 | $500.00 |
| Savings | 1002 | $5000.00 |

Open the URL printed in the console (e.g. `https://localhost:7044`) to use the dashboard. First run over HTTPS may prompt to trust the local dev cert — run `dotnet dev-certs https --trust` if so.

### 5. Run tests

```
dotnet test
```

## Features

- **Get Balance** — view current balance for either account
- **Deposit** / **Withdraw** — with validation (positive amounts only) and an insufficient-funds check (no overdraft allowed)
- **Transfer** — moves funds atomically between the two seeded accounts
- **Transaction History** — running balance-after and linked account for transfers, newest first

## Project structure

```
atm-solution/
├── ATM.slnx
├── src/
│   ├── ATM.Shared/        # Commands, queries, DTOs, FluentValidation validators — shared by server and WASM client
│   ├── ATM.Web/           # Server host: EF Core, MediatR handlers, minimal API endpoints, domain entities
│   └── ATM.Web.Client/    # Blazor WebAssembly: dashboard UI, calls the API via a typed HttpClient
└── tests/
    └── ATM.Tests/         # xUnit + Moq + FluentAssertions, handlers tested against real in-memory SQLite
```

## Notes

- **MediatR** is v14+, which is dual-licensed (Lucky Penny Software) — free for development/testing, requires a paid license for production use.
- Account balances use an optimistic concurrency token (`Account.RowVersion`), so two concurrent writes to the same account will have one fail with a "modified by another request" error rather than silently losing an update.
- To add a new EF Core migration: `dotnet ef migrations add <Name> --project src/ATM.Web/ATM.Web.csproj --startup-project src/ATM.Web/ATM.Web.csproj -o Infrastructure/Migrations`
