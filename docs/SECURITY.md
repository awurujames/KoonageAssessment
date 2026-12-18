# Security and Production Notes

- Passwords are hashed with ASP.NET Core's `PasswordHasher`.
- JWT validation checks issuer, audience, lifetime, and signing key.
- Role authorization and ownership/assignment checks are enforced server-side.
- Customers cannot provide a customer ID when creating a request.
- EF Core global filters hide soft-deleted records by default.
- The development JWT key and seed password must be replaced with secret-store values in production.
- For larger deployments, add pagination, rate limiting, centralized logs, metrics, backups, and background jobs for notifications.
- Add optimistic concurrency before multiple administrators update the same record concurrently.
