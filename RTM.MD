# SRS Requirements Traceability Matrix (RTM) - CEMS

| SRS ID | Requirement / Use Case | Implementation | Verification / Evidence | Status |
| --- | --- | --- | --- | --- |
| UC-001 / AC-001 | Public Event Catalog (browse, search, filter, paging, details) | EventsController, Views/Events/ | Verified on live Azure HTTPS URL | Verified |
| UC-002 / AC-002 | Account Registration, Login, Protected Access, Logout | ASP.NET Core Identity | Verified on live Azure HTTPS URL | Verified |
| UC-003 / AC-003 | Participant Event Registration & Capacity Check | RegistrationsController, Services/ | Verified on live Azure HTTPS URL | Verified |
| UC-004 / AC-004 | My Registrations & Cancellation (capacity release) | RegistrationsController, Views/Registrations/ | Verified on live Azure HTTPS URL | Verified |
| UC-005 / AC-005 | Organizer Event Lifecycle (draft, publish, edit, cancel, delete) | EventsController (Organizer role + owner checks) | Verified on live Azure HTTPS URL | Verified |
| UC-006 / AC-006 | Organizer Roster, Registration Count & Remaining Capacity | EventsController / RegistrationsController | Verified on live Azure HTTPS URL | Verified |
| UC-007 / AC-007 | Administrator Role Management & Category CRUD | AdminController, CategoriesController | Verified on live Azure HTTPS URL | Verified |
| UC-008 | Administrator Cross-Owner Event Oversight & Cancellation | AdminController (Admin-only oversight route) | Verified on live Azure HTTPS URL | Verified |
| NFR-REL-001-003 / AC-008 | Persistence, Atomicity & Capacity Enforcement | EF Core + Azure SQL + unique constraints | Verified across restarts/redeploy | Verified |
| NFR-SEC-001-005 / AC-009 | Authorization, Anti-Forgery, Secrets & Safe Errors | Authorize, ValidateAntiForgeryToken, App Service env vars, Production mode | Verified (404 on foreign non-published event, no secrets in repo) | Verified |
| AC-010 | Executed Automated Tests | CampusEvents.Tests + GitHub Actions CI | Verified via dotnet test and CI workflow | Verified |
| AC-011 | Required System Qualities | Lesson 9 hardening + Azure HTTPS | Verified on live Azure App Service | Verified |
| AC-012 | Approved Deployed Environment & End-to-End Demo | Azure App Service (cesmApp) + Azure SQL (cemsdb) | Live URL: https://cesmapp-adheeaa7f2afh7d8.spaincentral-01.azurewebsites.net/Events | Verified |
| AC-013 | Reproducible Setup & Execution Documentation | README.MD, RTM.MD, docs/Production-Readiness.md | Committed in repository | Verified |
