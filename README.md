## RedGrape Clean Architecture Template

The RedGrape Clean Architecture Template helps you create a new project following the Clean Architecture principles.

### Jump right into building new project

```cs
dotnet new install RedGrape.Templates::1.1.2
```

After installing RedGrape.Templates, to ensure everything is set up correctly, run this command in the command prompt

```cs
dotnet new --list
```

You should see this project in the list of dotnet projects.

```cs
RedGrape Template of clean Artitechture       RedGrape.Clean              [C#]        RedGrape/Template
```

Now you can create your project with a name of your choice.

```cs
dotnet new RedGrape.Clean -n MyProject
```

### Restore and build locally

To restore and build the template package locally:

```cs
dotnet restore working/RedGrape.Templates.csproj
dotnet build working/RedGrape.Templates.csproj
```

To build the full template solution:

```cs
dotnet build working/content/RedGrape.Clean.Template/RedGrape.sln
```

### Publish to NuGet.org with GitHub Actions

This repository includes a GitHub Actions workflow at `.github/workflows/build.yml` that publishes the template package to NuGet.org when a pull request is merged into `main`.

To use trusted publishing:

1. In your NuGet.org account, add a Trusted Publishing policy for:
   - Repository owner: `RezaNazem`
   - Repository: `RedGrape.Clean`
   - Workflow file: `build.yml`
2. In GitHub, add this repository secret:
   - `NUGET_USERNAME` = your NuGet.org profile username

The workflow uses OIDC to request a short-lived NuGet API key during the publish step, so you do not need to store a long-lived NuGet API key in GitHub Secrets.

### Version bump rules

When a pull request is merged into `main`, the workflow updates `working/RedGrape.Templates.csproj` and bumps `PackageVersion` based on the pull request title:

- `fix: ...` → patch bump, for example `1.1.1` → `1.1.2`
- `feat: ...` → minor bump, for example `1.1.1` → `1.2.0`
- `feat!: ...` → major bump, for example `1.1.1` → `2.0.0`

Use one of these prefixes in the pull request title so the versioning workflow can choose the correct next version.
