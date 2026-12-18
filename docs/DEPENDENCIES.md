# Dependency Audit

The NuGet vulnerability audit was run on 2026-12-18 with:

```powershell
dotnet list Koonage.Api\Koonage.Api.csproj package --vulnerable --include-transitive
```

The current .NET 10 package graph reports advisories for:

- `Microsoft.Extensions.Identity.Core` 10.0.8 — moderate and high advisories.
- `SQLitePCLRaw.lib.e_sqlite3` 2.1.11 — high advisory through SQLite.

These warnings are recorded for explicit review before production deployment. The assessment build and tests pass, but production deployment should move to patched package versions when compatible fixes are available and repeat the audit.
