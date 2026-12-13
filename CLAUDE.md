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
- Every POST uses anti-forgery protection. MVC form submissions use Post/Redirect/Get after successful processing, while JSON API requests return appropriate HTTP status codes and JSON responses. Validate on the server; never trust the browser or JS.
- Every new controller or API action has an explicit `[Authorize]`/role attribute. Filter user-owned data by the current user's ID.
- JSON APIs live under `api/v1/...`, return `ControllerBase` JSON, never user IDs or raw private answers, and respect `PrivacyRules.MinimumGroupSize` (5) whenever they aggregate survey data.
- Model changes require an EF migration with a descriptive name, one migration per change. Never edit an applied migration.
- Use the `light-dark()` CSS variables from `site.css`; no hard-coded colors. Page styles use CSS isolation.
- No secrets, keys or passwords in code, config files in git, or logs.

## Accessibility (graded)

- Every input has a `<label>`; one `<h1>` per page, headings in order; semantic HTML before ARIA.
- Fully keyboard-operable with visible focus. Never rely on color alone.
- Dynamic JS updates announce through `aria-live`; move focus deliberately after actions.
- Charts and visuals get a text alternative or a data table.
- Text must keep sufficient contrast in both light and dark mode.
- Respect `prefers-reduced-motion` when adding animations.
- Preserve progressive enhancement where implemented. Essential Survey Feud gameplay must remain functional without JavaScript.

## How to work with me (A10 AI-assist rules)

- **Plan first.** For any non-trivial feature, propose a plan (tables, routes, view models, JS) and wait for approval. Save approved plans in `docs/A10-plan.md`.
- **Small steps.** One layer at a time (model/migration → service → controller/views → API → JS → accessibility). Stop after each step so I can run and review it.
- **Explain as you go.** After each step, summarize what each new file/method does in plain language so I can explain it to a TA. Keep code simple; no clever abstractions or new NuGet/npm packages without asking.
- **Don't run these yourself:** `dotnet ef migrations add`, `dotnet ef database update`, anything touching the production server, `git push`, or deploys. Tell me the command and I will run it.
- **Never edit** applied migrations, `RegisterInitialSchema.sql`, or `appsettings.Production.json`.
- **Log the AI process** in `docs/A10-ai-log.md`: notable prompts, anything I rejected or you got wrong, and how I verified it (what I ran, what I saw).
- If a request conflicts with these rules, say so instead of silently working around them.

## Commands

Development commands run from `SurveySays/` (the project directory; the solution is at the repository root).

```bash
dotnet build
dotnet run                     # http://localhost:5113 (https profile: https://localhost:7152)
dotnet ef migrations add <DescriptiveName>  # new migration with a model change
```

From the repository root:

```bash
dotnet build SurveySays/SurveySays.csproj
dotnet run --project SurveySays/SurveySays.csproj
dotnet publish SurveySays/SurveySays.csproj -c Release
```

There is no test project. Verification is manual using the seeded accounts (all passwords `xyzzy123`): `admin@surveysays.org` (admin), `jim@`/`jess@surveysays.org` (user), `rando@rando.com` (authenticated but **no role**), `sample01`–`sample23@surveysays.org` (user). Swagger UI is at `/swagger/index.html` in Development only.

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

**Startup** (`Program.cs`): MVC + Razor Pages (Razor Pages only for the scaffolded Identity UI in `Areas/Identity/`), EF Core with Npgsql, Identity with roles, Google auth, forwarded headers (trusts all proxies — Nginx in prod, Codespaces in dev), Groq typed `HttpClient`, `IMemoryCache`, scoped `OrderingGameService` and `FeudService`, and development-only Swagger/OpenAPI. Before serving, `DbInitializerAndSeeder.SeedAsync` runs.

**Database / migrations**: `DbInitializerAndSeeder` calls `MigrateAsync()` then idempotently seeds roles, the fixed users, and the questions/categories/responses from `SeedData/seed-responses.json` (seeding is per-question so new seed questions are added to existing DBs). The admin dashboard's "Reset database" does `EnsureDeletedAsync` + reseed and is intended for testing. Migrations: `InitialSchema` (everything through A7), `AddOrderingGame` (A8), and `AddFeudGame` (A10). `Migrations/OneTimeSetup/RegisterInitialSchema.sql` is only for a pre-A8 database created with `EnsureCreated` — run once, never on an empty DB or per deploy. Back up the DB before deploying a release with a new migration. Do not reset an existing production database to apply a migration.

