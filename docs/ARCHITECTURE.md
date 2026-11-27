# Architecture Proposal

Status: **Proposal — no feature code yet.** This document is the source of truth for structure, schema, and API shape until implementation starts. Update it when decisions change.

## 1. Overview

Two products, one backend, one database, two frontends:

| Part | Users | Purpose |
|------|-------|---------|
| A – Customer Portal | Bank customers | Register, manage profile, apply for products, upload KYC, track status, get notifications |
| B – Agent Assist | Support agents | AI ticket summary, suggested replies, sentiment, next-best actions |

```
 React (customer-portal) ─┐                       ┌─ Azure SQL (EF Core)
                          ├─► ASP.NET Core 8 API ─┼─ Azure Blob Storage (KYC, private)
 React (agent-console) ───┘   (JWT, RBAC)         ├─ Azure OpenAI (Part B)
                                                  ├─ Azure Key Vault (secrets)
                                                  └─ Background worker (notifications, AI jobs)
```

Architecture style: **Clean Architecture modular monolith** — one deployable API, with Domain / Application / Infrastructure layers. Split into services only if load or team size demands it later.

## 2. Folder Structure

```
/
├── CLAUDE.md
├── README.md
├── .gitignore
├── .editorconfig
├── docs/
│   ├── ARCHITECTURE.md            ← this file
│   └── adr/                       ← architecture decision records (0001-*.md)
├── backend/
│   ├── BankingPlatform.sln
│   ├── Directory.Build.props      ← shared: net8.0, nullable, warnings-as-errors
│   ├── src/
│   │   ├── BankingPlatform.Api/               ← controllers, middleware, auth, Program.cs
│   │   │   ├── Controllers/
│   │   │   ├── Middleware/                    ← exception handling, correlation id
│   │   │   └── Extensions/                    ← DI / service registration
│   │   ├── BankingPlatform.Application/       ← use cases, DTOs, validators, interfaces
│   │   │   ├── Customers/
│   │   │   ├── Applications/
│   │   │   ├── Kyc/
│   │   │   ├── Notifications/
│   │   │   ├── Tickets/
│   │   │   └── AgentAssist/                   ← AI orchestration interfaces
│   │   ├── BankingPlatform.Domain/            ← entities, enums, domain events (no deps)
│   │   ├── BankingPlatform.Infrastructure/    ← EF Core, Blob, OpenAI, email, Key Vault
│   │   │   ├── Persistence/                   ← DbContext, configurations, migrations
│   │   │   ├── Storage/                       ← BlobKycStorage
│   │   │   ├── AI/                            ← AzureOpenAiClient, prompt templates
│   │   │   └── Notifications/
│   │   └── BankingPlatform.Worker/            ← hosted service: outbox, notifications, AI jobs
│   └── tests/
│       ├── BankingPlatform.Domain.Tests/
│       ├── BankingPlatform.Application.Tests/
│       └── BankingPlatform.Api.IntegrationTests/  ← WebApplicationFactory + Testcontainers SQL
├── frontend/
│   ├── customer-portal/            ← React + Vite + TypeScript (Part A)
│   │   └── src/{api,features,components,hooks,routes}/
│   └── agent-console/              ← React + Vite + TypeScript (Part B)
│       └── src/{api,features,components,hooks,routes}/
├── infra/
│   └── bicep/                      ← main.bicep + modules (sql, storage, openai, keyvault, appservice)
└── .github/
    └── workflows/                  ← ci-backend.yml, ci-frontend.yml
```

## 3. Database Tables (SQL Server / EF Core)

Conventions: `Id` is `uniqueidentifier` (sequential GUID); all tables have `CreatedAt`, `UpdatedAt` (UTC `datetime2`); `RowVersion` (`rowversion`) for optimistic concurrency on mutable aggregates; soft delete (`IsDeleted`) where audit rules require retention.

### Identity & Customers

| Table | Key columns | Notes |
|-------|-------------|-------|
| **Users** | Id, Email (unique), PasswordHash, PhoneNumber, Role (`Customer`/`Agent`/`Admin`), EmailConfirmed, MfaEnabled, LockoutEnd, FailedLoginCount, LastLoginAt | ASP.NET Core Identity tables can back this; or Entra ID External ID for customers |
| **RefreshTokens** | Id, UserId FK, TokenHash, ExpiresAt, RevokedAt, ReplacedByTokenId, CreatedByIp | Rotation + reuse detection |
| **CustomerProfiles** | Id, UserId FK (unique), FirstName, LastName, DateOfBirth, NationalIdEncrypted, AddressLine1/2, City, State, PostalCode, Country, Occupation, AnnualIncomeBand, RiskRating | PII columns encrypted (Always Encrypted or app-level) |

