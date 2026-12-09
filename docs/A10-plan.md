# Assignment 10 Plan: Survey Feud

Approved by Daniel on 2026-12-08, with the changes listed under "Decisions".
This is a Family Feud-style game built on the existing survey data (A7 categories, A8 game patterns).

## Decisions

| Topic | Decision |
|---|---|
| Design | **Design A**: the player types guesses one at a time and the server checks each one. (Rejected: B, a multiple-choice single submit, which is basically A8 again and leaks answers in the HTML; C, a client-side board, which puts the answers in the page source and trusts the browser.) |
| API | Exactly one JSON endpoint: `POST /api/v1/feud/guesses`. |
| Seed data | Add about 10 sample users and one new question whose top categories have at least 5 responses each. Report the per-category counts afterward. |
| Who can play | Same as A8: `[Authorize]` (any signed-in user, including Rando). |
| Matching | Category names plus assigned response texts, on the server only. The small leak is documented in the README. |
| Rounds | One question per game. No Fast Money. |
| Admin | Activate and Deactivate only. **No admin Review page.** |
| Leaderboard | Last, optional step. Not built until everything else works. |
| Encyclopedia | None planned unless the A10 PDF asks (Daniel is checking). |
| Migration | Daniel generates `AddFeudGame`; Prameswara pulls it. |

## 1. Game rules and what the player sees

There is one active question at a time, chosen by an admin. Each player plays it once.

- **Board:** the question's top categories with **at least `MinimumGroupSize` (5) responses each**, up to 8, ranked by count (ties by name, then id, as in A8). A question is eligible only with at least **3** such answers.
- **Points:** the answer's response count. Percentages and totals are never shown.
- **Matching:** the guess is trimmed, lowercased, stripped of punctuation and a leading "a/an/the", and a trailing "s" is removed. It matches a board answer if it equals the normalized category name or the normalized text of any response assigned to that category.
- **Strikes:** 3. A repeated correct answer gives no strike. The cap is 25 guesses per game.

Step by step:

1. No active round: a message.
2. Board: the prompt, N numbered hidden slots, "Strikes: 0 of 3", "Score: 0", and a guess box.
3. Correct guess: the slot shows "Pizza — 9 points" and the score goes up.
4. An answer that is already revealed: "already on the board", no strike.
5. Wrong guess: "✗ Not on the board. Strike 1 of 3."
6. Empty guess or over 100 characters: a validation message, no strike, nothing saved.
7. Game over (all answers found or 3 strikes): the rest of the board is revealed and labeled "Not found", with the final score and the player's own guesses. Revisiting shows the same view. Refreshing mid-game resumes from the server.

## 2. Tables and migration: `AddFeudGame`

- `Question`: `IsFeudActive` (bool), `FeudActivatedAtUtc` (DateTime?).
  - **Changed in step 5:** a question **can be activated again** after it is turned off. `FeudActivatedAtUtc` records the most recent activation. Players keep their saved attempts, and the one-attempt-per-player-per-question index still applies.
- `FeudAttempt`:
  - `Id`
  - `PlayerId` (FK to AspNetUsers, cascade)
  - `QuestionId` (FK to Questions, cascade)
  - `BoardCategoryIds integer[]`, `BoardPoints integer[]` (snapshot taken at the first guess)
  - `Score` (written when the game ends)
  - `StartedAtUtc`, `CompletedAtUtc?`
- `FeudGuess`:
  - `Id`
  - `FeudAttemptId` (FK, cascade)
  - `GuessText` (max 100)
  - `MatchedCategoryId` (int?, FK to CanonicalCategories, set null)
  - `IsStrike`
  - `GuessedAtUtc`
- Strikes and the running score are **counted from the guess rows**, not stored as counters.
- Indexes:
  - unique `(PlayerId, QuestionId)` on FeudAttempts
  - unique `(FeudAttemptId, MatchedCategoryId)` where not null
  - unique `IsFeudActive` where true
  - the foreign-key indexes
- `Down()` drops everything in reverse order.

## 3. Service

- `Service/PrivacyRules.cs`: `public const int MinimumGroupSize = 5;`, shared by A9 and Feud. **(Step 1)**
- Reuse from A8: `OrderingGameService.GetTopCategoriesAsync`, given an optional `take` parameter that defaults to 5 (A8 is unchanged), and the `RankedCategory` record.
- `Service/FeudService.cs`:
  - `GetBoardAsync`
  - `IsEligible`
  - static `Normalize`
  - `MatchAsync`
  - `SubmitGuessAsync`, which returns a `FeudGuessResult` (`Revealed`, `Duplicate`, `Strike`, `NotActive`, `AlreadyFinished`, `Invalid`)
  - `GetPlayerStateAsync`, which returns a `FeudStateDto` used by both the view model and the API

## 4. MVC

