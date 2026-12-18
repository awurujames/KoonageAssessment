# API Guide

All protected endpoints require `Authorization: Bearer <token>`.

## Authentication

- `POST /api/auth/register` — creates a Customer account.
- `POST /api/auth/login` — returns a JWT token.

## Requests

- `POST /api/requests` — Customer creates a request.
- `GET /api/requests` — current role's visible requests. Supports `search`, `status`, `priority`, `page`, and `pageSize`.
- `GET /api/requests/{id}` — view an authorized request.
- `GET /api/requests/{id}/logs` — view authorized request logs.

## Admin

- `POST /api/admin/users/support-admin` — create a SupportAdmin account.
- `GET /api/admin/requests` — Admin sees all active and deleted requests.
- `PUT /api/admin/requests/{id}/assignment` — assign to a SupportAdmin.
- `PUT /api/admin/requests/{id}/status` — update any request status.
- `DELETE /api/admin/requests/{id}` — soft-delete a request.
- `POST /api/admin/requests/{id}/restore` — restore a soft-deleted request.

## Support Admin

- `GET /api/support/requests` — assigned active requests only.
- `PUT /api/support/requests/{id}/status` — update an assigned request.

## Dashboard

- `GET /api/dashboard` — totals grouped by status according to caller visibility.

Request lists and logs are returned newest-first. An already assigned request cannot be reassigned once it is `InProgress`.
