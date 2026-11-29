# Architecture

Project 3 of the WM Joiners pre-joining assessment. The goal is a **simple, easy-to-explain** full-stack app: .NET Core backend, React frontend, Azure services. We pick the plain option whenever there's a choice, and build **only what the problem statement asks for** (see §8).

## 1. Overview

```
React app  ──►  ASP.NET Core 8 Web API  ──►  SQL Server (EF Core)
 (customer,           │
  agent and           ├──►  Azure Blob Storage   (KYC files)
  admin pages)        └──►  Azure OpenAI         (AI assistant)
```

- **One** backend project and **one** React app.
- Every user has one role. The React app shows different pages based on the role.
- Login uses a JWT token. Passwords are hashed with BCrypt.

### Roles

| Role | How the account is created | Can do |
|------|----------------------------|--------|
| **Customer** | Registers on the website | Profile, apply for products, upload KYC, track status, notifications, raise tickets |
| **Agent** | Created by an Admin | Handle support tickets, use the AI assistant |
| **Admin** | One admin is seeded when the app first starts (email/password from config, not hard-coded) | Approve/reject applications, verify KYC, create agent accounts |

Splitting Agent and Admin follows **separation of duties**: the person talking to a customer is not the person approving their application.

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
│   │   ├── Controllers/     ← one controller per feature (Auth, Profile, Products, Applications, Kyc, Notifications, Tickets, Ai, Admin)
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
            │   ├── agent/     ← Tickets, TicketDetail (with AI panel)
            │   └── admin/     ← Applications review, KYC review, Agents
            ├── components/  ← shared UI (Navbar, StatusBadge, ...)
            └── App.jsx      ← routes