### Products & Applications

| Table | Key columns | Notes |
|-------|-------------|-------|
| **Products** | Id, Code (unique), Name, Category (`SavingsAccount`/`CurrentAccount`/`CreditCard`/`PersonalLoan`/`FixedDeposit`), Description, EligibilityRulesJson, RequiredDocumentTypesJson, IsActive | Seeded catalog |
| **ProductApplications** | Id, ReferenceNumber (unique, human-readable), CustomerProfileId FK, ProductId FK, Status, RequestedAmount (decimal 18,2, nullable), TermMonths, ApplicationDataJson, SubmittedAt, DecidedAt, DecidedByUserId FK, DecisionReason, RowVersion | Status: `Draft → Submitted → UnderReview → (InfoRequested ↺) → Approved / Rejected / Withdrawn` |
| **ApplicationStatusHistory** | Id, ApplicationId FK, FromStatus, ToStatus, ChangedByUserId FK, Comment, ChangedAt | Append-only; drives the tracking timeline |

### KYC

| Table | Key columns | Notes |
|-------|-------------|-------|
| **KycDocuments** | Id, CustomerProfileId FK, ApplicationId FK (nullable), DocumentType (`Passport`/`NationalId`/`DriverLicense`/`ProofOfAddress`/`IncomeProof`), BlobContainer, BlobName, OriginalFileName, ContentType, FileSizeBytes, Sha256Hash, Status (`Uploaded`/`Scanning`/`Verified`/`Rejected`/`Expired`), MalwareScanResult, VerifiedByUserId FK, VerifiedAt, RejectionReason, ExpiresOn | File bytes never stored in SQL; blob name is a GUID, not the filename |

### Notifications

| Table | Key columns | Notes |
|-------|-------------|-------|
| **Notifications** | Id, UserId FK, Type (`ApplicationApproved`/`ApplicationRejected`/`InfoRequested`/`KycVerified`/…), Title, Body, RelatedEntityType, RelatedEntityId, Channel (`InApp`/`Email`/`Sms`), IsRead, ReadAt, SentAt, DeliveryStatus | In-app feed + delivery tracking |
| **OutboxMessages** | Id, Type, PayloadJson, OccurredAt, ProcessedAt, Attempts, Error | Transactional outbox so status change + notification are atomic |

### Support & Agent Assist (Part B)

| Table | Key columns | Notes |
|-------|-------------|-------|
| **SupportTickets** | Id, TicketNumber (unique), CustomerProfileId FK, AssignedAgentId FK, Subject, Channel (`Web`/`Email`/`Phone`/`Chat`), Priority, Status (`Open`/`Pending`/`Resolved`/`Closed`), Category, RelatedApplicationId FK (nullable), RowVersion | |
| **TicketMessages** | Id, TicketId FK, AuthorUserId FK, AuthorType (`Customer`/`Agent`/`System`), Body, IsInternalNote, CreatedAt | Conversation thread |
| **TicketAiInsights** | Id, TicketId FK, InsightType (`Summary`/`Sentiment`/`SuggestedResponse`/`NextBestAction`), ContentJson, SentimentLabel, SentimentScore, ModelDeployment, PromptVersion, InputTokens, OutputTokens, BasedOnMessageId FK, CreatedAt | Cached per latest message; regenerate when thread changes |
| **AiFeedback** | Id, InsightId FK, AgentUserId FK, Rating (`Helpful`/`NotHelpful`), WasUsed, EditedText, Comment | Quality loop + evaluation dataset |

### Cross-cutting

| Table | Key columns | Notes |
|-------|-------------|-------|
| **AuditLogs** | Id, UserId, Action, EntityType, EntityId, OldValuesJson, NewValuesJson, IpAddress, UserAgent, CorrelationId, Timestamp | Append-only; written via EF `SaveChanges` interceptor; PII masked |

### Relationships (summary)

