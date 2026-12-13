# Assignment 10 AI Log

Tool: Claude Code (Claude Opus 5.5) in VS Code. Each entry records the prompt, what the AI produced, what was changed or rejected, and how it was verified.

## 2026-12-08: Planning

**Prompt (summary):** Read CLAUDE.md and the A7/A8 code; propose a plan for a Family Feud-style game (rules, tables, service reuse, MVC, one API endpoint, JS, accessibility, privacy, build order) with two alternatives. No code.

**AI output:** Two designs (A: guess-by-guess on the server; B: multiple-choice single submit), plus a rejected client-side design. It recommended A. It found that the seed data has only one category with at least 5 responses (Pizza 5), so the privacy rule would leave no playable board without new seed data.

**Decisions and changes by Daniel:**
- Approved Design A with exactly one API endpoint, `POST /api/v1/feud/guesses`.
- Removed the admin Review page the AI proposed (admin is Activate/Deactivate only).
- Moved the leaderboard to an optional last step.
- Same authorization as A8; one question per game; no Fast Money.
- Matching uses category names and response texts; the leak goes in the README.
- No encyclopedia article unless the A10 PDF asks.
- Daniel generates the `AddFeudGame` migration.

**Verified by:** reading the plan against CLAUDE.md. Saved as `docs/A10-plan.md`.

## Step 1: Shared `MinimumGroupSize`

**Prompt:** "start step 1 only."

**AI output:** New `Service/PrivacyRules.cs` with `public const int MinimumGroupSize = 5`. `DemographicExplorerApiController` now uses it instead of its own private constant. No behavior change.

**Verified by:** `dotnet build` succeeded (0 errors, 0 warnings). Ran the app as admin and opened Demographic Insights for "What is your favorite food?": Pizza (5) still shows and Tacos (4) is still hidden, so the privacy rule behaves as before.

## Step 2: Seed data for the Feud board

**Prompt (summary):** Add sample users following the sample01–13 pattern, plus one new question with realistic answers and at least 3 categories of 5 or more responses. Keep the seeding idempotent and show the per-category counts.