| Controller | Authorization | Actions |
|---|---|---|
| `FeudController` | `[Authorize]` | `GET Index`; `POST Guess` (anti-forgery token, Post/Redirect/Get, works without JS) |
| `FeudAdminController` | `[Authorize(Roles = RoleNames.Admin)]` | `GET Index` (active round, player count, average score, eligible questions); `POST Activate/{id}`; `POST Deactivate` |

- View models: `FeudIndexViewModel`, `FeudSlotViewModel` (name and points only when revealed), `FeudGuessInputModel` (`[Required][StringLength(100)]`), `FeudAdminIndexViewModel`.
- Views: `Views/Feud/Index`, `Views/FeudAdmin/Index`, with CSS isolation files and nav links. Hidden answers are never written into the HTML.

## 5. API: `POST /api/v1/feud/guesses`

`FeudApiController : ControllerBase`, `[Authorize]`, `[ValidateAntiForgeryToken]` (the token goes in the `RequestVerificationToken` header).

Request:

```json
{ "questionId": 7, "guess": "pepperoni pizza" }
```

Response:

```json
{
  "outcome": "revealed",
  "message": "Pizza is on the board for 9 points.",
  "questionId": 7,
  "slotCount": 4,
  "revealed": [ { "rank": 1, "name": "Pizza", "points": 9, "foundByYou": true } ],
  "strikes": 1,
  "maxStrikes": 3,
  "score": 9,
  "isComplete": false
}
```

- **Status codes:**
  - 200: the guess was processed
  - 400: invalid guess, or missing token
  - 401: not signed in
  - 404: no active round, or the wrong question
  - 409: the game is already finished
- **Never returned:** user IDs, response texts, other players' guesses, totals, or any count below 5.

## 6. JavaScript: `wwwroot/js/feud-game.js`

Progressive enhancement: the form also works without JS.

1. Catch the form's submit and send a `fetch` POST with the token header.
2. Reveal a slot or add a strike, and update the score.
3. Announce the result through `aria-live`.
4. Clear the input and focus it again.
5. When the game ends, reveal the rest of the board, disable the form, and focus the game-over heading.
6. Show errors in `role="alert"`.

The script makes no game decisions; everything comes from the server's reply.

## 7. Accessibility

- **Board:** an `<ol>` whose slots contain full text ("Answer 3: hidden").
- **Labels and headings:** a labeled input, one `<h1>`, headings in order.
- **Keyboard:** native controls only, deliberate focus moves, and the visible focus ring from `site.css`.
- **Screen readers:** a polite `aria-live` status region, plus `role="alert"` for errors.
- **Not color alone:** ✓/✗ glyphs together with text.
- **Colors:** only `site.css` variables; contrast checked in light and dark mode.
- **Layout:** `prefers-reduced-motion`, 44px targets, 200% zoom, phone width.

## 8. Privacy

- Only categories with at least 5 responses appear on the board, and smaller ones are never hinted at.
- Totals are never shown, which prevents inferring the hidden remainder by subtraction.
- Response texts are used only on the server for matching and never sent to the browser.
- **Documented leak:** a guess that exactly matches a response text shows that this wording is in a category of at least 5. It never shows who wrote it.
- Players see only their own guesses.
- **Don't spoil the board:** the beach question ("Name something people bring to the beach.") has 5 categories with responses, so A8 also lists it as eligible for the Ordering Game. **It must not be activated in the Ordering Game while it is used for Feud**, because the A8 result page reveals its top-5 order. This is an operating rule for admins and is not enforced in code (decided in step 2).

## 9. Build order (stop after each step)

| # | Step | Verify |
|---|---|---|
| 0 | Save this plan; create `docs/A10-ai-log.md` | Read both |
| 1 | `PrivacyRules.MinimumGroupSize`; A9 uses it | `dotnet build`; A9 still hides Tacos (4) |
| 2 | Seed: about 10 users and 1 new question | Restart; per-category counts (psql) |
| 3 | Entities and DbContext; Daniel runs `dotnet ef migrations add AddFeudGame` | Build; review `Up`/`Down`; `\d "FeudAttempts"`; `__EFMigrationsHistory` |
| 4 | `FeudService` and the `take` parameter | Build; A8 board still has 5; check `Normalize` by hand |
| 5 | `FeudAdminController` and view | Admin activates; a user gets Access Denied; an ineligible id is rejected |
| 6 | `FeudController` and view, tested with JS off | Reveal, strike, duplicate, 3 strikes, refresh doesn't resubmit, no replay, no answers in view-source, a changed `QuestionId` is rejected |
| 7 | API endpoint | 401, 400 (token or empty guess), 404, 409; JSON contains no IDs or response text |
| 8 | JS | `node --check`; a keyboard-only game; fetch calls, not reloads; clean console |
| 9 | Accessibility pass | VoiceOver, Lighthouse/axe, contrast in both modes, reduced motion, zoom, mobile |
| 10 | Nav, README (including the matching leak), AI log | Links work for each role |
| 11 | *(Optional)* Feud leaderboard | Only after 1–10 work |
