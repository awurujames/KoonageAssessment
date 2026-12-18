# Entity Relationship Diagram

```mermaid
erDiagram
    USER ||--o{ SERVICE_REQUEST : creates
    USER ||--o{ SERVICE_REQUEST : assigned_to
    SERVICE_REQUEST ||--o{ REQUEST_LOG : has

    USER {
        uuid Id PK
        string FullName
        string Email UK
        string PasswordHash
        string Role
        bool IsDeleted
    }
    SERVICE_REQUEST {
        uuid Id PK
        string Title
        string Description
        string Category
        string Priority
        string Status
        uuid CustomerId FK
        uuid AssignedSupportAdminId FK
        datetime ResolvedAtUtc
        bool IsDeleted
    }
    REQUEST_LOG {
        uuid Id PK
        uuid ServiceRequestId FK
        string Action
        string PreviousStatus
        string NewStatus
        string PerformedByEmail
        string AssignedToEmail
        string Comment
        bool IsDeleted
    }
```