```
Users 1─1 CustomerProfiles 1─* ProductApplications *─1 Products
                         │            └─1─* ApplicationStatusHistory
                         ├─1─* KycDocuments (*─0..1 ProductApplications)
                         └─1─* SupportTickets 1─* TicketMessages
                                            └─1─* TicketAiInsights 1─* AiFeedback
Users 1─* Notifications ; Users 1─* RefreshTokens
```

## 4. API Endpoints

Base path `/api/v1`. JSON, RFC 7807 `ProblemDetails` for errors, cursor or page/size pagination, `ETag`/`If-Match` on updates backed by `RowVersion`.

### Auth (anonymous unless noted)

| Method | Route | Purpose |
|--------|-------|---------|
| POST | `/auth/register` | Create customer account (sends email confirmation) |
| POST | `/auth/confirm-email` | Confirm email with token |
| POST | `/auth/login` | Returns access token + sets refresh cookie (HttpOnly, Secure, SameSite=Strict) |
| POST | `/auth/mfa/verify` | Second factor (TOTP / OTP) |
| POST | `/auth/refresh` | Rotate refresh token |
| POST | `/auth/logout` | Revoke refresh token *(auth)* |
| POST | `/auth/forgot-password` · `/auth/reset-password` | Password reset flow |

### Customer profile — role `Customer`

| Method | Route | Purpose |
|--------|-------|---------|
| GET | `/me/profile` | Get own profile |
| POST | `/me/profile` | Create profile (one per user) |
| PUT | `/me/profile` | Update profile |

### Products & Applications

| Method | Route | Role | Purpose |
|--------|-------|------|---------|
| GET | `/products` | any | List active products |
| GET | `/products/{id}` | any | Product detail incl. required documents |
| POST | `/applications` | Customer | Create draft application |
| GET | `/applications` | Customer | List own applications (filter by status) |
| GET | `/applications/{id}` | Customer (owner) / Agent | Application detail |
| PUT | `/applications/{id}` | Customer (owner) | Update draft |
| POST | `/applications/{id}/submit` | Customer (owner) | Submit (validates required KYC present) |
| POST | `/applications/{id}/withdraw` | Customer (owner) | Withdraw |
| GET | `/applications/{id}/timeline` | Customer (owner) / Agent | Status history |

### KYC documents

| Method | Route | Role | Purpose |
|--------|-------|------|---------|
| POST | `/kyc/documents` | Customer | Multipart upload (type, optional applicationId); size/type validated, hashed, scanned |
| GET | `/kyc/documents` | Customer | List own documents and statuses |
| GET | `/kyc/documents/{id}/download-url` | Owner / Agent | Short-lived (≤5 min) read-only SAS URL |
| DELETE | `/kyc/documents/{id}` | Customer (owner) | Only while `Uploaded` and not attached to a submitted application |

### Notifications

| Method | Route | Purpose |
|--------|-------|---------|
| GET | `/notifications` | List own (filter `unreadOnly`) |
| GET | `/notifications/unread-count` | Badge count |
| POST | `/notifications/{id}/read` | Mark one read |
| POST | `/notifications/read-all` | Mark all read |
| WS | `/hubs/notifications` | SignalR push for real-time updates |

### Back-office review — role `Agent` / `Admin`

| Method | Route | Purpose |
|--------|-------|---------|
| GET | `/admin/applications` | Review queue (filter status, product, date) |
| POST | `/admin/applications/{id}/start-review` | Move to `UnderReview` |
| POST | `/admin/applications/{id}/request-info` | Ask customer for more info/documents |
| POST | `/admin/applications/{id}/approve` | Approve (triggers notification) |
| POST | `/admin/applications/{id}/reject` | Reject with reason (triggers notification) |
| POST | `/admin/kyc/documents/{id}/verify` · `/reject` | KYC decision |

### Support tickets — Customer and Agent

| Method | Route | Role | Purpose |
|--------|-------|------|---------|
| POST | `/tickets` | Customer | Open ticket |
| GET | `/tickets` | Customer (own) / Agent (queue) | List |
| GET | `/tickets/{id}` | Owner / Agent | Detail with messages (internal notes hidden from customer) |
| POST | `/tickets/{id}/messages` | Owner / Agent | Add message or internal note |
| PATCH | `/tickets/{id}` | Agent | Assign, priority, status, category |

### Agent Assist (AI) — role `Agent`