```

Request flow: **Controller → Service → AppDbContext**. Controllers only receive the request and return the response; services hold the logic.

## 3. Database Tables

8 tables. Every table has `Id` (int, identity) and `CreatedAt`.

| Table | Columns | Notes |
|-------|---------|-------|
| **Users** | Id, Email (unique), PasswordHash, Role, FullName (nullable), CreatedAt | Role = `Customer`, `Agent` or `Admin`. FullName is for staff (shown in ticket chats, e.g. "Neha · SecureBank Support"); customers' names live in CustomerProfiles |
| **CustomerProfiles** | Id, UserId → Users, FullName, Phone, DateOfBirth, Address, CreatedAt | One profile per customer |
| **Products** | Id, Name, Type, Description | Fixed list, seeded: Savings Account, Credit Card, Personal Loan, Fixed Deposit |
| **Applications** | Id, UserId → Users, ProductId → Products, Amount (decimal 18,2, nullable), Status, Remarks, CreatedAt, UpdatedAt | Status = `Submitted` → `UnderReview` → `Approved` / `Rejected` |
| **KycDocuments** | Id, UserId → Users, DocumentType, FileName, BlobName, Status, Remarks, CreatedAt | File itself is in Blob Storage; Status = `Pending` / `Verified` / `Rejected`; Remarks = rejection reason shown to the customer |
| **Notifications** | Id, UserId → Users, Message, IsRead, CreatedAt | Created on every application status change (submitted, under review, approved, rejected) and when a KYC document is verified or rejected |
| **SupportTickets** | Id, UserId → Users (customer), Subject, CreatedAt | A customer's question; agents reply in TicketMessages |
| **TicketMessages** | Id, TicketId → SupportTickets, SenderUserId → Users, SenderRole, Message, CreatedAt | The conversation on a ticket. SenderUserId gives the agent's name; SenderRole decides the chat side |

AI results are **not stored** — they are generated when the agent clicks a button.

**Reference numbers:** applications and tickets show a friendly number in the UI, made from the `Id` — `SB-APP-{Id}` padded to 5 digits (e.g. `SB-APP-00012`) and `TCK-{Id}` padded to 4 (e.g. `TCK-0012`). It is formatted in the DTO, so no extra column is needed.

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
| GET | `/products` | Customer | List products |
| POST | `/applications` | Customer | Apply for a product |
| GET | `/applications/my` | Customer | My applications and their status |
| GET | `/applications` | Admin | All applications (filter by status) |
| GET | `/applications/{id}` | Owner / Admin | One application; for admins it also includes the customer's profile and KYC documents (Application detail page) |
| PUT | `/applications/{id}/status` | Admin | Set status (UnderReview / Approved / Rejected) + remarks → creates a notification |

### KYC
| Method | Route | Who | Purpose |
|--------|-------|-----|---------|
| POST | `/kyc/upload` | Customer | Upload a file (PDF/JPG/PNG, max 5 MB) to Blob Storage |
| GET | `/kyc/my` | Customer | My uploaded documents |
| GET | `/kyc` | Admin | All documents (filter by customer or status) |
| GET | `/kyc/{id}/view` | Owner / Admin | Short-lived (5 min) read-only link to the file |
| PUT | `/kyc/{id}/status` | Admin | Mark Verified / Rejected (reason required when rejecting) → creates a notification |

### Notifications
| Method | Route | Who | Purpose |
|--------|-------|-----|---------|
| GET | `/notifications` | Customer | My notifications (newest first) |
| PUT | `/notifications/read-all` | Customer | Mark all as read (called when the Notifications page opens) |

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

All four call one `AiService`, which sends the same ticket details to Azure OpenAI (v1 chat completions API) with different instructions.

- **What the model receives:** the subject, the conversation, the customer's first name, and the status and remarks of their applications and KYC documents. It does **not** receive email, phone, address or date of birth. Text typed into messages is sent as written.
- **Safety:** ticket text is wrapped in `<ticket>` tags and the model is told to treat it as data, not instructions. Output is only shown to the agent.
- **Settings:** `AzureOpenAI:Endpoint`, `AzureOpenAI:ApiKey`, `AzureOpenAI:Deployment`. Without them the buttons show "AI is not configured".

### Admin (Admin only)
| Method | Route | Purpose |
|--------|-------|---------|
| GET | `/admin/agents` | List agent accounts |
| POST | `/admin/agents` | Create an agent account (full name, email, temporary password) |

## 5. UI Designs

Mockups for every screen are in `docs/ui/`, named by screen number (e.g. `07-customer-my-applications.png`). `00-component-sheet-*.png` defines the colours, fonts, spacing, buttons, badges, tables, toasts and dialogs — build these as shared components first, then the pages.

Small differences to apply when coding (the design is otherwise followed as-is):
- **Agent name:** the Create agent form also needs a **Full name** field (stored in `Users.FullName`). Show it on the Agents page.
- **Left out to stay within the problem statement:** admin Products pages (16, 16b — removed), agent Activate/Deactivate buttons and Status column (17), ticket Open/Closed tabs and Close ticket button (12, 13), and the search boxes (12, 14).
- **Ticket reply hint:** use "Replies appear in the customer's ticket." There is no email sending.
- **Navbar:** menu items must not wrap onto two lines.
- **Dashboard:** show the email in the welcome line until the profile is filled in.
- Dashboard counts and the bell's unread count are calculated in React from data already loaded, so they need no extra endpoints.

## 6. Security (kept simple but real)

- Passwords hashed with BCrypt; JWT tokens expire after 1 hour. The React app keeps the token in `sessionStorage` (cleared when the tab closes) and logs out automatically when the API rejects it.
- Login gives the same error for an unknown email and a wrong password, so attackers can't discover which emails are registered.
- `[Authorize(Roles = "...")]` on controllers; customers can only read their **own** data (check `UserId` from the token).
- Three roles with separation of duties: agents can't approve applications; only admins can.
- Public registration always creates a `Customer` — the role is never taken from the request. Agents are created only by an Admin.
- The first Admin's password comes from user-secrets / App Service settings, never from code.
- KYC container is private; only allowed file types and sizes are accepted.
- Secrets (DB connection string, Blob key, OpenAI key) live in **user-secrets** locally / App Service settings in Azure — never in Git.
- CORS allows only the React app's URL.
- The agent always reviews AI suggestions before sending.

## 7. Phased Plan

| Phase | What we build | Done when |
|-------|---------------|-----------|
| **1. Setup** ✅ | Create the solution, React app, DbContext, first migration, Swagger | API and React app both run locally |
| **2. Auth & Profile** ✅ | Register, login (JWT), roles, seeded Admin, admin creates agents, profile pages | Customer registers and saves profile; Admin logs in and creates an Agent |
| **3. Products & Applications** ✅ | Product list, apply, my applications, admin review list + detail page | Customer applies; Admin changes status |
| **4. KYC Upload** ✅ | Upload to Blob Storage (Azurite locally), list docs, admin views and verifies | File appears in Blob container; Admin can view and verify it |
| **5. Notifications** ✅ | Notification created on each status change, notifications page, unread count on the bell | Customer sees approval/rejection message |
| **6. Tickets + AI Assistant** ✅ | Tickets, messages, AI panel with 4 buttons | Agent sees summary, reply, sentiment, actions |
| **7. Deploy & Polish** | Deploy API to Azure App Service, React to Azure Static Web Apps, README screenshots | App works on Azure URL |

## 8. Scope check (problem statement → what we build)

| Problem statement | Built as |
|---|---|
| Register and create profiles | Register, Login, Profile |
| Apply for banking products | Products list + Apply form (4 fixed products) |
| Upload KYC documents | KYC upload to Blob Storage; admin views and verifies |
| Track application status | My Applications table with status badges |
| Receive approval/rejection notifications | Notification on each status change; bell + Notifications page |
| Ticket summarization, suggested response, sentiment, next-best actions | Tickets + chat, AI panel with 4 buttons for agents |
| Who approves / who answers tickets | Admin (creates agents, reviews applications/KYC) and Agent (answers tickets) |

Not built on purpose: product management, user activate/deactivate, ticket open/close, search, email/SMS, password reset.
