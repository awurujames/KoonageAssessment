# Koonage Service Request Management — Implementation Tracker

## Completed

- [x] Created a standalone solution separate from `EnerDeFiInterviewAssessment1`.
- [x] Added ASP.NET Core API and xUnit test projects.
- [x] Added Customer, SupportAdmin, and Admin roles.
- [x] Added JWT login and customer registration flow.
- [x] Added password hashing.
- [x] Added ServiceRequest and RequestLog entities.
- [x] Added email snapshots to request logs.
- [x] Added `IsDeleted` to all application entities.
- [x] Added EF Core global soft-delete filters.
- [x] Added customer, SupportAdmin, and Admin request visibility rules.
- [x] Added assignment and status workflows.
- [x] Added dashboard totals and request filtering.
- [x] Added API and security documentation.
- [x] Added status-transition tests.
- [x] Confirmed the solution builds successfully.

## In progress

- [x] Add authentication and authorization integration tests.
- [x] Add request ownership and SupportAdmin assignment-isolation tests.
- [x] Add soft-delete integration tests.
- [x] Add dashboard and filtering tests.
- [x] Add restore endpoint for Admin users.
- [x] Add Admin-only SupportAdmin creation endpoint.
- [x] Add pagination to list endpoints.
- [x] Add request validation with clear field-level errors.

## Final verification

- [x] Run `dotnet test` successfully — 7 tests passed.
- [x] Start the API and verify customer registration/JWT smoke flow.
- [x] Manually verify registration, login, request creation, assignment, logs, and soft deletion.
- [ ] Replace development JWT and seed credentials with deployment secrets.
- [x] Review dependency vulnerability warnings before submission — recorded in `docs/DEPENDENCIES.md`; patched versions should be selected before production.
- [x] Complete ERD and architecture documents.
- [x] Complete AI usage disclosure.
- [x] Add interactive Swagger UI with JWT bearer authorization.
- [x] Replace role enum usage with readable `UserRoles` string constants.
- [x] Prevent reassignment of assigned requests once they are `InProgress`.
- [x] Order requests and logs newest-first.
