# Architecture

Project 3 of the WM Joiners pre-joining assessment. The goal is a **simple, easy-to-explain** full-stack app: .NET Core backend, React frontend, Azure services. We pick the plain option whenever there's a choice.

## 1. Overview

```
React app  ──►  ASP.NET Core 8 Web API  ──►  SQL Server (EF Core)
 (customer +          │
  agent pages)        ├──►  Azure Blob Storage   (KYC files)
                      └──►  Azure OpenAI         (AI assistant)
```

- **One** backend project and **one** React app.
- Users have a role: `Customer` or `Agent`. The React app shows different pages based on the role.
- Login uses a JWT token. Passwords are hashed with BCrypt.

## 2. Folder Structure

```
secure-banking-platform/
├── README.md
├── CLAUDE.md
├── .gitignore
├── docs/
│   └── ARCHITECTURE.md
├── backend/
│   ├── BankingApp.sln
│   ├── BankingApp.Api/
│   │   ├── Controllers/     ← one controller per feature (Auth, Profile, Products, Applications, Kyc, Notifications, Tickets, Ai)
│   │   ├── Models/          ← database entities (User, Application, ...)
│   │   ├── Dtos/            ← request/response classes sent over the API
│   │   ├── Data/            ← AppDbContext + seed data
│   │   ├── Services/        ← business logic (AuthService, ApplicationService, BlobService, AiService, ...)
│   │   ├── Migrations/      ← EF Core migrations (generated)
│   │   ├── Program.cs       ← app setup: DI, JWT, CORS, Swagger
│   │   └── appsettings.json ← non-secret settings only
│   └── BankingApp.Tests/    ← xUnit tests for services
└── frontend/
    └── banking-ui/          ← React + Vite
        └── src/
            ├── api/         ← axios client + one file per feature
            ├── pages/
            │   ├── customer/  ← Register, Login, Profile, Products, Apply, MyApplications, Kyc, Notifications
            │   └── agent/     ← Applications review, Tickets, TicketDetail (with AI panel)
            ├── components/  ← shared UI (Navbar, StatusBadge, ...)
            └── App.jsx      ← routes
```

Request flow: **Controller → Service → AppDbContext**. Controllers only receive the request and return the response; services hold the logic.

## 3. Database Tables

8 tables. Every table has `Id` (int, identity) and `CreatedAt`.

| Table | Columns | Notes |
|-------|---------|-------|
| **Users** | Id, Email (unique), PasswordHash, Role, CreatedAt | Role = `Customer` or `Agent` |
| **CustomerProfiles** | Id, UserId → Users, FullName, Phone, DateOfBirth, Address, CreatedAt | One profile per customer |
| **Products** | Id, Name, Type, Description, IsActive | Seeded: Savings Account, Credit Card, Personal Loan, Fixed Deposit |
| **Applications** | Id, UserId → Users, ProductId → Products, Amount (decimal 18,2, nullable), Status, Remarks, CreatedAt, UpdatedAt | Status = `Submitted` → `UnderReview` → `Approved` / `Rejected` |
| **KycDocuments** | Id, UserId → Users, DocumentType, FileName, BlobName, Status, CreatedAt | File itself is in Blob Storage; Status = `Pending` / `Verified` / `Rejected` |
| **Notifications** | Id, UserId → Users, Message, IsRead, CreatedAt | Created when an application is approved/rejected |
| **SupportTickets** | Id, UserId → Users (customer), Subject, Status, CreatedAt | Status = `Open` / `Closed` |
| **TicketMessages** | Id, TicketId → SupportTickets, SenderRole, Message, CreatedAt | The conversation on a ticket |

AI results are **not stored** — they are generated when the agent clicks a button.

```
Users ─┬─ 1:1 ─ CustomerProfiles
       ├─ 1:N ─ Applications ─ N:1 ─ Products
       ├─ 1:N ─ KycDocuments
       ├─ 1:N ─ Notifications
       └─ 1:N ─ SupportTickets ─ 1:N ─ TicketMessages
```

