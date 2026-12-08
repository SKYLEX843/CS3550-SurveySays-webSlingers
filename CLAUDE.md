# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project
Survey Says is an ASP.NET Core MVC app (.NET 10, C#, Razor) for CS 3550 Web Software Development I at the University of Utah, built by two students (team "Web Slingers"). It grows assignment by assignment (A1–A10); `README.md` is the graded write-up and documents each assignment's features, files, testing, and known limitations. When a feature changes, the README usually needs updating too (add to the assignment's section, "Current Pages", "Project Structure", "Testing Accounts" as relevant).

Every source file starts with the two authors' names as a comment header:

```csharp
// Daniel Endara Guarderas
// Prameswara Wardhana
```

New code is commonly annotated with `// NEW (A<n>): ...` comments explaining what was added and why; follow that style.

## Conventions (rules, not suggestions)

- MVC: controllers stay thin; logic goes in `Service/`. Views receive **view models**, never EF entities.
- Every POST uses anti-forgery tokens and Post/Redirect/Get. Validate on the server; never trust the browser or JS.
- Every new controller or API action has an explicit `[Authorize]`/role attribute. Filter data by the current user's ID.
- JSON APIs live under `api/v1/...`, return `ControllerBase` JSON, never user IDs or raw private answers, and respect `MinimumGroupSize` (5) whenever they aggregate survey data.
- Model changes require an EF migration with a descriptive name, one migration per change. Never edit an applied migration.
- Use the `light-dark()` CSS variables from `site.css`; no hard-coded colors. Page styles use CSS isolation.
- No secrets, keys or passwords in code, config files in git, or logs.

## Accessibility (graded)

- Every input has a `<label>`; one `<h1>` per page, headings in order; semantic HTML before ARIA.
- Fully keyboard-operable with visible focus. Never rely on color alone.
- Dynamic JS updates announce through `aria-live`; move focus deliberately after actions.
- Charts and visuals get a text alternative or a data table.
- Text must keep sufficient contrast in both light and dark mode.

## How to work with me (A10 AI-assist rules)

- **Plan first.** For any non-trivial feature, propose a plan (tables, routes, view models, JS) and wait for approval. Save approved plans in `docs/A10-plan.md`.
- **Small steps.** One layer at a time (model/migration → service → controller/views → API → JS → accessibility). Stop after each step so I can run and review it.
- **Explain as you go.** After each step, summarize what each new file/method does in plain language so I can explain it to a TA. Keep code simple; no clever abstractions or new NuGet/npm packages without asking.
- **Don't run these yourself:** `dotnet ef migrations add`, `dotnet ef database update`, anything touching the production server, `git push`, or deploys. Tell me the command and I will run it.
- **Never edit** applied migrations, `RegisterInitialSchema.sql`, or `appsettings.Production.json`.
- **Log the AI process** in `docs/A10-ai-log.md`: notable prompts, anything I rejected or you got wrong, and how I verified it (what I ran, what I saw).
- If a request conflicts with these rules, say so instead of silently working around them.


## Commands

All commands run from `SurveySays/` (the project dir; the solution is at repo root).

```bash
dotnet build
dotnet run                     # http://localhost:5113 (https profile: https://localhost:7152)
dotnet publish SurveySays/SurveySays.csproj -c Release   # from repo root
dotnet ef migrations add <DescriptiveName>              # new migration with a model change
```

There is no test project. Verification is manual using the seeded accounts (all passwords `xyzzy123`): `admin@surveysays.org` (admin), `jim@`/`jess@surveysays.org` (user), `rando@rando.com` (authenticated but **no role**), `sample01`–`sample13@surveysays.org` (user). Swagger UI is at `/swagger/index.html` in Development only.

Required User Secrets (startup throws if the Google values are missing):

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=SurveySays;Username=postgres;Password=..."
dotnet user-secrets set "Authentication:Google:ClientId" "..."
dotnet user-secrets set "Authentication:Google:ClientSecret" "..."
dotnet user-secrets set "Groq:ApiKey" "..."
dotnet user-secrets set "Groq:Model" "..."
```

In production these live in `appsettings.Production.json` on each student's EC2 server (never committed). `publish/` and `SurveySays/publish/` are build output, not source.

## Architecture

**Startup** (`Program.cs`): MVC + Razor Pages (Razor Pages only for the scaffolded Identity UI in `Areas/Identity/`), EF Core with Npgsql, Identity with roles, Google auth, forwarded headers (trusts all proxies — Nginx in prod, Codespaces in dev), Groq typed `HttpClient`, `IMemoryCache`, scoped `OrderingGameService`. Before serving, `DbInitializerAndSeeder.SeedAsync` runs.

**Database / migrations**: `DbInitializerAndSeeder` calls `MigrateAsync()` then idempotently seeds roles, the fixed users, and the questions/categories/responses from `SeedData/seed-responses.json` (seeding is per-question so new seed questions are added to existing DBs). It is safe on every startup. The admin dashboard's "Reset database" does `EnsureDeletedAsync` + reseed. Migrations: `InitialSchema` (everything through A7) and `AddOrderingGame`. `Migrations/OneTimeSetup/RegisterInitialSchema.sql` is only for a pre-A8 database created with `EnsureCreated` — run once, never on an empty DB or per deploy. Back up the DB before deploying a release with a new migration.

**Roles** (`Data/RoleNames.cs`): `admin` and `user`. New local and Google accounts are auto-assigned `user`. Authentication alone does not grant `user` (Rando demonstrates this). Authorization and ownership are enforced server-side in controllers (`[Authorize(Roles = ...)]`, plus queries filtered by the current user's ID); hidden links are never the security boundary.

**Domain model** (`Models/DbModels/`, DbSets in `Data/ApplicationDbContext.cs`):
- `Demographic` — one per user (unique `UserId`).
- `Question` — proposed by users, moved through a status workflow, approved by admins. `IsOrderingGameActive` has a partial unique index so at most one question is the active game.
- `Response` — one per (user, question); enforced in UI, in the controller GET/POST, and by unique index.
- `CanonicalCategory` (unique per question+name) and `ResponseCategoryAssignment` (unique per response; delete of a category with assignments is `Restrict`). "A response may only be assigned to a category of the same question" is not a FK — it's checked in code at approval.
- `GameAttempt` — one Ordering Game attempt per user per question; uses a PostgreSQL `integer[]` column.
- `GroceryItem` is a leftover class exercise.

**AI categorization flow (A7)** — `CategorizationController` → `GroqCategorizationService` (`IAiCategorizationService`, OpenAI-compatible chat completions, JSON mode) → `CategorizationProposalBuilder` validates the reply → proposal stored in `IMemoryCache` under `categorization:{guid}` for 20 min, tied to the admin who created it → Approve page → `Accept` revalidates everything against the DB and saves in one `SaveChanges`. The AI output is treated as untrusted input (unknown IDs dropped, duplicates kept once, names trimmed/length-checked/matched case-insensitively). The service returns result objects (`AiCategorizationResult.Failure`) rather than throwing for expected errors (bad key, 429, timeout, truncation, bad JSON). Groq settings are in `Service/GroqOptions.cs` (`MaxResponsesPerRequest` default 40).

**Ordering Game (A8)** — admin activates one approved question (`OrderingGameAdminController`); users rank its top 5 categories once (`OrderingGameController`); `OrderingGameService` computes top categories, validates submissions, scores, and shuffles the board; leaderboard sums scores.

**Demographic Insights (A9)** — `DemographicInsightsController` serves the admin dashboard page; `DemographicExplorerApiController` (`ControllerBase`, `[Route("api/v1/demographic-explorer")]`, admin-only) serves read-only JSON (`/questions`, `/demographics`, `/question-answers`) returning `{ labels, counts, suppressed, message }`. Groups smaller than a single `MinimumGroupSize` constant (5) are suppressed; the API never returns user IDs or raw answers. `wwwroot/js/demographic-insights.js` uses Fetch + Chart.js (served locally) to update charts without reload.

**Front end**: Bootstrap + `wwwroot/css/site.css`, which implements site-wide light/dark mode via `color-scheme: light dark` and `light-dark()` CSS custom properties (also overriding Bootstrap `--bs-*` variables) — use those variables rather than hard-coded colors. Page-specific styles use ASP.NET Core CSS isolation (`View.cshtml.css` next to the view). Page JavaScript lives in `wwwroot/js/` (one file per feature) and is written with accessibility in mind (`aria-live`, `aria-sort`).

**Encyclopedia**: `EncyclopediaController` + `Views/Encyclopedia/` holds the team's teaching articles (one per assignment topic) and the Spin and Spell static layout pages. Adding an article means a new action, a view, a nav/index link, and a README entry.

**Deployment**: each student deploys separately to their own AWS EC2 (Ubuntu, Nginx → Kestrel, systemd service `surveysays`, Let's Encrypt): publish Release, rsync to the server preserving production config, `sudo systemctl restart surveysays`, check `journalctl -u surveysays`.
