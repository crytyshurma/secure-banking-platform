# CLAUDE.md

Guidance for Claude Code working in this repository.

## Project

Project 3 of the WM Joiners pre-joining assessment: a secure banking web app plus an AI assistant for support agents.
- **Customers**: register/profile, apply for products, upload KYC, track status, get approval/rejection notifications.
- **Agents**: handle support tickets and use AI for summary, suggested reply, sentiment, next-best actions.
- **Admins**: approve/reject applications, verify KYC, create agent accounts. One admin is seeded at startup.

Design (folders, tables, endpoints, phases): `docs/ARCHITECTURE.md`. Update it when a design decision changes.
UI mockups: `docs/ui/` (one PNG per screen). Before building a page, look at its mockup and match it; use `00-component-sheet-*.png` for colours, spacing and shared components.

## Most important rule: keep it simple

The author must be able to read, understand and explain every file.
- One API project, one React app. No Clean Architecture layers, MediatR, repositories, generic base classes, or extra patterns.
- Flow is always **Controller → Service → AppDbContext**.
- Short methods, clear names, a brief comment where the "why" isn't obvious.
- Add a library only when it clearly saves effort (e.g. BCrypt, Azure SDKs, axios).
- Build only what the problem statement needs (see `docs/ARCHITECTURE.md` §8). Don't add extra features (product management, user deactivation, ticket statuses, search, email, password reset) unless the user asks.

## Stack

- Backend: ASP.NET Core 10 Web API (.NET 10 LTS), EF Core 10, SQL Server (SQL Server 2022 Express locally, instance `localhost\SQLEXPRESS`).
- Frontend: React + Vite (JavaScript), React Router, axios.
- Azure: Blob Storage (KYC files; Azurite locally), Azure OpenAI (AI assistant). The app is not deployed; deployment is optional and not part of the brief.

## Commands

```bash
# backend
dotnet build backend/BankingApp.sln
dotnet test  backend/BankingApp.sln
dotnet run --project backend/BankingApp.Api --launch-profile http   # http://localhost:5155/swagger
dotnet tool restore                                                 # installs dotnet-ef (local tool)
dotnet ef migrations add <Name> --project backend/BankingApp.Api
dotnet ef database update     --project backend/BankingApp.Api

# Azurite (local Blob Storage, needed for KYC uploads) — run from the project folder
npx.cmd --yes --package azurite@3.33.0 azurite-blob --location .azurite --skipApiVersionCheck --blobHost 127.0.0.1 --blobPort 10000

# frontend (inside frontend/banking-ui) — http://localhost:5173
npm install
npm run dev
npm run lint
npm run build
```

## Where things are

- `backend/BankingApp.Api/Models/` — one class per table; enums in `Enums.cs` (stored as text).
- `backend/BankingApp.Api/Data/AppDbContext.cs` — table configuration and seeded products. `DbSeeder.cs` creates the first admin from config.
- `backend/BankingApp.Api/Dtos/` — request/response classes, one file per feature, validated with data annotations.
- `backend/BankingApp.Api/Services/` — all business logic. Throw `AppException(message, statusCode)` for expected errors; `Middleware/ErrorHandlingMiddleware.cs` turns it into `{ "message": "..." }`.
- `backend/BankingApp.Api/Helpers/ClaimsPrincipalExtensions.cs` — `User.GetUserId()` reads the id from the JWT.
- Secrets (`Jwt:Key`, `AdminSeed:Password`, `AzureOpenAI:*`) are in user-secrets. Tests use the `Testing` environment and an in-memory database (`BankingApp.Tests/TestData.cs`).
- `frontend/banking-ui/src/auth/` — `AuthContext` (`useAuth()` → user, login, logout) and `authStorage` (sessionStorage, role home pages).
- `frontend/banking-ui/src/components/` — `Layout`, `Navbar` (role menus), `ProtectedRoute` (role check), `Modal`, `StatusBadge`.
- `frontend/banking-ui/src/pages/{customer,agent,admin}/` — one file per screen. Shared ticket pieces: `components/ChatThread.jsx`, `components/AiPanel.jsx`, `hooks/useTicket.js`.
- `backend/BankingApp.Api/Services/AiService.cs` — the only code that calls Azure OpenAI. Tests use a fake `HttpMessageHandler`.
- `frontend/banking-ui/src/index.css` — design tokens and shared styles (buttons, inputs, cards, tables, badges, banners). Reuse these classes instead of writing new CSS.
- `frontend/banking-ui/src/api/client.js` — the single axios instance; add one `xxxApi.js` file per feature.
- `frontend/banking-ui/src/components/StatusBadge.jsx` — use for every status pill.

## Rules

- Never commit secrets. Use `dotnet user-secrets` locally.
- Customers may only access their own data — read `UserId` from the JWT, never trust an id from the request body.
- Three roles: `Customer`, `Agent`, `Admin`. Use `[Authorize(Roles = "...")]` on controllers. Only Admin approves applications or verifies KYC (separation of duties).
- Registration always creates a `Customer`; never read the role from the request. Agents are created only by an Admin.
- Money is `decimal(18,2)`; dates are UTC.
- KYC uploads: allow only PDF/JPG/PNG, max 5 MB; Blob container is private.
- AI output is only a suggestion — the agent edits and sends it.
- Don't log passwords, tokens, or document contents.
