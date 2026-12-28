# PayFlow solution architecture

## Projects

- `PayFlow.API`: ASP.NET Core host, HTTP controllers, middleware, OpenAPI, authentication/authorization pipeline and composition root.
- `PayFlow.Modules.*`: one assembly per business module. Each module contains `Contracts`, `Domain`, `Application`, `Infrastructure`, and `Composition` areas.
- `PayFlow.API` references the module assemblies and invokes their composition methods. A module must not reference another module's Infrastructure or internal Domain types.

## Module boundaries

The 14 module assemblies are Identity, Merchants, Administration, Verification, Providers, Payments, Routing, Pricing, Ledger, Settlements, Reconciliation, Webhooks, Reporting and Messaging. Public cross-module DTOs and interfaces belong in each module's `Contracts` area. Keep implementation types internal where practical.

## Persistence

Each module has a module-owned DbContext in `Infrastructure/Persistence`. All contexts initially point to the same SQL Server database, but each module owns its mappings and future migrations. Avoid EF navigation properties across module boundaries; persist foreign module identifiers (for example `MerchantId`) and use contracts for cross-module data. Identity's `ApplicationUser` is an infrastructure persistence model and derives from ASP.NET Core Identity.

The original `PayFlowDbContext` and its existing migrations remain in the API project as a **temporary migration bridge** for the current Merchant schema and controller. Do not delete them or run new migrations against the new contexts until the existing schema has been reviewed and a migration baseline/ownership plan has been agreed. The current merchant registration controller is also transitional: it still uses the legacy context and should be moved behind a Merchants application use case before implementing the full registration workflow.

## Clean Architecture dependency direction

Within a module, Domain should remain framework-independent. Application orchestrates use cases and depends inward on Domain and public contracts. Infrastructure implements persistence/provider/messaging adapters and depends on Application/Domain. The API host is the composition root. Because each module currently uses one assembly with layer folders, layer-level compile-time isolation is not complete; use `internal` visibility and architecture tests, and split a complex module into separate layer assemblies only when justified.

## Important boundary correction

Payments stores `MerchantId` and owns its `PaymentEnvironment` enum; it does not navigate to the Merchants entity or import a Providers domain enum. This keeps payment domain logic independent of other modules.

## Build and run

Requires the .NET 10 SDK. Open `PayFlow.slnx` or run `dotnet build PayFlow.slnx`. Configure `ConnectionStrings:DefaultConnection` using user secrets or environment variables. Do not commit real credentials.

## Current implementation status

This is a structural refactor/scaffold based on the supplied source. Existing entities and Merchant EF configurations have been preserved where possible. Module contexts and composition entry points are scaffolding; most application use cases, module contracts, authentication, module migrations, and architecture tests still need implementation. The environment used to prepare this archive did not have the .NET SDK, so the solution could not be compiled or tested here.