## 4. API Endpoints

All routes start with `/api`. Swagger UI at `/swagger` documents them.

### Auth
| Method | Route | Who | Purpose |
|--------|-------|-----|---------|
| POST | `/auth/register` | Anyone | Create customer account |
| POST | `/auth/login` | Anyone | Returns JWT token + role |

### Profile
| Method | Route | Who | Purpose |
|--------|-------|-----|---------|
| GET | `/profile` | Customer | Get my profile |
| POST | `/profile` | Customer | Create or update my profile |

### Products & Applications
| Method | Route | Who | Purpose |
|--------|-------|-----|---------|
| GET | `/products` | Logged in | List products |
| POST | `/applications` | Customer | Apply for a product |
| GET | `/applications/my` | Customer | My applications and their status |
| GET | `/applications` | Agent | All applications |
| PUT | `/applications/{id}/status` | Agent | Set status (UnderReview / Approved / Rejected) + remarks → creates a notification |

### KYC
| Method | Route | Who | Purpose |
|--------|-------|-----|---------|
| POST | `/kyc/upload` | Customer | Upload a file (PDF/JPG/PNG, max 5 MB) to Blob Storage |
| GET | `/kyc/my` | Customer | My uploaded documents |
| PUT | `/kyc/{id}/status` | Agent | Mark Verified / Rejected |

### Notifications
| Method | Route | Who | Purpose |
|--------|-------|-----|---------|
| GET | `/notifications` | Customer | My notifications |
| PUT | `/notifications/{id}/read` | Customer | Mark as read |

### Support Tickets
| Method | Route | Who | Purpose |
|--------|-------|-----|---------|
| POST | `/tickets` | Customer | Raise a ticket |
| GET | `/tickets` | Customer / Agent | Customer sees own; agent sees all |
| GET | `/tickets/{id}` | Owner / Agent | Ticket with messages |
| POST | `/tickets/{id}/messages` | Owner / Agent | Add a reply |

### AI Assistant (Agent only)
| Method | Route | Purpose |
|--------|-------|---------|
| POST | `/ai/tickets/{id}/summary` | Short summary of the ticket conversation |
| POST | `/ai/tickets/{id}/suggest-reply` | Draft reply the agent can edit and send |
| POST | `/ai/tickets/{id}/sentiment` | Positive / Neutral / Negative + short reason |
| POST | `/ai/tickets/{id}/next-actions` | 2–3 recommended next steps |

All four call one `AiService` that sends the ticket messages to Azure OpenAI with a different prompt.

## 5. Security (kept simple but real)

- Passwords hashed with BCrypt; JWT tokens expire after 1 hour.
- `[Authorize(Roles = "...")]` on controllers; customers can only read their **own** data (check `UserId` from the token).
- KYC container is private; only allowed file types and sizes are accepted.
- Secrets (DB connection string, Blob key, OpenAI key) live in **user-secrets** locally / App Service settings in Azure — never in Git.
- CORS allows only the React app's URL.
- The agent always reviews AI suggestions before sending.

## 6. Phased Plan

| Phase | What we build | Done when |
|-------|---------------|-----------|
| **1. Setup** | Create the solution, React app, DbContext, first migration, Swagger | API and React app both run locally |
| **2. Auth & Profile** | Register, login (JWT), profile pages | Customer can register, log in, save profile |
| **3. Products & Applications** | Product list, apply, my applications, agent review page | Customer applies; agent changes status |
| **4. KYC Upload** | Upload to Blob Storage (Azurite locally), list docs, agent verify | File appears in Blob container |
| **5. Notifications** | Notification created on approve/reject, notifications page with unread count | Customer sees approval/rejection message |
| **6. Tickets + AI Assistant** | Tickets, messages, AI panel with 4 buttons | Agent sees summary, reply, sentiment, actions |
| **7. Deploy & Polish** | Deploy API to Azure App Service, React to Azure Static Web Apps, README screenshots | App works on Azure URL |
