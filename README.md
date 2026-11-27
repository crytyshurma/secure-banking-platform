# Secure Banking Platform

A secure banking customer web app with an AI assistant for support agents.

> **Status:** Planning. No feature code yet — see [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for the proposed design and phased plan.

## Features

**Part A – Customer Portal**
- Register and create a customer profile
- Apply for banking products (accounts, cards, loans, deposits)
- Upload KYC documents securely
- Track application status with a full timeline
- Receive approval / rejection notifications (in-app, email)

**Part B – Agent Assist (AI)**
- Ticket summarization
- Suggested response generation
- Sentiment analysis
- Next-best-action recommendations

## Tech Stack

| Layer | Technology |
|-------|------------|
| API | ASP.NET Core 8 Web API |
| Data | SQL Server, Entity Framework Core 8 |
| Frontend | React, TypeScript, Vite |
| File storage | Azure Blob Storage (KYC documents) |
| AI | Azure OpenAI |
| Secrets / Ops | Azure Key Vault, Application Insights |

## Repository Layout

```
backend/    ASP.NET Core solution (Api, Application, Domain, Infrastructure, Worker, tests)
frontend/   customer-portal and agent-console React apps
infra/      Bicep templates for Azure resources
docs/       Architecture and decision records
```

## Getting Started

Prerequisites (once implementation begins):
- .NET 8 SDK
- Node.js 20+
- Docker (SQL Server and Azurite for local development)

Setup instructions will be added in Phase 0.

## Roadmap

0. Foundation — solution skeleton, CI, local dev environment
1. Identity & customer profiles
2. Products & applications
3. KYC document upload
4. Back-office review & notifications
5. Support tickets
6. Agent Assist AI features
7. Hardening & Azure deployment

Details in [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md#6-phased-plan).