**AI output:** In `SeedData/seed-responses.json` only (no C# changes):
- Added `sample14`–`sample23@surveysays.org` (role `user`, password `xyzzy123`, no demographics, the same as sample01–13).
- Added the approved question "Name something people bring to the beach." (author Jess) with 27 responses, one per user:

| Category | Responses | Shown on Feud board? |
|---|---|---|
| Sunscreen | 7 | Yes |
| Towel | 6 | Yes |
| Snacks | 5 | Yes (exactly at the threshold) |
| Umbrella | 5 | Yes (exactly at the threshold) |
| Book | 2 | No, suppressed |
| (uncategorized) | 2 | No; left for the A7 AI workflow |

Some answer texts deliberately differ from the category name ("SPF 50 sunscreen", "Sunblock", "beach blanket", "Chips") to test response-text matching later.

The existing seeder adds a question it doesn't find by prompt and seeds responses only for a question that has none, so this is idempotent and also reaches existing databases.

**Verified by:** Ran the app twice; the second start added nothing. Queried PostgreSQL for the beach question: Sunscreen 7, Towel 6, Snacks 5, Umbrella 5, Book 2, and 27 responses in total, which matches the table above. Logged in as sample23@surveysays.org to confirm a new seeded account works. (On one restart `dotnet run` failed with "address already in use" because an earlier copy was still running on port 5113; I stopped that process and restarted.)

## Housekeeping before step 3

- `CLAUDE.md`: sample accounts now say `sample01`–`sample23`. **AI error:** the AI said this appeared in two places; there was only one.
- `A10-plan.md` §8: added the rule that the beach question must not be activated in the Ordering Game while Feud uses it (not enforced in code).

## Step 3: Entities and DbContext (no migration yet)

**Prompt (summary):** Add FeudAttempt, FeudGuess, and the two Question columns, plus the DbContext configuration only. Do not run any `dotnet ef` command.

**AI output:**
- New `Models/DbModels/FeudAttempt.cs` and `FeudGuess.cs`.
- `Question.IsFeudActive` and `Question.FeudActivatedAtUtc`.
- `ApplicationDbContext`: two DbSets; a filtered unique index on `IsFeudActive`; `FeudGuess` → `CanonicalCategory` set to `SetNull` on delete; a unique `(FeudAttemptId, MatchedCategoryId)` index where the category is not null.
- `dotnet build`: 0 warnings, 0 errors (run by the AI). No migration was generated and the database was not touched.

**What I did myself:** ran `dotnet ef migrations add AddFeudGame`, read the Up and Down methods, and applied the migration locally.

**Verified by:** In psql, `__EFMigrationsHistory` lists AddFeudGame last. `\d` on FeudAttempts, FeudGuesses and Questions shows the integer[] columns, the unique index on (PlayerId, QuestionId), the filtered unique index on (FeudAttemptId, MatchedCategoryId), the filtered unique index on IsFeudActive, the cascade foreign keys, and the set-null foreign key on MatchedCategoryId.

## Step 4: FeudService

**Prompt (summary):** FeudService (GetBoardAsync, IsEligible, Normalize, MatchAsync, SubmitGuessAsync, GetPlayerStateAsync), an optional `take` on the A8 GetTopCategoriesAsync, and registration in Program.cs. No controllers or views.

**AI output:**
- New `Service/FeudService.cs`.
- `OrderingGameService.GetTopCategoriesAsync(questionId, take = 5)`. All four A8 callers pass only the id, so A8 is unchanged.
- `Program.cs` registers `FeudService` as scoped.
- Extras beyond the plan: `GetActiveQuestionAsync()`, and private helpers for the snapshot board and the score.
- Plan change: `GetPlayerStateAsync(userId)` finds the active question itself instead of taking a `questionId`.
- `dotnet build`: 0 warnings, 0 errors.

**AI check of Normalize:** the AI copied the method's source into a scratch .NET 10 file-based program and ran it. "  The Sunscreen!! " → "sunscreen"; "Beach TOWELS" → "beach towel"; "Spray-on sunscreen" → "spray on sunscreen"; "   ?!  " → ""; "Glass" → "glass"; "Mom's chips" → "moms chip"; "a" → "a".

**Known matching limits:** matching is exact after normalizing. "spf 50" does not match "SPF 50 sunscreen", "towell" does not match "towel", and only the last word loses its "s".

**Verified by:** `dotnet build` succeeded. The Ordering Game admin review page still shows 5 categories (Sunscreen 7, Towel 6, Snacks 5, Umbrella 5, Book 2), so the new `take` parameter did not change A8.

## Step 5: FeudAdminController

**Prompt (summary):** Admin-only Index, POST Activate/{id}, and POST Deactivate, using the A8 transaction pattern; anti-forgery and Post/Redirect/Get; list eligible questions with their boards; show the active round; nav link.

**AI output:**
- `Controllers/FeudAdminController.cs`, `Models/ViewModels/FeudViewModels.cs` (admin view models).
- `Views/FeudAdmin/Index.cshtml` + `Index.cshtml.css`, and a partial `_FeudBoardTable.cshtml`, used twice for the board tables.
- A "Survey Feud Admin" link in the Administrator Tools menu of `_Layout`.
- Added to FeudService: `GetEligibleQuestionsAsync`, `CanActivateAsync`, `GetRoundStatsAsync`. These keep the controller thin; the transaction stays in the controller, as in A8.
- The page shows a reminder not to use the same question in the Ordering Game.
- `dotnet build`: 0 warnings, 0 errors.

**Verified by:** Daniel, in Chrome and psql on localhost. Activated the beach question and played it as sample23. Signed out → redirected to login. sample23 and rando@rando.com → Access Denied on /FeudAdmin. Admin opens it, and Administrator Tools lists Survey Feud Admin. A crafted POST to /FeudAdmin/Activate/7 (favorite food, one answer) returned 200, but psql shows only question 8 active. Rando can play (a FeudAttempts row exists). "Questions you can activate" is empty when no other question has 3 or more answers. Deactivate then Activate again: the beach board came back, and psql shows only question 8 active.

### Step 5 change (requested by Daniel)

**Rejected:** the AI's "never used for Feud before" rule, which it copied from A8.

**New rule:** a question can be activated again after it is deactivated. The one-attempt-per-player-per-question rule is unchanged.

**Changed:**
- `CanActivateAsync` and `GetEligibleQuestionsAsync`: now require approved, not currently active, and at least 3 board answers.
- `FeudActivatedAtUtc`: now means "most recent activation" (comment change only; no schema change and no new migration).
- The error message, both confirm texts, and the page description.
- `dotnet build`: 0 warnings, 0 errors.

## Step 6: Player side (no JavaScript)

**Prompt (summary):** FeudController ([Authorize]) with GET Index and POST Guess (anti-forgery token, Post/Redirect/Get); FeudIndexViewModel, FeudSlotViewModel, FeudGuessInputModel; Views/Feud/Index with CSS isolation; nav link; works with JS off; no game logic in the controller; a hidden answer's name never in the HTML.

**AI output:**
- `Controllers/FeudController.cs` calls FeudService only, plus a mapping helper from the state object to the view model.
- `Views/Feud/Index.cshtml` + `Index.cshtml.css`.
- Player view models added to `FeudViewModels.cs`.
- A "Survey Feud" nav link for signed-in users.
- **No-JS focus choice:** after a guess, the guess box gets `autofocus` and `aria-describedby="feud-message"`, so a screen reader reads the result after the redirect. There is no autofocus on a first visit.
- `dotnet build`: 0 warnings, 0 errors.

**Verified by:** Daniel, in Chrome. Played the no-JS flow end to end. View-source before guessing has no match for "Sunscreen"; hidden slots appear only as "Answer N: hidden". Tampered id: with JavaScript on, the script keeps the id it read at page load (the payload still showed 8), so editing the input has no effect; with JavaScript off, changing QuestionId to 1 showed "That Feud round is not active." and nothing was saved.

## Step 7: JSON API `POST /api/v1/feud/guesses`

**Prompt (summary):** FeudApiController ([ApiController], [Authorize], [ValidateAntiForgeryToken] with the RequestVerificationToken header) with exactly one POST endpoint, calling FeudService.SubmitGuessAsync only; its own response class; Invalid→400, NotActive→404, AlreadyFinished→409, others→200; a signed-out request returns 401, not a redirect.

**AI output:**
- `Controllers/FeudApiController.cs`, and `Models/Api/FeudApiModels.cs` (request, response, and revealed-answer classes).
- **How 401 works:** Program.cs has no cookie configuration. On .NET 10, cookie sign-in returns 401/403 instead of a login redirect for endpoints marked `[ApiController]`; the A9 API works the same way. Must be confirmed by testing.
- **Design choice:** the request class has no validation attributes, so FeudService is the only validator and every 400 has the same JSON shape. Only unreadable JSON gets the framework's ProblemDetails 400.
- `dotnet build`: 0 warnings, 0 errors.
- The AI's attempt to start the app and test 401 itself was blocked by a permission check, so it was not run by the AI.

**Verified by:** Daniel, from the Chrome Console as sample23. No token → 400 (problem-details JSON; the README first said "empty body", which was wrong and was corrected). Empty guess → 400 "invalid". Wrong question id → 404 "notActive". Valid guess → 200 with only the found answers (not the hidden ones). After the game ended → 409 "alreadyFinished" with the finished board. Signed out, in Incognito → 401, empty body, no redirect. Found by testing: four guesses sent at once, then one more, recorded 5 strikes in one game. Not fixed; documented in the README under Known Limitations.

## Step 8: JavaScript `wwwroot/js/feud-game.js`

**Prompt (summary):** Progressive-enhancement script loaded only in the Play state: intercept submit, fetch POST to the API with the RequestVerificationToken header, update the page from the reply only, aria-live messages, focus handling, game-over view, role="alert" errors, reduced motion, textContent only.

**AI output:**
- New `wwwroot/js/feud-game.js`.
- `Views/Feud/Index.cshtml` reworked so the script has stable hooks:
  - ids on the board, score, strikes, guess card, and guesses table; `data-rank` on each slot
  - an empty polite status region and a hidden `role="alert"` box, present from page load
  - the game-over box rendered in the Play state too, but `hidden`
  - the guesses table always rendered (`hidden` while empty)
- CSS: `::deep` on `.slot-label`, because spans created by JS lack the isolation attribute; a reveal animation only under `prefers-reduced-motion: no-preference`; styles for the status line.
- Small additions beyond the prompt:
  - A 409 reply that carries the finished board shows the game-over view instead of re-enabling a useless form.
  - If updating the page throws, the script reloads the page so the server's view is shown.
  - Duplicate guesses also get a history row ("Already on the board"), matching what the server shows after a reload.
- `dotnet build`: 0 warnings, 0 errors.
- **Not done by the AI:** `node --check`. Node.js is not installed on this machine, and the AI did not install it without asking.

**Verified by:** `node --check` passed. In Chrome DevTools, one `guesses` fetch (200) per guess with no page reload and no app errors in the console (the other console errors came from browser extensions). Played a full game: reveal, duplicate (no strike), reveal by response text ("beach blanket" → Towel), 3 strikes → game over with the final board, and a reload showed the same state. With JavaScript disabled the plain-form flow still worked. Noticed that strike messages show in a green success box; will fix in step 9.
Also verified: ran a full game with JavaScript on to game over (3 fetch calls, no reload, form replaced by the "Game over" box, focus on its heading, remaining slots shown as "Not found"). A spaces-only guess shows a red alert and the form still works. With the network set to Offline, a guess shows "Could not reach the server", and guessing again after going back online works.

## Step 9: Accessibility audit and fixes

**Prompt (summary):** Audit Views/Feud, Views/FeudAdmin, feud-game.js and their CSS against the CLAUDE.md accessibility rules. List findings first, then apply only the approved ones.

**How the AI audited:**
- Read the views, script, and CSS.
- Computed WCAG contrast ratios from the real `site.css` and Bootstrap colors, in light and dark mode. Nothing was rendered in a browser.
- Passing checks: heading order, labels, focus-ring contrast (6.47 / 6.88), all text contrast except F2, nothing conveyed by color alone, JS focus order, reduced motion, textContent only.

**Findings and what was applied:**

| # | Finding | Fix | Status |
|---|---|---|---|
| F1 | After a no-JS redirect, every result (including strikes and game over) showed in a green success alert. | `FeudController` sets `TempData["MessageKind"]` (Revealed → success, Strike → warning, Duplicate → secondary); the view uses it for the alert class, allowing only those three values. Message text unchanged. | Applied |
| F2 | Feud admin Deactivate button (`btn-outline-danger`, #dc3545) was 3.60:1 on the dark card (light 4.53). | `FeudAdmin/Index.cshtml.css` sets `--bs-btn-color` and `--bs-btn-border-color` to `var(--bs-danger-text-emphasis)`. Now 13.65:1 light, 6.45:1 dark. | Applied |
| F3 | Touch targets were 2.75rem, only 38.5px on phones (14px root font). | 44px min-height and min-width on the guess input and button and the admin buttons. | Applied |
| F4 | The board `<ol>` has `list-style: none`, so Safari/VoiceOver can drop the list semantics. | `role="list"` on `#feud-board`. | Applied |
| F5 | `#feud-error` started `hidden` (outside the accessibility tree), so VoiceOver may not announce it when the script fills it. | Removed `hidden`; the box stays empty, and a `.feud-error:empty` rule removes its padding, margin, and border. `showError`/`hideError` now only set or clear `textContent`. | Applied |
| F6 | When a no-JS guess ended the game, nothing received focus and the final message was not announced. | When the state is Finished and a message exists, `#gameover-heading` gets `autofocus` and `aria-describedby="feud-message"`. | Applied |
| I1 | A very long unbroken answer could overflow at 320px. | `.feud-page ::deep .slot-text { overflow-wrap: anywhere; }` | Applied |
| I2 | Focus was drawn only with box-shadow, which Windows high-contrast mode removes (site-wide; existed before Feud). | `outline: 2px solid transparent;` added to the existing focus rule in `site.css`. | Applied |
| I3 | Admin status/error alerts after Activate/Deactivate are not announced after the redirect. | — | **Skipped:** the same as the existing A8 admin page; low impact for an admin-only page; kept the change minimal. |
| — | The A8 Ordering Game admin Deactivate button has the same contrast problem as F2. | — | **Skipped:** out of scope for the A10 Feud pages; A8 is left unchanged. |

**Checks run by the AI after the fixes:**
- `node --check wwwroot/js/feud-game.js`: OK (Node v26.14.0, now installed at /opt/homebrew/bin/node).
- `dotnet build`: 0 warnings, 0 errors.
- Read-through of the spaces-only guess path: `required` allows spaces, the API returns 400 with a message, `showError` sets the text, `:empty` stops matching, and the alert appears.
- Not tested in a browser by the AI.

**Browser check (found by Daniel):**
- **What the screenshot showed:** the Guess button label wrapped onto two lines ("Gues / s").
- **Cause:** the AI's F3 change replaced `min-width: 5rem` with `min-width: 44px` on `.guess-row .btn`, so the button became too narrow for its label.
- **Fix:** in `Views/Feud/Index.cshtml.css`, kept `min-height: 44px`, restored `min-width: 5rem` (70px on phones, 80px on desktop, both above 44px), and added `white-space: nowrap`.
- `dotnet build` was re-run after the fix.

**Verified by:** Daniel, in Chrome on localhost, dark mode.
- Spaces-only guess with JS on: red alert "Type a guess between 1 and 100 characters.", input kept focus. Pass.
- JS off: correct guess shows a green alert; repeating a found answer shows a gray alert ("already on the board") and costs no strike; wrong guesses show a yellow alert ("Strike 1 of 3", "Strike 2 of 3"); the third strike shows a yellow alert with "Game over", the "Game over" heading has a visible focus ring, and the final board shows all answers. Pass. (Network tab showed no guesses request while JS was off.)
- Guess button: found wrapping as "Gues / s" after the F3 change; fixed (min-width 5rem + nowrap); re-checked at desktop width, reads "Guess" on one line.
- Lighthouse Accessibility on /Feud (finished game, JS on, desktop): 100.
- Deactivate button on /FeudAdmin in dark mode: readable (checked on 2026-12-09).
- Not tested: VoiceOver, Lighthouse on /FeudAdmin, touch-target size measured at 375px, 200% zoom, reduced motion, light mode.
- Noted, not changed: navbar toggler icon is low contrast in dark mode (site-wide, A6).

## Step 10 (README)

**Prompt (summary):** README only, no code changes and no commit. Add an "Assignment 10: Survey Feud" section in the style of the earlier sections: rules, admin, database, API, privacy and the documented matching leak, JavaScript, accessibility, known limits. Update Seeded Accounts and Testing Accounts. Only state what is true of the code now, and list as tested only what this log records as verified.

**AI output (`README.md` only, 229 lines added, 2 changed):**
- New "Assignment 10 Features" section between Assignment 9 and the Web Encyclopedia: The Game, Survey Feud Admin, Database (the AddFeudGame migration, both tables, the two columns, three indexes), Versioned JSON API, Privacy (including "Documented leak: matching on response texts"), JavaScript, Accessibility (F1–F6, I1, I2), Assignment 10 Files, Assignment 10 Testing, Assignment 10 Known Limitations.
- Seeded Accounts table and Testing Accounts list: `sample01`–`sample23`.
- New "Survey Feud (Assignment 10)" testing subsection, including how to reset a game locally (a psql `DELETE` on FeudAttempts, with guesses removed by cascade, or Reset database).
- **How the facts were checked:** the rules, limits, status codes, indexes, and delete behavior were checked against FeudService, the controllers, the DbContext, and the migration file name. The testing table lists only results recorded in this log; everything else is listed under "Not yet tested".
- **Not updated (left for Daniel to decide):** the intro/Description paragraph, Current Pages, Current Access Rules, Navigation, Project Structure, the Privacy and Accessibility sections near the end, AI Usage, and the Known Problems pointer.

**Verified by:** Daniel read the README diff and checked it against his own test results.

### Step 10 (README, remaining sections)

**Prompt (summary):** Update only the sections that still described the project as of A9: Description (one sentence), Current Pages, Current Access Rules, Navigation, Project Structure, the Known Problems pointer, and short Survey Feud mentions in the general Privacy and Accessibility sections. AI Usage and Division of Work are left for Daniel to write.

**AI output (`README.md` only):**
- Added the Survey Feud lines and rows to each of those sections.
- Corrected the Swagger line in Current Pages: it said all API requests require the admin role, which is no longer true; the Survey Feud API requires only sign-in.
- **AI process note:** the AI's first attempt to show a this-round-only diff came from a faulty scratch comparison: matching `# Privacy` also matched `### Privacy`. The README itself was not affected; heading counts were checked, and the diff was re-run with exact headings.

**Verified by:** Daniel read the README diff and checked it against his own test results.

### Step 10 (README, verified results)

**Prompt (summary):** README only, no code and no commit. Record the results Daniel verified in the browser and in psql on 2026-12-09, and add nothing he did not list.

**AI output (`README.md` only):**
- **API status table:**
  - 400 now separates an invalid guess (Feud response shape, "Type a guess between 1 and 100 characters.") from a missing or wrong token (problem-details JSON: `type`, `title`, `status`, `traceId`). It replaces the earlier claim that the token case gives "an empty body", which was wrong.
  - 200, 401, 404 and 409 now include the verified body details.
- **Testing table:** 9 new rows: admin access control, navigation by role, eligibility, crafted Activate POST, Rando can play, hidden answers, tampered question id, API from the Console, Deactivate button in dark mode.
- **"Not yet tested":** trimmed to VoiceOver, Lighthouse on `/FeudAdmin`, 375px touch targets, 200% zoom, reduced motion, light mode, and Deployment.
- **Known Limitations:** added "Concurrent guesses" (more than 3 strikes possible under simultaneous requests; not fixed).
- **General Accessibility section:** "announced through" → "sent to", because VoiceOver has not been tested.
- **Follow-up edits (same day):** Daniel confirmed Deactivate then Activate again (the beach board came back), so a Testing row was added and the item removed from "Not yet tested". The FeudGuesses sentence in the Database table was changed to point to Concurrent guesses under Known Limitations, after the AI flagged that it read as a stronger promise than the game keeps.

**Verified by:** Daniel read the diff and checked each new Testing row against his own results from 2026-12-09 (browser, Console and psql).

## Other AI use

Also used Claude (chat) as a reviewer and tutor: it reviewed each step's output, wrote the test, verify and commit commands. I ran every command and test myself, and the results in this log are mine.

## AI mistakes and corrections

- **Wrong claim about CLAUDE.md:** the AI said the sample-account note appeared in two places; there was only one.
- **Copied rule:** the AI carried over the A8 "never used for Feud before" activation rule. I rejected it, so a question can now be activated again after deactivation.
- **Guess button regression:** the AI's F3 touch-target change made the Guess button too narrow, so its label wrapped ("Gues / s"). I found it in the browser; the fix was `min-width: 5rem` plus `white-space: nowrap`.
- **Faulty diff:** the AI's first this-round diff of the README matched `# Privacy` inside `### Privacy`. The README was not affected; the diff was re-run with exact headings.
- **Wrong README claim:** the README said a missing anti-forgery token gives 400 with an empty body. Testing showed it returns problem-details JSON; the README was corrected.
- **Found by testing, not fixed:** guesses sent at the same moment can record more than 3 strikes. Documented under Known Limitations.

### Deployment (production)

**What Daniel did himself (2026-12-09, his EC2 server):**
- Took a PostgreSQL backup on the server with `pg_dump` (`backup-before-a10-20261209-2205.dump`); `pg_restore --list` read it.
- Published a Release build from `main` (`dotnet publish -c Release`).
- Copied it with `rsync`, excluding `appsettings*.json`; a dry run first showed no appsettings files.
- Restarted the `surveysays` service.

**Notes:**
- The AI wrote the commands; Daniel ran them.
- The first `pg_dump` attempt failed because of a mistyped password. The fix was to pass the password from the server's appsettings file without printing it. The failed attempt left a 0-byte file, which Daniel deleted.

**Verified by:** Daniel, on the production site:
- The service came up active (running), and the journal showed no errors.
- `__EFMigrationsHistory` lists `20261208211738_AddFeudGame` as the newest, so the migration applied on startup.
- In the browser: activated the beach question as admin; played a game as `sample23`; signed out, `/FeudAdmin` was unreachable.

- Prameswara's independent verification and production deployment were subsequently completed on 2026-12-12, as documented below.

---

## 2026-12-12: Independent verification by Prameswara

**AI tool:** ChatGPT.

**Prompt (summary):** Review the merged Assignment 10 implementation, explain its architecture, verify the existing implementation against the assignment requirements, guide independent testing, and deploy the application to Prameswara's production server without modifying Daniel's implementation.

**AI assistance:**
- Reviewed the merged source code and explained the relationships between controllers, services, models, views, JavaScript, and the database.
- Organized manual verification into twelve test stages.
- Provided browser Developer Tools and API testing instructions.
- Interpreted screenshots, HTTP responses, and terminal output.
- Provided database backup, publishing, file transfer, and deployment commands.
- Drafted documentation updates for README.md and CLAUDE.md.

**What Prameswara did himself:**
- Retrieved the merged implementation at commit `8d2ae1a`.
- Created the `a10-review` branch from `origin/main` because the existing local main branch had diverged.
- Built and ran the application in Codespaces.
- Performed the browser and API tests independently.
- Reviewed the observed results.
- Backed up the production database and deployed the application to his own EC2 instance.

No application implementation code was modified, no additional migration was generated, and no database reset was performed.

### Independent local testing

| Test | Observed result |
|---|---|
| Build | Succeeded without warnings or errors. |
| Administrator activation | Beach question activated successfully; four eligible categories displayed. |
| Correct guess | Sunscreen revealed for 7 points. |
| Duplicate guess | No additional points or strikes. |
| Alternative matching | "beach blanket" revealed Towel. |
| Incorrect guess | Strike recorded correctly. |
| Game completion | Three strikes ended the game with 13 points. |
| Persistence | Refreshing preserved the completed game and guess history. |
| Administrator statistics | One started game, one finished game, average score 13. |
| Winning the game | All four categories revealed for 23 points. |
| Authorization | Regular user denied access to FeudAdmin; anonymous player redirected to login. |
| Mobile layout | Board and controls fit the iPhone 16 emulated viewport (393 × 852). |
| Without JavaScript | Standard form submission returned HTTP 302 followed by HTTP 200; gameplay remained functional. |
| Light mode | Completed mobile game was readable. |
| API authentication | Anonymous POST returned HTTP 401. |
| Anti-forgery | Authenticated POST without a token returned HTTP 400. |
| Invalid guess | Empty guess returned HTTP 400. |
| Invalid question | Incorrect question ID returned HTTP 404. |
| Valid API request | HTTP 200 with the revealed answer and score. |
| Replay prevention | Guess submitted after completion returned HTTP 409 with `alreadyFinished`. |

These checks were organized into twelve test stages, all of which passed within their tested scope.

### ChatGPT mistakes and corrections

- **Incorrect question ID:** ChatGPT initially assumed the beach question had ID 8, based on Daniel's environment. The local API returned HTTP 404. Inspecting the actual form established that Prameswara's local question ID was 9. The test was corrected and returned HTTP 200.
- **SSH key path:** An initial SSH instruction did not use the existing private key path. The command was corrected to use the configured key without exposing its contents.
- **Terminal context:** Publishing was initially attempted from the AWS SSH terminal, where the .NET SDK was not installed. Prameswara exited SSH and successfully published from Codespaces.
- **Premature startup verification:** The first service status was captured only 45 milliseconds after restarting. Additional verification confirmed successful application startup, database migration, and an HTTP 200 response.
- **Logout error:** One logout request returned HTTP 400. Subsequent logout succeeded after refreshing. The underlying cause was not established.

### Production deployment (Prameswara)

**Date:** 2026-12-12 Utah time (2026-12-13 UTC).

**Production website:** https://surveysayspram.com

**What Prameswara did himself:**
- Created a PostgreSQL backup named `SurveySays-before-a10.backup`.
- Verified that `pg_restore --list` could read the archive, which contained 101 entries.
- Restricted backup permissions to 600.
- Published the application in Release configuration from Codespaces.
- Performed an rsync dry run before transferring files.
- Transferred the published application while excluding `appsettings*.json`.
- Restarted the `surveysays` systemd service.

**Verified by:**
- Production service was active and running.
- Kestrel was listening on `127.0.0.1:5000`.
- The internal HTTP request returned 200 OK.
- PostgreSQL migration history included `20261208211738_AddFeudGame`.
- The production administrator page displayed the expected beach question and answer categories.
- The administrator successfully activated the round.
- A complete game was played on the live website with 23 points, zero strikes, and all four answers found.
- The singular guess "snack" correctly matched Snacks.
- Refreshing the page preserved the completed game.

The production smoke test used the administrator account. Regular-user authorization and the complete API test sequence were verified locally.

Both students have now independently deployed Assignment 10 to their production servers.

### Documentation updates

ChatGPT drafted updates to README.md and CLAUDE.md to reflect Prameswara's independent verification, deployment, division of work, AI usage, and the completed A10 architecture.

Daniel's original implementation, approved plan, and development history were preserved.

### Remaining limitations

- Concurrent guesses can exceed three strikes.
- Matching individual response texts can reveal that matching wording exists.
- Ordering Game and Survey Feud question overlap is not prevented by the server.
- The dark-mode navigation toggler has low contrast.
- Full screen-reader testing, administrator Lighthouse testing, measured touch targets, 200% zoom, reduced-motion testing, and broader light-mode testing remain incomplete.
- A full database backup restoration was not tested.

See README.md for the complete verification results and known limitations.
