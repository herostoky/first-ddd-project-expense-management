# Decisions

Key technical decisions taken during the cleanup / .NET 10 migration. See [[Project Structure]].

## 1. Target .NET 10 (LTS)

All projects target `net10.0`. The installed SDK is **.NET 11** (11.0.101), which builds `net10.0` fine, and the .NET 10 runtime is installed. .NET 10 is LTS; chosen deliberately over the newer STS .NET 11.

## 2. One HTTP stack: controllers, not FastEndpoints

The template shipped two web layers — `Web` (FastEndpoints) and `Api` (controllers + MediatR). The real work (user sign-in/sign-up) lived in `Api`, so **`Web` was deleted** and `Api` is the single host. Its functional tests were rebuilt against `Api`.

## 3. Keep Aspire, rewired to one resource

`AspireHost`, `ServiceDefaults` and `AspireTests` are retained. The app host now orchestrates only the `api` resource, and `Api` wires `AddServiceDefaults()` / `MapDefaultEndpoints()`.

## 4. `Contributor` is deprecated reference code, not deleted

The template's `Contributor` aggregate (aggregate → use cases → EF config → tests) is the only fully working end-to-end slice, so it is kept as a **reference pattern** to mirror when building the real expense features. Every `Contributor` type is marked `[Obsolete]` with an explanatory comment. Because `TreatWarningsAsErrors` is on, `CS0612;CS0618` are added to `NoWarn` so the solution tolerates referencing the obsolete reference code.

## 5. `Ardalis.SharedKernel` pinned to 3.0.1

SharedKernel **4.0+ dropped MediatR** for the `Mediator` source-generator library (and removed `MediatRDomainEventDispatcher` and the `ICommand`/`IQuery` markers). This project is MediatR-based, so **3.0.1** — the last MediatR-coupled release (MediatR 12.5.0) — is used. The deprecated Contributor use cases were switched to MediatR's `IRequest`/`IRequestHandler` directly (matching how `UserSignIn` already works).

## 6. Package versions under NuGet audit

`TreatWarningsAsErrors` + the .NET 11 SDK's NuGet audit turn known-vulnerable packages into build errors. Resolved by:

- **EF Core / ASP.NET Core**: `10.0.16` (the net10 LTS line) + `Ardalis.Specification[.EntityFrameworkCore] 10.0.0`.
- **Aspire**: `17.0.2` (AppHost SDK + packages), with `ASPIRE012` (staged-migration advisory) suppressed.
- **OpenTelemetry**: `1.22.0` — the current, vulnerability-free release and at/above Aspire 17's floor.
- **`Microsoft.Extensions.*` utility libs rolled forward to `11.x`** — latest Aspire + OTel require them, and these libraries are backward-compatible and consumable from a net10 target. The runtime, EF Core and ASP.NET Core shared framework stay on 10.0.16.
- **MailKit** held at the latest `4.x` (`4.18.2`) — past the 4.8.0 advisory and keeps the `SendAsync(MimeMessage)` API (5.x reworked it).
- **YamlDotNet** transitive-pinned to `18.1.2` (patched) via central transitive pinning.

> [!note] Tradeoff & alternative
> Mixing the `11.x` `Microsoft.Extensions.*` utilities into a `net10` app is driven by the **latest Aspire being .NET 11-oriented**. The pure-LTS alternative is to pin Aspire/OTel to a net10-aligned release so every dependency stays on `10.x` — at the cost of older Aspire tooling. Revisit if strict LTS purity is preferred.

## 7. `.slnx` solution format

Migrated from the legacy `.sln` to the XML **`.slnx`** format (`dotnet sln migrate`); the old `.sln` was removed (`ExpenseManagement.sln.DotSettings` kept for Rider/ReSharper).
