# What was fixed

**Build errors:** removed the nonexistent `ITicketService`; AutoMapper removed (known vulnerabilities) and replaced with a small manual mapper; added missing `using SupportFlowUI.Components`; added `Routing` and `RenderMode` imports.
**UI:** Blazor pages now run in `InteractiveServer` mode (buttons did nothing before); ticket page loads one ticket via `GET /api/tickets/{id}`; nav shows Log out when signed in; removed fake fallback departments; nested `@if` restructured.
**Database:** complete model snapshot + Designer file, 14-digit migration id, Department FK matches model (Restrict).
**Docker:** volume mounted at `/data` instead of `/app`; `JWT_KEY` required; `.dockerignore`, `.gitignore`, `.env.example`.
**Security:** no hard-coded JWT key (dev key only in appsettings.Development.json, startup fails if missing); Swagger only in Development or when `Swagger:Enabled`; CORS limited to the UI origin; Swagger Authorize button added; admin password configurable.
**Logic:** audit log gets the real ticket id; `PUT /tickets/{id}` validates status/priority/department/agent and only admins reassign; agents can no longer open other agents' tickets; closed tickets reject messages; admins cannot change their own role; duplicate departments rejected; AI failures return 503 instead of being saved as a draft; the AI reply is parsed so only the draft is sent to customers; `IsAIDraft` is recorded; status/priority/assign changes are audited.

## Final-period additions (from the course guide)
AI auto-triage on submit (department, priority, summary, draft); explicit database transaction on ticket creation; AutoMapper restored (rubric item 3); customers can edit their own open tickets; EditForm + DataAnnotations forms; delete confirmation modal; toast notifications; loading skeletons and red error banner with retry; card grid / table toggle with search and filters; Admin page (roles, create agents, departments); assign agent and change priority on the ticket page; 429/5xx retry with exponential backoff; rubric checklist in `REQUIREMENTS_CHECKLIST.md`.
