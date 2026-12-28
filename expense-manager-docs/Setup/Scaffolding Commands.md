# Scaffolding Commands

How the solution was originally generated, from `docs/1.Commands.txt`.

## Generate from the Ardalis Clean Architecture template

```bash
# Install the template (once)
dotnet new install Ardalis.CleanArchitecture.Template

# Scaffold the solution with the Aspire option
dotnet new clean-arch -o ExpenseManagement --aspire
```

## Everyday commands (current solution)

```powershell
# Build / test the whole solution (.slnx)
dotnet build ExpenseManagement.slnx -c Debug
dotnet test  ExpenseManagement.slnx -c Debug

# Run the API directly
dotnet run --project src/ExpenseManagement.Api
#   OpenAPI:  /openapi/v1.json
#   Scalar:   /scalar/v1
#   Health:   /health   (Development only)

# Run everything under the Aspire app host (dashboard + api)
dotnet run --project src/ExpenseManagement.AspireHost
```

See [[Project Structure]] and [[Decisions]] for why the solution is shaped this way.
