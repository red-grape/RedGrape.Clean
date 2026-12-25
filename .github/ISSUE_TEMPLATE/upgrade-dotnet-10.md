---
name: Upgrade SDK to .NET 10
about: Upgrade RedGrape.Templates from .NET 8/.NET 7 to .NET 10
title: '[Upgrade] Migrate to .NET 10 SDK'
labels: ['upgrade', 'dotnet-10', 'enhancement']
assignees: ''
---

## Description
Upgrade the RedGrape Clean Architecture Template and all its projects from .NET 8 / .NET 7 to the .NET 10 SDK so users can scaffold projects targeting .NET 10.

## Motivation
- .NET 8 reaches end of support in November 2026.
- .NET 10 is the current LTS release.
- Keeping the template current ensures new projects built with `dotnet new RedGrape.Clean` start on a supported framework.

## Current state (from `working/RedGrape.Templates.csproj` and template content)
| Item | Current value | Target value |
|------|--------------|--------------|
| Template package target framework | `net8.0` | `net10.0` |
| `RedGrape.Rest.csproj` | `net8.0` | `net10.0` |
| `RedGrape.Application.csproj` | `net8.0` | `net10.0` |
| `RedGrape.Domain.csproj` | `net8.0` | `net10.0` |
| `Infrastructure/RedGrape.DB/RedGrape.DB.csproj` | `net8.0` | `net10.0` |
| `RedGrape.Mapper.csproj` | `net7.0` | `net10.0` |
| `Microsoft.EntityFrameworkCore` | `7.0.10` | latest compatible with .NET 10 |
| `Microsoft.EntityFrameworkCore.SqlServer` | `7.0.10` | latest compatible with .NET 10 |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | `7.0.10` | latest compatible with .NET 10 |
| `Serilog.AspNetCore` | `7.0.0` | latest compatible with .NET 10 |
| `Swashbuckle.AspNetCore` | `6.5.0` | latest compatible with .NET 10 |
| Package version | `1.1.2` | bump per semver |
| `Microsoft.TemplateEngine.Tasks` | `*` | keep `*` |

## Files to review / update
- `working/RedGrape.Templates.csproj` — `TargetFramework`, `PackageVersion`, package references
- `working/content/RedGrape.Clean.Template/RedGrape.sln`
- `working/content/RedGrape.Clean.Template/RedGrape.Rest/RedGrape.Rest.csproj`
- `working/content/RedGrape.Clean.Template/RedGrape.Application/RedGrape.Application.csproj`
- `working/content/RedGrape.Clean.Template/RedGrape.Domain/RedGrape.Domain.csproj`
- `working/content/RedGrape.Clean.Template/RedGrape.Mapper/RedGrape.Mapper.csproj`
- `working/content/RedGrape.Clean.Template/Infrastructure/RedGrape.DB/RedGrape.DB.csproj`
- Any `global.json`, `Directory.Build.props`, or `Directory.Build.targets` if present

## Acceptance criteria
- [ ] All template projects target `net10.0`
- [ ] `RedGrape.Mapper` upgraded from `net7.0` to `net10.0`
- [ ] All NuGet package references updated to versions compatible with .NET 10
- [ ] Template package itself targets `net10.0`
- [ ] `dotnet build` succeeds for the template package
- [ ] `dotnet new install` works and generated solution builds on .NET 10 SDK
- [ ] Package version bumped and `README.md` usage instructions still accurate

## Notes
- Verify there are no breaking changes in EF Core / ASP.NET Core between 7/8 and 10 that affect the sample controllers, services, or DbContext.
- Test scaffold output with `dotnet new RedGrape.Clean -n TestProject` on a machine with .NET 10 SDK installed.
