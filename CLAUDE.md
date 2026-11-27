# CLAUDE.md

Guidance for Claude Code working in this repository.

## Project

Secure banking platform with two parts:
- **Part A – Customer Portal**: registration/profiles, product applications, KYC upload, status tracking, approval/rejection notifications.
- **Part B – Agent Assist**: AI ticket summarization, suggested responses, sentiment analysis, next-best actions for support agents.

Full design (folder layout, tables, endpoints, phases): `docs/ARCHITECTURE.md`. Read it before starting any feature, and update it in the same change when a design decision changes.

## Current status

Phase 0 not started — repository contains docs only. Implement phases in order (see `docs/ARCHITECTURE.md` §6); don't jump ahead.

## Stack

- Backend: ASP.NET Core 8 Web API (C# 12, `net8.0`), EF Core 8 + SQL Server, Clean Architecture (`Api` → `Application` → `Domain`; `Infrastructure` implements `Application` interfaces).
- Frontend: React + TypeScript + Vite — `frontend/customer-portal` and `frontend/agent-console`.
- Azure: Blob Storage (KYC), Azure OpenAI (Part B), Key Vault, App Insights. Local dev uses SQL Server in Docker and Azurite.

## Commands (once Phase 0 exists)

```bash
# backend
dotnet build backend/BankingPlatform.sln
dotnet test  backend/BankingPlatform.sln
dotnet run --project backend/src/BankingPlatform.Api
dotnet ef migrations add <Name> -p backend/src/BankingPlatform.Infrastructure -s backend/src/BankingPlatform.Api

# frontend (run inside each app folder)
npm install
npm run dev
npm run build
npm test
```

## Architecture rules

- `Domain` has no project or package dependencies beyond the BCL.
- Controllers stay thin: validate → call an Application handler → map result. No EF Core in controllers.
- Every endpoint that touches customer data enforces **resource ownership** in the Application layer, not just role checks.
- Status changes go through the application state machine and write `ApplicationStatusHistory` + an `OutboxMessages` row in the same transaction.
- Money is `decimal(18,2)`; timestamps are UTC `DateTime`/`datetime2`; IDs are GUIDs.
- API errors use `ProblemDetails`; routes live under `/api/v1`.

## Security rules (non-negotiable)

- Never commit secrets, connection strings with passwords, or real customer data. Use user-secrets locally and Key Vault in Azure.
- Never log PII (names, national IDs, DOB, document contents, tokens). Mask in logs and audit records.
- KYC blobs are private; access only through short-lived read-only SAS URLs issued by the API. Validate file type by magic bytes, not extension.
- Treat ticket and customer text as untrusted data in AI prompts; redact PII before sending to Azure OpenAI; never auto-send AI output to customers.
- Parameterized queries only (EF Core / LINQ); no string-concatenated SQL.

## Conventions

- C#: file-scoped namespaces, `nullable enable`, async all the way with `CancellationToken`, FluentValidation for request DTOs.
- Tests: xUnit + FluentAssertions; integration tests via `WebApplicationFactory` and Testcontainers. New behavior ships with tests.
- TypeScript: strict mode; API calls go through each app's `src/api` layer; no tokens in `localStorage`.
- Commits: small, imperative subject line (e.g. `Add application submit endpoint`).