| Method | Route | Purpose |
|--------|-------|---------|
| POST | `/agent-assist/tickets/{id}/summary` | Generate/refresh summary |
| POST | `/agent-assist/tickets/{id}/sentiment` | Sentiment label + score + key drivers |
| POST | `/agent-assist/tickets/{id}/suggested-responses` | 1–3 draft replies (tone param) |
| POST | `/agent-assist/tickets/{id}/next-best-actions` | Ranked actions with rationale |
| GET | `/agent-assist/tickets/{id}/insights` | Latest cached insights of all types |
| POST | `/agent-assist/insights/{insightId}/feedback` | Helpful / not helpful, used, edits |

AI endpoints: return cached insight if the thread hasn't changed; rate-limited per agent; PII redacted before prompting; outputs validated against JSON schema; AI never auto-sends to customers — an agent always reviews.

### Ops

| Method | Route | Purpose |
|--------|-------|---------|
| GET | `/health/live` · `/health/ready` | Liveness / readiness (SQL, Blob, OpenAI) |

## 5. Security Baseline (banking-grade)

- **Auth**: short-lived JWT access tokens (≤15 min) + rotating refresh tokens; MFA for customers, required for agents; account lockout. Agents ideally via Entra ID SSO.
- **Authorization**: role policies + resource-ownership checks in the Application layer (never trust IDs from the client).
- **Data protection**: TLS everywhere, HSTS; TDE on SQL; PII columns encrypted; secrets only in Key Vault via Managed Identity — no connection strings with passwords.
- **KYC files**: private container, no public access; allow-list MIME + magic-byte check; max size; Defender for Storage malware scan before `Verified`; SAS URLs short-lived and read-only; lifecycle/retention policy.
- **API hardening**: rate limiting, input validation (FluentValidation), CORS allow-list, security headers, anti-forgery for cookie flows, no stack traces in responses.
- **Logging**: structured (Serilog → Application Insights), correlation IDs, PII masked, audit trail for every state change.
- **AI safety**: PII redaction before prompts, Azure OpenAI content filters, prompt-injection-resistant templates (ticket text treated as data), human-in-the-loop, token/cost logging.
- **Compliance hooks**: data retention, right-to-erasure workflow, audit export.

## 6. Phased Plan

| Phase | Scope | Exit criteria |
|-------|-------|---------------|
| **0 – Foundation** | Solution + project skeletons, Directory.Build.props, EF Core DbContext + first migration, Serilog, ProblemDetails, health checks, Vite React apps, CI workflows, local dev (SQL in Docker, Azurite) | `dotnet build` / `dotnet test` / `npm run build` green in CI; API & both UIs run locally |
| **1 – Identity & Profiles** | Register, confirm email, login, refresh, logout, MFA, lockout, roles; customer profile CRUD; audit interceptor | Integration tests for auth flows; profile owned-access enforced |
| **2 – Products & Applications** | Product catalog seed, application draft/submit/withdraw, status state machine, status history, customer tracking UI | State transitions unit-tested; invalid transitions rejected |
| **3 – KYC Upload** | Blob storage (Azurite locally), upload validation, hashing, malware-scan status, SAS download, document UI | Files never public; upload limits enforced; tests against Azurite |
| **4 – Review & Notifications** | Back-office review endpoints, approve/reject/request-info, outbox + worker, in-app notifications, SignalR, email | Approve/reject produces exactly one notification; outbox retry tested |
| **5 – Tickets** | Ticket CRUD, messages, internal notes, agent-console queue UI | Customers cannot see internal notes |
| **6 – Agent Assist (AI)** | Azure OpenAI client, prompt templates (versioned), summary, sentiment, suggested replies, NBA, caching, feedback, PII redaction | Golden-set evaluation for each feature; schema-validated outputs; cost logged |
| **7 – Hardening & Deploy** | Bicep infra, Key Vault + Managed Identity, App Service/Container Apps, Static Web Apps, pen-test checklist (OWASP ASVS L2), load test, runbooks | Deployed to staging via pipeline; security checklist signed off |

## 7. Open Decisions

1. Customer identity: self-hosted ASP.NET Core Identity vs Entra External ID (recommend External ID for production MFA/compliance; Identity is simpler to start).
2. One React app with role-based routing vs two apps (proposal: two, to keep agent tooling off the public customer bundle).
3. AI execution: synchronous API calls vs queued background jobs (start synchronous with timeouts; move to worker if latency > ~5 s).
4. Hosting: App Service vs Azure Container Apps.
