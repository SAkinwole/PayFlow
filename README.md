# PayFlow

PayFlow is a modular-monolith payment orchestration platform built with .NET 10.

See [ARCHITECTURE.md](ARCHITECTURE.md) for project boundaries, persistence ownership, migration notes and build instructions.

## Quick start

1. Install the .NET 10 SDK.
2. Configure `ConnectionStrings:DefaultConnection` using .NET user-secrets or environment variables.
3. Open `PayFlow.slnx` in Visual Studio or run `dotnet build PayFlow.slnx`.
4. Run `PayFlow.API`.

The current merchant registration endpoint is transitional and still uses the original API-level `PayFlowDbContext`; it is not yet the final modular registration workflow. Existing migrations are retained as a bridge.
