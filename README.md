# Secure Banking Platform

A secure banking customer web app with an AI assistant for support agents — Project 3 of the WM Joiners pre-joining assessment.

> **Status:** All features from the brief are built and tested (35 automated tests). The design is in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md). Deployment to Azure is optional and not done yet.

## Features

**Part A – Customer Portal**
- Register and create a customer profile
- Apply for banking products (accounts, cards, loans, deposits)
- Upload KYC documents securely
- Track application status (status badges and the reviewer's remarks)
- Receive approval / rejection notifications (in-app)

**Part B – Agent Assist (AI)**
- Ticket summarization
- Suggested response generation
- Sentiment analysis
- Next-best-action recommendations

**Admin**
- Approve or reject applications and verify KYC documents
- Create agent accounts
- Separate from agents (separation of duties)

## Screenshots

**Customer**

| Login | Register |
|---|---|
| ![Login](docs/screenshots/01-login.jpg) | ![Register](docs/screenshots/02-register.jpg) |

| Dashboard | Profile |
|---|---|
| ![Dashboard](docs/screenshots/03-customer-dashboard.jpg) | ![Profile](docs/screenshots/04-customer-profile.jpg) |

| Products | Apply for a product |
|---|---|
| ![Products](docs/screenshots/05-customer-products.jpg) | ![Apply](docs/screenshots/06-customer-apply.jpg) |

| My applications | KYC documents |
|---|---|
| ![My applications](docs/screenshots/07-customer-applications.jpg) | ![KYC documents](docs/screenshots/08-customer-kyc.jpg) |

| Notifications | Support tickets |
|---|---|
| ![Notifications](docs/screenshots/09-customer-notifications.jpg) | ![Support tickets](docs/screenshots/10-customer-tickets.jpg) |

**Support ticket chat (customer view)**

![Ticket chat](docs/screenshots/11-customer-ticket-chat.jpg)

**Support agent**

| Ticket queue | Ticket page with the AI Assistant panel |
|---|---|
| ![Ticket queue](docs/screenshots/12-agent-ticket-queue.jpg) | ![Agent ticket page](docs/screenshots/13-agent-ticket-ai-panel.jpg) |

**Admin**

| Applications | Application detail and decision |
|---|---|
| ![Applications](docs/screenshots/14-admin-applications.jpg) | ![Application detail](docs/screenshots/15-admin-application-detail.jpg) |

![KYC review](docs/screenshots/16-admin-kyc-review.jpg)

## Tech Stack

| Layer | Technology |
|-------|------------|
| API | ASP.NET Core 10 Web API (.NET 10 LTS) |
| Data | SQL Server, Entity Framework Core 10 |
| Frontend | React, Vite, React Router, axios |
| Auth | JWT + BCrypt password hashing |
| File storage | Azure Blob Storage (KYC documents) |
| AI | Azure OpenAI |

## Repository Layout

```
backend/BankingApp.Api     Web API: Controllers → Services → Data (EF Core)
backend/BankingApp.Tests   xUnit tests
frontend/banking-ui        React app (customer, agent and admin pages)
docs/                      Architecture and plan
```

## Getting Started

### Prerequisites
- .NET 10 SDK
- Node.js 20+
- SQL Server 2022 Express (instance `localhost\SQLEXPRESS`): `winget install --id Microsoft.SQLServer.2022.Express --exact`
- Optional: SQL Server Management Studio, to browse the data
- Azurite for local Blob Storage (downloaded automatically by `npx` the first time)

### 0. Set the local secrets (once per computer)
Secrets are kept in .NET **user-secrets** (stored in your Windows profile, never in Git):
```powershell
dotnet user-secrets set "Jwt:Key" "<at least 32 random characters>" --project backend/BankingApp.Api
dotnet user-secrets set "AdminSeed:Password" "<admin password: 8+ chars, a letter and a number>" --project backend/BankingApp.Api
```
On first start the API creates the admin account **admin@securebank.local** with that password.
To see the values later: `dotnet user-secrets list --project backend/BankingApp.Api`.

### AI assistant (Azure OpenAI)
Needed only for the four AI buttons; the rest of the app works without it. Deploy a chat model
(e.g. `gpt-5-mini`) in an Azure OpenAI resource, then run these in your own terminal:
```powershell
dotnet user-secrets set "AzureOpenAI:Endpoint" "https://YOUR-RESOURCE.openai.azure.com/" --project backend/BankingApp.Api
dotnet user-secrets set "AzureOpenAI:ApiKey" "YOUR-KEY" --project backend/BankingApp.Api
dotnet user-secrets set "AzureOpenAI:Deployment" "gpt-5-mini" --project backend/BankingApp.Api
```
Restart the API afterwards. Never put the key in a file in this project.

### 1. Create the database
```powershell
dotnet tool restore
dotnet ef database update --project backend/BankingApp.Api
```
This creates the `BankingAppDb` database on SQL Server Express with all tables and the four starting products.
The connection string is in `backend/BankingApp.Api/appsettings.Development.json`.

### 2. Start Azurite (local Blob Storage for KYC files)
```powershell
npx.cmd --yes --package azurite@3.33.0 azurite-blob --location .azurite --skipApiVersionCheck --blobHost 127.0.0.1 --blobPort 10000
```
Run it from the project folder and leave it open. Uploaded files are kept in `.azurite/` (not in Git).

### 3. Run the API
```powershell
dotnet run --project backend/BankingApp.Api --launch-profile http
```
API: http://localhost:5155 — Swagger: http://localhost:5155/swagger

### 4. Run the React app
```powershell
cd frontend/banking-ui
npm install
npm run dev
```
App: http://localhost:5173

By default KYC files go to the local Azurite emulator. To use a real Azure storage account instead, save its
connection string with `dotnet user-secrets set "BlobStorage:ConnectionString" "<connection string>" --project backend/BankingApp.Api`.

## Try it

1. Log in as **admin@securebank.local** with the password you set in step 0.
2. **Agents → Create agent** to add a support agent.
3. Log out, **Register** as a customer, complete your **Profile**, upload a document under **KYC Documents**, and apply for a product.
4. Log in as admin again: **KYC Review** (verify or reject) and **Applications** (approve or reject). The customer sees a notification for each decision.
5. As the customer, open **Support → New ticket**. Log in as the agent, open the ticket from the **Ticket Queue**, and use the four **AI Assistant** buttons (needs the Azure OpenAI settings above).

### Tests
```powershell
dotnet test backend/BankingApp.sln
```

## Roadmap

1. Setup — solution, React app, database ✅
2. Auth & profile ✅
3. Products & applications ✅
4. KYC upload ✅
5. Notifications ✅
6. Support tickets + AI assistant ✅
7. Deploy to Azure (optional; not required by the brief, not done yet)

Details in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md#7-phased-plan).
