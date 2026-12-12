# Rubric checklist: where each requirement is implemented

| # | Requirement | Where |
|---|---|---|
| 1 | Web API with 2+ related entities | `SupportFlowApi/Models` (User 1:N Ticket, Ticket 1:N TicketMessage, Department 1:N Ticket); `Data/AppDbContext.cs` |
| 2 | EF Core Code-First + a transaction | `Migrations/`; transaction in `TicketsController.Create` (ticket + audit log saved together) |
| 3 | DTOs + AutoMapper + DataAnnotations | `DTOs/`, `Mapping/MappingProfile.cs`, `[Required]/[MaxLength]/[MinLength]` on DTOs |
| 4 | JWT + role-based authorization | `Program.cs` (JwtBearer), `AuthController`, `[Authorize(Roles=...)]`, `CanAccess()` in `TicketsController` |
| 5 | Blazor consuming the API via HttpClient service | `SupportFlowUI/Services/ApiClient.cs` (typed client registered in `Program.cs`) |
| 6 | Full CRUD UI, confirmations, toasts | `Pages/Home.razor` (EditForm create/edit, `ConfirmModal` delete), `Shared/Toasts.razor`, `Services/ToastService.cs`, `Pages/Admin.razor` |
| 7 | AI integration with secure key | `Services/GroqAIService.cs` (retry/backoff), `Services/TicketTriage.cs`, key via `dotnet user-secrets` / env var |
| 8 | Docker for the API | `SupportFlowApi/Dockerfile`, `docker-compose.yml` |
| 9 | GitHub repo, README, commits, tags | `README.md`; create tags `attempt-1`, `attempt-2`, `presentation-final` |
| 10 | PDF documentation on Google Drive | You still need to write and upload this (not part of the code) |

Good two code snippets for the presentation: the `Create` action (transaction + AI triage) and `GroqAIService.GenerateAsync` (retry with exponential backoff).
