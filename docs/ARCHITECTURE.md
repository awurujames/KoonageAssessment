# Architecture and Technical Decisions

## Structure

The application is a modular monolith. Controllers handle HTTP concerns, application services contain workflow and authorization rules, domain classes describe the business data, and `AppDbContext` owns persistence configuration.

```text
HTTP Controllers
      ↓
Application Services
      ↓
EF Core AppDbContext
      ↓
SQLite (development) / relational database (production)
```

## Decisions

- ASP.NET Core Web API was selected for a small, maintainable C# service.
- JWT bearer authentication keeps the API stateless and supports separate role policies.
- Roles are represented by readable compile-time string constants in `UserRoles`, avoiding enum-to-string conversion in authorization code.
- SQLite keeps local setup simple; PostgreSQL or SQL Server can be used in production.
- EF Core global query filters make soft deletion safe by default.
- `RequestLog` stores email snapshots instead of actor IDs so audit records remain readable when users change email.
- A modular monolith is sufficient for the assessment and avoids premature microservice complexity.

## Trade-offs

The implementation favors clarity and a short delivery cycle. Notifications, distributed caching, background jobs, optimistic concurrency, and advanced reporting are intentionally deferred until they are required by production scale.
