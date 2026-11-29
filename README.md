# Secure Banking Platform

A secure banking customer web app with an AI assistant for support agents — Project 3 of the WM Joiners pre-joining assessment.

> **Status:** Planning. No feature code yet — see [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for the proposed design and phased plan.

## Features

**Part A – Customer Portal**
- Register and create a customer profile
- Apply for banking products (accounts, cards, loans, deposits)
- Upload KYC documents securely
- Track application status with a full timeline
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

## Tech Stack

| Layer | Technology |
|-------|------------|
| API | ASP.NET Core 8 Web API |
| Data | SQL Server, Entity Framework Core 8 |
| Frontend | React, Vite, React Router, axios |
| Auth | JWT + BCrypt password hashing |
| File storage | Azure Blob Storage (KYC documents) |
| AI | Azure OpenAI |
| Hosting | Azure App Service (API), Azure Static Web Apps (UI) |

## Repository Layout

```
backend/BankingApp.Api     Web API: Controllers → Services → Data (EF Core)
backend/BankingApp.Tests   xUnit tests
frontend/banking-ui        React app (customer, agent and admin pages)
docs/                      Architecture and plan
```

## Getting Started

### Prerequisites
- .NET 8 SDK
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
App: http://localhost:5173. The start page shows whether it can reach the API.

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
7. Deploy to Azure

Details in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md#7-phased-plan).