**Roles** (`Data/RoleNames.cs`): `admin` and `user`. New local and Google accounts are auto-assigned `user`. Authentication alone does not grant `user` (Rando demonstrates this). Authorization and ownership are enforced server-side in controllers (`[Authorize(Roles = ...)]`, plus queries filtered by the current user's ID); hidden links are never the security boundary.

**Domain model** (`Models/DbModels/`, DbSets in `Data/ApplicationDbContext.cs`):

- `Demographic` — one per user (unique `UserId`).
- `Question` — proposed by users, moved through a status workflow, approved by admins. `IsOrderingGameActive` and `IsFeudActive` have separate filtered unique indexes so at most one question is active for each game. Activation timestamps are stored separately.
- `Response` — one per (user, question); enforced in UI, in the controller GET/POST, and by unique index.
- `CanonicalCategory` (unique per question+name) and `ResponseCategoryAssignment` (unique per response; delete of a category with assignments is `Restrict`). "A response may only be assigned to a category of the same question" is not a FK — it's checked in code at approval.
- `GameAttempt` — one Ordering Game attempt per user per question; uses PostgreSQL `integer[]` columns for the submitted and correct category orders.
- `FeudAttempt` — one Survey Feud attempt per player per question; stores the board snapshot (`BoardCategoryIds` and `BoardPoints`), final score, start time, and nullable completion time. A composite unique index on (`PlayerId`, `QuestionId`) enforces one attempt per question.
- `FeudGuess` — one record per submitted guess; stores the guess text, nullable matched category ID, strike status, and timestamp. A filtered unique index prevents the same category from being revealed twice within one attempt.
- `GroceryItem` is a leftover class exercise.

**AI categorization flow (A7)** — `CategorizationController` → `GroqCategorizationService` (`IAiCategorizationService`, OpenAI-compatible chat completions, JSON mode) → `CategorizationProposalBuilder` validates the reply → proposal stored in `IMemoryCache` under `categorization:{guid}` for 20 min, tied to the admin who created it → Approve page → `Accept` revalidates everything against the DB and saves in one `SaveChanges`. The AI output is treated as untrusted input (unknown IDs dropped, duplicates kept once, names trimmed/length-checked/matched case-insensitively). The service returns result objects (`AiCategorizationResult.Failure`) rather than throwing for expected errors (bad key, 429, timeout, truncation, bad JSON). Groq settings are in `Service/GroqOptions.cs` (`MaxResponsesPerRequest` default 40).

**Ordering Game (A8)** — admin activates one approved question (`OrderingGameAdminController`); users rank its top 5 categories once (`OrderingGameController`); `OrderingGameService` computes top categories, validates submissions, scores, and shuffles the board; leaderboard sums scores. `GetTopCategoriesAsync` accepts an optional `take` parameter introduced in A10, with the original default of 5 preserved.

**Demographic Insights (A9)** — `DemographicInsightsController` serves the admin dashboard page; `DemographicExplorerApiController` (`ControllerBase`, `[Route("api/v1/demographic-explorer")]`, admin-only) serves read-only JSON (`/questions`, `/demographics`, `/question-answers`) returning `{ labels, counts, suppressed, message }` for aggregate results. Groups smaller than `PrivacyRules.MinimumGroupSize` (5) are suppressed; the API never returns user IDs or raw answers. `wwwroot/js/demographic-insights.js` uses Fetch + Chart.js (served locally) to update charts without reload.

**Survey Feud (A10)** — any authenticated player guesses the most popular answer categories of an administrator-selected question.

- `FeudAdminController` — administrator-only round activation, deactivation, eligibility checks, board previews, and aggregate gameplay statistics.
- `FeudController` — player page and standard HTML form submissions through `/Feud` and `/Feud/Guess`.
- `FeudApiController` — authenticated JSON endpoint `POST /api/v1/feud/guesses`, protected by anti-forgery validation.
- `FeudService` — server-side board construction, normalization, answer matching, scoring, strikes, game state, persistence, and completion.
- `PrivacyRules` — shared minimum group size constant of 5, used by both Survey Feud and Demographic Insights.
- `FeudViewModels.cs` — player and administrator page data.
- `FeudApiModels.cs` — JSON request and response structures.
- `Views/Feud/` and `Views/FeudAdmin/` — Razor views and isolated CSS.
- `wwwroot/js/feud-game.js` — Fetch requests, DOM updates, guess feedback, focus management, and progressive enhancement.

**Survey Feud rules**:

- Only approved questions with at least 3 eligible answer categories can be activated.
- Each category must have at least 5 assigned responses.
- A board contains at most 8 eligible answer categories.
- Points equal the response count of each revealed category.
- Guesses are normalized and matched against category names or assigned response text.
- Repeated correct answers award no additional points or strikes.
- Incorrect guesses add a strike.
- A game ends after 3 strikes, all answers are found, or 25 guesses.
- Each authenticated player can attempt a question once.
- Board category IDs and point values are saved on the first guess.
- Refreshing retrieves the saved game state.
- Hidden answers must not appear in player HTML or JSON before being revealed or the game ending.
- All gameplay decisions are made by the server, not JavaScript.

**Survey Feud API** — the request contains `questionId` and `guess`. Player identity comes from the authenticated request rather than the submitted JSON. JavaScript sends the anti-forgery token in the `RequestVerificationToken` header.

- HTTP 200 — processed guess (reveal, duplicate, or strike).
- HTTP 400 — invalid guess or invalid/missing anti-forgery token.
- HTTP 401 — unauthenticated request.
- HTTP 404 — no active round or incorrect question ID.
- HTTP 409 — the player has already completed the round.

Use the question ID from the current page or database when testing. Seeded question IDs may differ between development and production databases.

**Front end**: Bootstrap + `wwwroot/css/site.css`, which implements site-wide light/dark mode via `color-scheme: light dark` and `light-dark()` CSS custom properties (also overriding Bootstrap `--bs-*` variables) — use those variables rather than hard-coded colors. Page-specific styles use ASP.NET Core CSS isolation (`View.cshtml.css` next to the view). Page JavaScript lives in `wwwroot/js/` (one file per feature) and is written with accessibility in mind (`aria-live`, `aria-sort`). Survey Feud uses `textContent` for server-provided text, disables the Guess button while requests are pending, and moves focus back to the input or to the Game over heading when the round finishes. Without JavaScript, the standard MVC form and Post/Redirect/Get flow remain functional.

**Encyclopedia**: `EncyclopediaController` + `Views/Encyclopedia/` holds the team's teaching articles (one per assignment topic) and the Spin and Spell static layout pages. Adding an article means a new action, a view, a nav/index link, and a README entry.

**Deployment**: each student deploys separately to their own AWS EC2 (Ubuntu, Nginx → Kestrel, systemd service `surveysays`, Let's Encrypt).

- Daniel: https://surveysayshub.com
- Prameswara: https://surveysayspram.com

Build and publish in the development environment (Codespaces), where the .NET SDK is installed. The production server only requires the appropriate .NET runtime.

Back up PostgreSQL before deploying a release containing migrations, publish Release, perform an rsync dry run, transfer the files while excluding `appsettings*.json`, restart the `surveysays` service, inspect its status and journal, verify `__EFMigrationsHistory`, and test the live website.

Do not overwrite production configuration, generate duplicate migrations, or reset the production database.

## Assignment 10 Verification Status

Daniel implemented Survey Feud using Claude Code in reviewed incremental steps, generated the `AddFeudGame` migration, performed local verification, and deployed to his own production server on 2026-12-09.

Prameswara reviewed the merged implementation at commit `8d2ae1a`, performed independent local testing in Codespaces, and deployed to his own production server on 2026-12-12 (Utah time).

Prameswara's twelve local test stages covered:

1. Administrator activation and eligible answer categories.
2. Correct guesses, duplicate guesses, alternative matching, scoring, and strikes.
3. Game completion after three strikes and persistence after refresh.
4. Administrator gameplay statistics.
5. Game completion after finding every answer.
6. Authentication and role-based authorization.
7. Mobile responsiveness.
8. Gameplay without JavaScript.
9. Mobile light-mode appearance.
10. API authentication and anti-forgery protection.
11. API input validation.
12. Server-side replay prevention through sequential API requests.

All twelve stages passed within their tested scope.

Both production deployments are documented in `README.md`. Prameswara's production verification included a PostgreSQL backup, successful Release publish, file transfer preserving production configuration, service restart, migration history verification, HTTP 200 from Kestrel, administrator activation, successful gameplay, and persistence after refresh.

No additional migration or application implementation change was made during Prameswara's independent verification.

## Known Limitations

Preserve the known limitations documented in `README.md`. Do not claim that all security, accessibility, or concurrency problems are resolved.

- Survey Feud uses exact matching after normalization and does not support typo tolerance.
- Matching against individual survey response text can reveal that a response with matching wording exists, even though the original response records and user identities are not returned.
- Concurrent guesses can result in a completed game containing more than three strikes. The JavaScript prevents ordinary repeated submissions while a request is pending, but it is not a server-side concurrency guarantee.
- A question can be activated in both the Ordering Game and Survey Feud. Administrators are warned against doing this, but the rule is not enforced in code.
- Survey Feud does not have a leaderboard.
- Scores are based on response counts and are not directly comparable across different questions.
- The existing navigation toggler has low contrast in dark mode.
- Full screen-reader verification, Lighthouse on `/FeudAdmin`, measured mobile touch targets, 200% zoom, reduced-motion testing, and broader light-mode verification remain pending.
- Prameswara's production smoke test used the administrator account; the complete regular-user and API security test suite was performed locally rather than repeated in production.

See `README.md`, `docs/A10-plan.md`, and `docs/A10-ai-log.md` for the complete implementation details, development process, verification evidence, and remaining limitations.