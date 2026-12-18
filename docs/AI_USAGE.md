# AI Usage Disclosure

ChatGPT was used to help structure the implementation plan, review the role model, suggest API boundaries, and identify security and testing cases.

All generated suggestions were reviewed and adapted. One suggestion was to allow unrestricted status changes; it was rejected in favor of explicit status-transition rules and audit logs.

Quality was validated with compilation, 11 automated tests, a live registration/JWT smoke test, and manual review of the authorization and soft-delete paths.
