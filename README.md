# CS3550-SurveySays-webSlingers

## Survey Says

Survey Says is an ASP.NET Core MVC web application created for CS 3550 Web Software Development I at the University of Utah.

The current version demonstrates MVC structure, HTTP request and response flow, form processing, model binding, ViewModels, client-side and server-side validation, accessibility, ASP.NET Core Identity, role-based authorization, Entity Framework Core, PostgreSQL persistence, Google sign-in, user-owned database records, question-management workflows, and production deployment to AWS EC2. Assignment 6 adds site-wide dark mode, a restyled Demographics edit page, a responsive Spin and Spell dashboard, and an encyclopedia article on CSS and responsive layout. Assignment 7 adds survey responses, AI-assisted categorization of those responses with the Groq API, and an in-memory approval workflow for the AI's proposals. Assignment 8 adds an Ordering Game with an admin area, a `GameAttempt` table, JavaScript for sorting and filtering on the admin pages, EF Core migrations, and two new encyclopedia articles (Migrations, and the DOM and JavaScript). Assignment 9 adds an administrator-only Demographic Insights dashboard, read-only versioned JSON endpoints, interactive Chart.js visualizations, combined demographic filters, small-group suppression, development-only Swagger documentation, and two new encyclopedia articles. Assignment 10 adds Survey Feud, a Family Feud-style game in which signed-in players guess the most popular answer categories of one administrator-chosen question, with an admin page, a versioned JSON guess endpoint, the AddFeudGame migration, JavaScript that enhances a form that already works without it, and an accessibility audit.

## Team

**Team Name:** Web Slingers

**Team Members:**

- Daniel Endara Guarderas
  - UID: u1616359
  - GitHub: https://github.com/SKYLEX843
  - Domain: https://surveysayshub.com

- Prameswara Wardhana
  - UID: u1558647
  - GitHub: https://github.com/thebambeh
  - Domain: https://surveysayspram.com

Each student deploys Survey Says individually using their own AWS EC2 instance, Elastic IP, domain, PostgreSQL database, and Google OAuth configuration. The team collaborates on the shared application and encyclopedia articles.

## Description

Survey Says is an ASP.NET Core MVC application designed to support demographic information, survey questions, survey responses, answer categorization, the Ordering Game, and aggregate demographic analysis.

Assignment 1 created the initial ASP.NET Core MVC walking skeleton, navigation, informational pages, HTTP request-flow material, accessible HTML structure, and shared project organization.

Assignment 2 added an interactive demographics feature using a ViewModel, model binding, validation, form processing, accessible form controls, and Post-Redirect-Get behavior.

Assignment 3 deployed the application to production Linux servers on AWS EC2 using Nginx, Kestrel, systemd, HTTPS, DNS, and Elastic IPs. It also added encyclopedia material explaining how a request reaches the deployed ASP.NET Core application and how the application is published.

Assignment 4 added ASP.NET Core Identity, PostgreSQL-backed user accounts, roles, authentication, authorization, Google login, and an encyclopedia article explaining authentication, authorization, and ASP.NET Core Identity.

Assignment 5 moves application-owned data into PostgreSQL through Entity Framework Core. Demographic information is now stored separately for each authenticated user rather than in shared static memory. Users with the `user` role can create and manage their own survey questions, while administrators can review questions, manage approval state, view system-wide information that is authorized for administrators, and use an Admin Dashboard. Newly created local and Google accounts are automatically assigned the `user` role.

Assignment 6 focuses on CSS and responsive design. It adds site-wide light and dark modes, restyles the Demographics edit page with Bootstrap and CSS isolation, and builds the Spin and Spell game dashboard three ways: raw HTML, visual styling only, and a fully responsive CSS Grid and Flexbox layout. It also adds an encyclopedia article explaining CSS, dark mode, responsive layout, accessibility, and testing with browser developer tools.

Assignment 7 lets signed-in users answer approved questions in their own words and lets administrators group those free-text answers into canonical categories with the help of a remote AI service (Groq). The AI only proposes categories; nothing is saved to the database until an administrator approves the proposal.

Assignment 8 adds the Ordering Game: an administrator activates one approved question, and each signed-in user ranks that question's five most common answer categories once. The server scores the attempt, saves it in the new `GameAttempt` table, and a leaderboard totals scores. The project also moves from `EnsureCreated` to EF Core migrations, and the admin pages gain JavaScript for sorting a table and filtering a `<select>`.

Assignment 9 lets administrators explore aggregate demographic counts and categorized survey responses by country, age range, and education level. The dashboard uses JavaScript and the Fetch API to update charts without reloading the page.

Assignment 10 adds Survey Feud, a game in which signed-in players guess the most popular answer categories of one administrator-chosen question.

## Current Pages

- Home — public
- About — public
- Privacy — public
- My Demographics — any authenticated user can view and edit their own information
- View another user's demographics — admin only
- Answer Questions — any authenticated user (lists approved questions they have not answered yet)
- Answer a Question — any authenticated user, once per question
- My Questions — user role
- Propose a Question — user role
- Edit Question — user role for their own unapproved questions
- Review Questions — admin only
- Admin Dashboard — admin only
- AI Categorization dashboard — admin only
- Categorize Responses — admin only
- Review AI Proposal (Approve) — admin only
- Ordering Game — any authenticated user (active board, completed result, or unavailable message)
- Ordering Game Leaderboard — any authenticated user
- Ordering Game Admin (dashboard, Review, Activate, Inactivate) — admin only
- Survey Feud — any authenticated user (active board, finished game, or "no round" message)
- Survey Feud Admin (dashboard, Activate, Deactivate) — admin only
- Demographic Insights — admin only
- Swagger UI (`/swagger/index.html`) — development environment only; the Demographic Insights API still requires the admin role, and the Survey Feud API requires sign-in
- Web Encyclopedia — any authenticated user
  - Form Processing
  - HTTP Cycle
  - How a Web Request Reaches an ASP.NET Core Application
  - Overview of Publishing Steps
  - Authentication, Authorization, and ASP.NET Core Identity
  - CSS, Layout, and Responsive Design
  - Entity Framework Core Migrations
  - The DOM and JavaScript
  - ASP.NET Core APIs and JSON
  - JavaScript, Fetch API, and Chart.js
- Spin and Spell (any authenticated user; reached from the CSS article or by URL)
  - `/Encyclopedia/SpinOrSpellStarter` — raw HTML
  - `/Encyclopedia/SpinOrSpellStyleOnly` — visual styling only
  - `/Encyclopedia/SpinOrSpell` — responsive layout
- Register / Login / Logout / Manage Account — ASP.NET Core Identity

## Technologies

- ASP.NET Core MVC
- .NET 10
- C#
- Razor / CSHTML
- HTML
- Bootstrap
- CSS
- CSS custom properties, `color-scheme`, and `light-dark()`
- CSS Grid and Flexbox
- CSS media queries
- ASP.NET Core CSS isolation
- JavaScript validation
- JavaScript and the DOM (`querySelector`, events, `createElement`)
- Fetch API, `async` and `await`, and JSON
- Chart.js 4.5.1
- ASP.NET Core Web API and versioned HTTP endpoints
- Swagger / OpenAPI (Swashbuckle.AspNetCore 11.0.1)
- EF Core migrations
- PostgreSQL array columns (`integer[]`)
- Git and GitHub
- ASP.NET Core Identity
- Entity Framework Core
- Npgsql Entity Framework Core provider
- PostgreSQL
- Google OAuth 2.0
- Groq API (OpenAI-compatible chat completions)
- `HttpClient` with typed clients and `IHttpClientFactory`
- `System.Text.Json`
- `IOptions<T>` configuration
- `IMemoryCache`
- AWS EC2
- Ubuntu Linux
- Nginx
- Kestrel
- systemd
- DNS
- AWS Elastic IP
- HTTPS / TLS
- Let's Encrypt
- Certbot
- SSH
- rsync

## Building and Running the Application

1. Clone the repository:

```bash
git clone https://github.com/SKYLEX843/CS3550-SurveySays-webSlingers.git
```

2. Enter the repository directory:

```bash
cd CS3550-SurveySays-webSlingers
```

3. Enter the application directory:

```bash
cd SurveySays
```

4. Make sure PostgreSQL is installed and running.

For example:

```bash
sudo service postgresql start
```

5. Configure the development PostgreSQL connection string using User Secrets:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=SurveySays;Username=postgres;Password=randomtext"
```

6. If Google sign-in is being tested locally, configure the Google OAuth credentials using User Secrets:

```bash
dotnet user-secrets set "Authentication:Google:ClientId" "YOUR_CLIENT_ID"
dotnet user-secrets set "Authentication:Google:ClientSecret" "YOUR_CLIENT_SECRET"
```

7. Configure the Groq API key and model using User Secrets (get a key from the Groq console; `YOUR_GROQ_MODEL_ID` is a model id from Groq's model list):

```bash
dotnet user-secrets set "Groq:ApiKey" "YOUR_GROQ_API_KEY"
dotnet user-secrets set "Groq:Model" "YOUR_GROQ_MODEL_ID"
```

8. Build the application:

```bash
dotnet build
```

9. Run the application:

```bash
dotnet run
```

10. Open the URL displayed in the terminal.

The application applies EF Core migrations at startup (`MigrateAsync`) and seeds the required roles, users, and initial application data.

- **New (empty) database:** nothing else to do. All migrations run in order.
- **Database created by an earlier assignment (with `EnsureCreated`):** first back it up, then run the one-time script **once**:

```bash
pg_dump -h localhost -U postgres -d SurveySays -F c -f surveysays-backup.backup
psql -h localhost -U postgres -d SurveySays -f Migrations/OneTimeSetup/RegisterInitialSchema.sql
```

The script records `InitialSchema` in `__EFMigrationsHistory` without re-creating tables. The next start applies `AddOrderingGame`. Never run the script on an empty database or on every deployment.

---

# Assignment 1 Features

## MVC Walking Skeleton

Assignment 1 established the basic ASP.NET Core MVC application structure.

The application demonstrates the relationship between:

- browser requests
- ASP.NET Core routing
- controllers and actions
- Razor Views
- shared layouts
- static files
- HTTP responses

The initial project also established the shared navigation and informational pages used by later assignments.

## Browser and HTTP Investigation

A browser request to an MVC endpoint follows a flow similar to:

```text
Browser
→ HTTP request
→ ASP.NET Core routing
→ Controller action
→ Razor View
→ Generated HTML response
→ Browser
```

For example, requesting an action such as:

```text
/Home/About
```

causes ASP.NET Core routing to select an action in `HomeController`.

The action returns a View, Razor executes the matching `.cshtml` file together with the shared layout, and ASP.NET Core sends the generated HTML to the browser.

The browser does not receive the C# controller code or the Razor source code. It receives the resulting HTML response.

Browser developer tools can be used to inspect:

- request URLs
- request methods
- HTTP status codes
- response headers
- generated HTML
- loaded CSS, JavaScript, and image resources
- redirects
- form submissions

## HTTP Request and Response Cycle

The application's HTTP Cycle encyclopedia material explains the following sequence:

1. The browser sends an HTTP request.
2. ASP.NET Core receives the request.
3. Routing determines the appropriate controller and action.
4. The controller executes application logic.
5. The controller may use a model or ViewModel.
6. The controller returns a Razor View or redirect.
7. Razor generates HTML.
8. ASP.NET Core returns an HTTP response.
9. The browser parses and renders the response.

---

# Assignment 2 Features

## Demographic ViewModel

The demographics form uses `DemographicViewModel` for data displayed by the form and submitted to the controller.

The ViewModel contains:

- required demographic information
- optional demographic information
- nullable values for unanswered optional questions
- enums for fixed-choice questions
- validation attributes where appropriate

The required core information is:

- Birth year
- Country
- Highest level of education completed

Other demographic questions are optional.

## Demographics Form

The Demographics Edit page allows authenticated users to enter or modify their own demographic information.

The form uses:

- `<fieldset>` and `<legend>` for related questions
- visible labels
- validation summaries
- field-level validation messages
- number controls
- text controls
- Boolean controls
- select controls
- a link to the Privacy page
- ASP.NET Core Form Tag Helpers
- browser-side validation scripts

## Raw HTML and Tag Helpers

The demographics feature demonstrates both ordinary HTML controls and ASP.NET Core Tag Helpers.

Ordinary HTML controls rely on the `name` attribute to match submitted values to ViewModel properties.

Tag Helpers used throughout the form include examples such as:

- `asp-for`
- `asp-items`
- `asp-validation-for`

The browser ultimately receives normal HTML regardless of whether the HTML was written manually or generated through Razor Tag Helpers.

## Model Binding

When the demographics form is submitted, the browser sends form control names and values to the server.

ASP.NET Core model binding creates a `DemographicViewModel` and matches submitted names to corresponding ViewModel properties.

For example:

```html
name="Country"
```

can be bound to:

```csharp
model.Country
```

The controller therefore receives a populated ViewModel instead of manually reading every value from the request.

## Validation

Validation is performed through Data Annotation attributes and additional application logic where needed.

Validation includes rules such as:

- Country is required.
- Country has length restrictions.
- Education level is required.
- Optional numeric fields must remain within valid ranges.
- Enum values must be valid.
- Birth year must be valid.
- Employment-history fields must agree with one another.

## Birth Year Validation

Birth year is checked so that:

- a value is supplied
- it is at least 1900
- it is not later than the current year

Validation failures are added to `ModelState`.

## Full-Time Employment Validation

Employment-related fields also use cross-field validation.

If the respondent indicates that they have held a full-time job, the number of full-time years must be supplied and be within the permitted range.

If the respondent indicates that they have not held a full-time job, the full-time-years field should remain blank.

## Valid and Invalid Submissions

If validation fails, the Edit View is returned with the submitted ViewModel so the user can correct the errors without losing their entered information.

For example:

```csharp
return View(model);
```

If validation succeeds, the application saves the information and redirects to the Demographics Index page.

For example:

```csharp
return RedirectToAction(nameof(Index));
```

The redirect follows the Post-Redirect-Get pattern and prevents an ordinary page refresh from re-submitting the previous POST request.

---

# Assignment 3 Deployment

Each student independently deploys Survey Says to their own AWS EC2 Ubuntu Linux server.

## Production Domains

### Daniel Endara Guarderas

https://surveysayshub.com

### Prameswara Wardhana

https://surveysayspram.com

## Production Request Path

The production request path is approximately:

```text
Browser
→ Domain / DNS
→ Elastic IP
→ AWS EC2
→ HTTPS / Nginx
→ Kestrel
→ ASP.NET Core
→ Authentication / Authorization
→ MVC Controller
→ Entity Framework Core / PostgreSQL when needed
→ Razor View
→ HTTP response
→ Browser
```

## AWS EC2

Each deployment runs on an AWS EC2 Ubuntu Linux instance.

The AWS security group permits the ports required by the course deployment:

- 22 — SSH
- 80 — HTTP
- 443 — HTTPS

The ASP.NET Core application's internal Kestrel port is not directly exposed to the public internet.

## Elastic IP and DNS

Each EC2 instance uses an AWS Elastic IP.

An Elastic IP provides a stable public address so the DNS record can continue pointing to the same server even if the EC2 instance is stopped and restarted.

Each student's domain has DNS configured to point to that student's own Elastic IP.

## ASP.NET Core Runtime

The production server uses the ASP.NET Core 10 runtime.

The installed runtime can be inspected with:

```bash
dotnet --info
```

## Publishing

The application can be published in Release configuration with:

```bash
dotnet publish SurveySays/SurveySays.csproj -c Release
```

The publish output is created under the project's Release publish directory.

Published files are transferred to EC2 using SSH and `rsync`.

Production-only configuration such as `appsettings.Production.json` is stored on the production server and is not committed to the repository.

## systemd

The ASP.NET Core application runs as a Linux `systemd` service.

Useful commands include:

```bash
sudo systemctl start surveysays
sudo systemctl stop surveysays
sudo systemctl restart surveysays
sudo systemctl status surveysays
```

Logs can be inspected using:

```bash
sudo journalctl -u surveysays -n 100 --no-pager
```

The service keeps the application running independently of an SSH session and can start automatically when the server boots.

## Nginx

Nginx acts as the public-facing reverse proxy.

It receives HTTP and HTTPS requests and forwards them internally to Kestrel, which hosts the ASP.NET Core application.

Using Nginx allows the public web server to handle standard ports and HTTPS while the ASP.NET Core application remains behind the reverse proxy.

## HTTPS

HTTPS is configured using:

- TLS
- Let's Encrypt
- Certbot
- Nginx

HTTPS encrypts communication between the browser and the server and allows the browser to validate the certificate associated with the application's domain.

## Updating the Production Application

Once the EC2 instance, DNS, HTTPS, Nginx, PostgreSQL, and systemd service have already been configured, an ordinary code deployment consists primarily of:

1. Publish a new Release build.
2. Transfer the new published files to EC2.
3. Preserve production configuration files.
4. Restart the `surveysays` service.
5. Verify the production site.

The infrastructure does not need to be rebuilt every time application code changes.

Since Assignment 8, database changes are applied by EF Core migrations when the application starts, so production data is kept. Back up the database before deploying a release that contains a new migration. The one-time `RegisterInitialSchema.sql` script is run once per existing database, never on every deployment.

---

# Assignment 4 Features

## ASP.NET Core Identity

Survey Says uses ASP.NET Core Identity to manage:

- registration
- login
- logout
- passwords
- authentication cookies
- account management
- roles
- external Google authentication

`ApplicationUser` extends ASP.NET Core Identity's user type.

`ApplicationDbContext` extends the Identity database context so Identity information and application data can be accessed through Entity Framework Core.

Identity's scaffolded Razor Pages are located under:

```text
Areas/Identity/
```

They provide pages such as:

- Register
- Login
- Logout
- account Profile
- other account-management functionality

The shared `_LoginPartial.cshtml` displays the correct login/register or account/logout controls depending on whether a user is authenticated.

## Authentication

Authentication answers:

```text
Who are you?
```

After login, ASP.NET Core Identity associates the request with the authenticated user's identity.

Controllers and Views can access information about the current user through the request's `User` object and Identity services.

## Authorization

Authorization answers:

```text
What are you allowed to do?
```

Authentication alone does not automatically grant every permission.

Survey Says uses authorization attributes and role checks to protect actions and UI features.

Examples include:

```csharp
[Authorize]
```

and:

```csharp
[Authorize(Roles = RoleNames.Admin)]
```

Role-specific navigation visibility improves usability, while controller authorization remains the actual server-side security boundary.

## Google Login

Survey Says supports Google external authentication.

Google credentials are stored outside source control.

Development credentials use User Secrets.

Production credentials are stored using production configuration on the student's EC2 server.

Each production deployment uses OAuth configuration matching that student's production domain.

Assignment 5 extends the original Google-login behavior so that when a Google account creates a new local Survey Says account for the first time, the new account is automatically assigned the `user` role.

## Authentication and Authorization Encyclopedia Article

The page:

```text
/Encyclopedia/AuthenticationAuthorization
```

explains:

- authentication
- authorization
- ASP.NET Core Identity
- roles
- middleware
- authentication cookies
- role-based access
- which Identity features are handled by the framework
- which authorization rules must be written manually by the application

The article includes diagrams illustrating authentication, Identity components, and application access rules.

---

# Assignment 5 Features

## Entity Framework Core and PostgreSQL

Assignment 5 moves application data from temporary system-wide memory into PostgreSQL through Entity Framework Core.

The application now uses EF Core to work with normal C# objects while EF Core performs the mapping between the objects and relational database records.

Important concepts demonstrated by the assignment include:

- Object-Relational Mapping
- entities
- `DbContext`
- `DbSet`
- LINQ
- primary keys
- foreign keys
- navigation properties
- change tracking
- `Add`
- `Remove`
- `SaveChanges`
- user ownership
- CRUD operations

## ApplicationDbContext

`ApplicationDbContext` represents the application's connection to the database through Entity Framework Core.

In addition to ASP.NET Core Identity tables, it exposes application data through `DbSet` properties, including:

- Demographics
- Questions

The context is used by controllers and initialization code to query and update database records.

## User-Owned Demographics

Demographic information is no longer stored as one shared static record.

Each authenticated user can have their own database-backed demographic record.

The `Demographic` database entity contains:

- a primary key
- `UserId`
- a relationship to `ApplicationUser`
- the demographic fields that should be persisted

A unique index on the demographic `UserId` ensures that an account has at most one demographic record.

## Demographic ViewModel and Database Entity

The application keeps the database entity separate from the form ViewModel.

The form uses:

```text
DemographicViewModel
```

while PostgreSQL persistence uses:

```text
Demographic
```

The controller manually maps data between the two.

This prevents ownership information and database identifiers from being trusted simply because they were submitted by a browser.

## Demographic Ownership

Any authenticated user can:

- view their own demographic information
- create their own demographic information
- edit their own demographic information

An administrator can additionally view another user's demographic information.

The controller obtains the current user's Identity ID from the authenticated request rather than accepting an ownership ID from the submitted demographics form.

This prevents one user from changing a form value to overwrite another user's record.

## Demographics Navigation

The demographics link is not placed directly in the main navigation.

Authenticated users can reach their demographic information through the Identity Profile page using the:

```text
View my demographic information
```

link.

From the demographics page, the user can choose:

```text
Edit demographic information
```

to modify their own record.

## Question Entity

Questions proposed by users are persisted through the `Question` entity.

A question includes:

- `Id`
- `Prompt`
- `QuestionType`
- `Status`
- `AuthorId`
- `Author`
- `ReviewerId`
- `Reviewer`
- `RejectionReason`
- `RejectionNote`
- `CreatedAtUtc`
- `UpdatedAtUtc`
- `ReviewedAtUtc`

## Question Types

The defined question types are:

- Freeform
- MultipleChoice
- TrueFalse
- SelectAllThatApply

Assignment 5 currently uses Freeform questions.

## Question Status

A question may have one of the following statuses:

- Draft
- Pending Approval
- Approved
- Rejected

The user interface displays the status of each submitted question.

## Normal User Question Management

Accounts with the `user` role can manage their own questions.

Users can:

- create a question
- list their own questions
- edit their own unapproved questions
- submit a Draft question for review
- delete their own question while it is in Draft status

A normal user cannot edit or manipulate another user's question simply by changing an ID in a URL or form submission.

The controller checks both:

- authorization
- ownership

Approved questions are controlled by administrator permissions rather than ordinary user permissions.

## Question ViewModels

Question forms use ViewModels instead of binding directly to database entities.

Normal question creation/editing uses a ViewModel that exposes only the information the user is allowed to provide.

Administrator review uses a separate review ViewModel containing the fields administrators need for question-review operations.

Ownership IDs and other sensitive database-controlled values are not trusted from normal user form submissions.

## Administrator Question Management

Administrators have a separate question-management interface.

The administrator can:

- view all questions in the system
- see who proposed each question
- see question status
- edit questions
- approve questions
- reject questions
- provide a rejection reason
- provide a rejection note where appropriate
- update review information

Approval state is enforced by server-side authorization and is not based only on whether an HTML control happens to be visible.

## Roles

The current application uses two roles:

```text
admin
user
```

Role names are centralized through `RoleNames.cs`.

The application intentionally also contains a roleless authenticated account to demonstrate the difference between authentication and role membership.

## Seeded Accounts

The database seed process creates the following accounts:

| Account | Role |
| --- | --- |
| `admin@surveysays.org` | admin |
| `jim@surveysays.org` | user |
| `jess@surveysays.org` | user |
| `rando@rando.com` | no role |
| `sample01@surveysays.org` to `sample23@surveysays.org` | user (added in Assignments 7, 8, and 10 from `SeedData/seed-responses.json`) |

All seeded accounts use:

```text
xyzzy123
```

as the assignment password.

The `rando@rando.com` account is intentionally authenticated without belonging to either application role.

## Initial Question Data

The database is seeded with questions belonging to Jim and Jess.

The initial data includes approved and unapproved questions so that:

- normal users can immediately see their own question lists
- administrators can immediately test the Review Questions interface
- question status behavior can be demonstrated without manually creating every record

## Default Role for New Accounts

The default role for newly created accounts is:

```text
user
```

This applies to both account creation paths.

### Normal Identity Registration

After Identity successfully creates a new local account, the application assigns that account the `user` role through `UserManager`.

### First-Time Google Login

When a Google user signs in for the first time and a corresponding local Identity account is created, the application also assigns that new account the `user` role.

Handling both paths is necessary because normal registration and external login create accounts through different Identity workflows.

## Current Access Rules

| Part of System | Access |
| --- | --- |
| Login / Register / Front Page / Privacy / About | Anyone |
| Encyclopedia | Any authenticated user |
| View/edit own demographics | Any authenticated user |
| View another user's demographics | Admin only |
| Create/list own unapproved questions | User role |
| Edit/delete unapproved questions | User role |
| Edit/delete approved questions | Admin only |
| Approve/unapprove questions | Admin only |
| Answer approved questions (once each) | Any authenticated user |
| Categorize responses with AI, approve or reject proposals | Admin only |
| Play the Ordering Game, view the Leaderboard | Any authenticated user |
| Activate or inactivate the game question, Review, game statistics | Admin only |
| Play Survey Feud (once per question) and its guess API (`POST /api/v1/feud/guesses`) | Any authenticated user |
| Activate or deactivate the Survey Feud question, round statistics | Admin only |
| Demographic Insights dashboard and aggregate API endpoints | Admin only |
| Swagger UI | Development environment only |

The application distinguishes between:

- anonymous users
- authenticated users
- users with the `user` role
- users with the `admin` role
- ownership of individual database records

For example, Rando is authenticated and may therefore access the Web Encyclopedia and their own demographics, but Rando does not have the `user` role and therefore cannot use the normal question-management functionality.

## Navigation

The shared navigation changes according to authentication and role.

Public navigation includes:

- Home
- About
- Privacy

Authenticated users can see:

- Web Encyclopedia
- Answer Questions (Assignment 7)
- Ordering Game (Assignment 8; the page links to the Leaderboard)
- Survey Feud (Assignment 10)

Users in the `user` role can see:

- My Questions

Administrators can see an:

```text
Administrator Tools
```

dropdown containing:

- Review Questions
- Admin Dashboard
- AI Categorization (Assignment 7)
- Ordering Game Admin (Assignment 8)
- Survey Feud Admin (Assignment 10)
- Demographic Insights (Assignment 9)

The demographics link is available from the authenticated user's Identity Profile page.

## Admin Dashboard

The Admin Dashboard is restricted to administrators.

It displays users with their assigned roles, number of responses, games played, and total game score. Clicking a column heading sorts the table with JavaScript (`user-table-sort.js`).

It also provides a database-reset operation intended for testing.

The reset process:

1. receives a POST request
2. uses anti-forgery protection
3. asks for browser confirmation before submission
4. deletes the database
5. recreates the database
6. reseeds required users, roles, and application data

The application signs out the current administrator after the reset so the browser does not continue using authentication information associated with an Identity record that was deleted during the database recreation.

## Database Initialization and Seeding

`DbInitializerAndSeeder.cs` is responsible for initializing the application database and seed data.

Since Assignment 8 the project applies migrations:

```csharp
await context.Database.MigrateAsync();
```

(`EnsureCreatedAsync` was used through Assignment 7.)

The seed process creates missing:

- roles
- users
- role assignments
- initial question data

without intentionally creating duplicate seed records every time the application starts.

Assignment 7 adds sample users, extra approved questions, categories, responses, and assignments loaded from `SeedData/seed-responses.json`. Seeding is checked per question, so new seed questions are added to an existing database without duplicating old ones.

Schema changes are made with new migrations instead of recreating the database.

---

# Assignment 6 Features

## Site-Wide Dark Mode

`wwwroot/css/site.css` defines the site's colors once, as CSS variables on `:root`, and uses `color-scheme: light dark` with `light-dark()` so the browser picks the correct value for the visitor's system setting.

Bootstrap 5.3's own `--bs-*` color variables are mapped to those site variables so Bootstrap components follow the same light or dark mode. The navigation bar, links, focus rings, and form controls are adjusted so they remain readable in both modes. `_Layout.cshtml.css` also uses the site variables for footer links and borders.

## Demographics Edit Page

The Demographics Edit page was restyled using both Bootstrap classes and personal CSS.

Bootstrap provides the cards, grid (`row`, `col-12 col-md-6`), form classes, alert, badge, buttons, and flex utilities.

`Views/Demographics/Edit.cshtml.css` is a CSS isolation file that adds personal improvements, including:

- a fixed, low-contrast gradient background
- a header with an accent bar and an "eyebrow" label
- translucent, rounded, theme-aware cards with a hover lift
- section titles styled as card headers
- bold labels and taller, rounded inputs
- a sticky Save/Cancel action bar
- a readable Cancel button in dark mode
- reduced-motion support

Because tag helpers generate labels, inputs, selects, and links without the isolation scope attribute, `::deep` is used for those elements. The page works in both light and dark mode because every color comes from the site variables.

## Spin and Spell Dashboard

The provided Spin and Spell HTML is used unchanged on three pages:

| Page | Purpose |
| --- | --- |
| `/Encyclopedia/SpinOrSpellStarter` | Raw HTML with no CSS |
| `/Encyclopedia/SpinOrSpellStyleOnly` | Manual visual styling only: no Bootstrap classes, Grid, or Flexbox |
| `/Encyclopedia/SpinOrSpell` | Visual styling plus a responsive Grid and Flexbox layout |

### Style Only

`SpinOrSpellStyleOnly.cshtml.css` gives the game a navy and gold game-show look. The header image is hidden and the marquee is drawn as a CSS background. It styles phrase tiles, letter buttons, the wheel, score cards, the leaderboard, the game log, and the ad panel.

Letter feedback does not depend on color alone: a correct letter shows a check mark, and an incorrect letter shows a cross, a strikethrough, and a dashed border. Buttons have visible focus outlines, and the pulsing Spin button is disabled when the visitor prefers reduced motion.

### Responsive Layout

`SpinOrSpell.cshtml.css` is mobile first. The base rules produce a one-column phone layout, and `min-width` media queries add layouts as space becomes available:

| Display | Rule | Columns |
| --- | --- | --- |
| Phone | Base rules | 1 |
| Tablet | `min-width: 576px` | 2 |
| Monitor | `min-width: 992px` | 3 |
| Large monitor | `min-width: 1399px` | 4 |
| Widescreen | `min-width: 1800px` | 5 |

CSS Grid with named `grid-template-areas` arranges the ten major regions of the dashboard. Flexbox arranges the contents inside each panel, such as the letter buttons, phrase tiles, and score cards. The HTML never changes between layouts.

At 850px wide, the base rules and the 576px rules apply, and the 992px, 1399px, and 1800px rules do not, so the dashboard uses two columns.

### Images

Spin and Spell images are in `wwwroot/images/SpinOrSpell/`:

- `wheel.png`
- `byte-bites.png`
- `marquee-accent.png`

## CSS and Layout Encyclopedia Article

The page:

```text
/Encyclopedia/CssLayout
```

explains:

- the purpose of CSS: style and layout
- responsive layout
- `id` and `class` attributes
- dark mode with `color-scheme` and `light-dark()`
- the dark and light edits to the Demographics page
- how the Demographics edit page uses Bootstrap and personal CSS
- personal styling of the Spin and Spell dashboard
- how Grid and Flexbox make the dashboard respond to different display sizes
- accessibility and user preferences
- testing and refinement with browser developer tools

The article links to the three Spin and Spell pages and to the Demographics edit page.

---

# Assignment 7 Features

Assignment 7 lets signed-in users answer approved survey questions in their own words, and lets an administrator group those free-text answers into canonical categories with the help of a remote AI service (Groq). The AI only **proposes** categories; nothing is written to the database until an administrator approves.

## New Pages

- **Answer Questions** (`/Responses`, any signed-in user): lists approved questions the user has not answered, each linking to a page with a text box. A second list, "Your answers", shows what the user has already submitted (an extra feature beyond the assignment).
- **AI Categorization** (`/Categorization`, admin only, under Administrator Tools):
  - Dashboard listing approved questions with total responses, number of categories, and number of categorized responses.
  - **Categorize** page: the question, its existing categories, its uncategorized responses, an optional box for extra AI instructions, and a "Send for Categorization" button.
  - **Approve** page: the proposed categories, which responses go into each, whether each category is existing or new, and Approve / Reject buttons.

## New Database Tables

| Table | Purpose |
|---|---|
| `Response` | One user's answer to one question. A unique index on (UserId, QuestionId) allows one answer per user per question. |
| `CanonicalCategory` | A category that belongs to one question. A unique index on (QuestionId, Name) prevents duplicate names within a question. |
| `ResponseCategoryAssignment` | Links one response to one category. A unique index on ResponseId means a response has at most one approved category, while a category can hold many responses. |

Categories and responses are separate tables so a category name is stored once. Renaming or merging a category changes one row instead of every response, and a typo in one response cannot create a second spelling of the same category. The rule that a response may only be assigned to a category of the *same* question cannot be expressed as a simple foreign key, so it is checked in code when a proposal is approved.

## Seed Data

`SeedData/seed-responses.json` is read by `DbInitializerAndSeeder` and creates ten sample users (`sample01@surveysays.org` through `sample10@surveysays.org`, password `xyzzy123`, role `user`), three approved questions, their categories, 32 responses, and 11 pre-existing category assignments. The administrator's "Reset database" button deletes the database and reseeds it from this file. The main accounts (`admin`, `jim`, `jess`, `rando`) keep their previous roles and passwords. `sample10@surveysays.org` has answered no questions, which is convenient for testing the Answer Questions pages.

## Duplicate Answers

A user can answer a question only once. This is enforced three ways: the Index page hides answered questions, the Create actions (GET and POST) check on the server whether the user already answered (so a hand-crafted HTTP request is also rejected), and a unique database index catches the rare case where two requests arrive at the same moment.

## How a Categorization Request Works

1. The administrator clicks "Send for Categorization".
2. `CategorizationController` loads, from the database (not from the browser), the question, its existing category names, and only the uncategorized responses, capped at `Groq:MaxResponsesPerRequest` per request (default 40).
3. `GroqCategorizationService` (a typed `HttpClient`) sends an HTTPS `POST` to Groq's `chat/completions` endpoint with an `Authorization: Bearer` header holding the API key, a system prompt, and the data as JSON. `response_format` is set to `json_object` and `max_completion_tokens` limits the length of the answer.
4. The reply is parsed in two steps: first Groq's envelope (`choices[0].message.content`), then the JSON the model wrote inside that text, into C# objects.
5. `CategorizationProposalBuilder` validates the result (see below) and produces a proposal.
6. The proposal is stored in `IMemoryCache` under `categorization:{proposalId}` (a `Guid.NewGuid().ToString("N")`) for 20 minutes, together with the administrator's ID, and the browser is redirected to the Approve page.
7. **Approve** revalidates everything against the database and saves all assignments in one `SaveChanges`, then removes the cache entry. **Reject** only removes the cache entry.

## Why We Do Not Trust the AI's Output

The model's answer is treated as untrusted input, like form data:

- Response IDs that were not in the request are ignored, so the AI cannot touch another question's responses.
- A response placed in several categories is kept only in the first one.
- Category names are trimmed, must be 1-100 characters, and are matched case-insensitively to existing categories so no duplicates are created.
- Invalid JSON, an empty answer, or an answer cut off by the token limit (`finish_reason == "length"`) produce a friendly error and change nothing.
- On approval, the controller checks again that the question is still approved, every response belongs to the question and is still uncategorized, and every existing category still exists. If anything changed, nothing is saved.
- The prompt tells the model that response text is data, not instructions, which limits prompt-injection attempts from user-submitted text.

## Why IMemoryCache

The proposal must not touch the database before approval, and a proposal is only useful for a short time. A memory cache with a 20-minute expiry holds it without schema changes or cleanup jobs. The trade-off is that proposals are lost if the application restarts or the entry expires; that is treated as a normal condition (the administrator is told the proposal expired and can ask again). Only the administrator who created a proposal can view or approve it.

## Error Handling

The service returns a result object instead of throwing for expected problems: missing configuration, HTTP 401/403 (bad key), HTTP 429 (rate limit, using the `Retry-After` header when present), other HTTP errors, timeouts, network failures, truncated answers, and malformed JSON. Each becomes a message on the dashboard or Categorize page.

## Configuration

The Groq settings live in the `Groq` configuration section: `ApiKey` and `Model` are required; `BaseUrl`, `MaxCompletionTokens`, `Temperature`, `MaxResponsesPerRequest`, and `TimeoutSeconds` have defaults. In development they come from User Secrets; in production from `appsettings.Production.json` on the server. Neither the key nor that file is committed to source control.

```bash
dotnet user-secrets set "Groq:ApiKey" "YOUR_GROQ_API_KEY"
dotnet user-secrets set "Groq:Model" "YOUR_GROQ_MODEL_ID"
```

## Upgrading an Existing Database

*(Superseded by Assignment 8: databases are now upgraded with migrations; see the Assignment 8 section.)* `EnsureCreatedAsync` does not add new tables to a database that already exists. To pick up the Assignment 7 tables, drop the database once (locally: `psql -U postgres -h localhost -c 'DROP DATABASE "SurveySays" WITH (FORCE);'`) and start the application, which recreates and reseeds it.

## Assignment 7 Files

- `Models/DbModels/Response.cs`, `CanonicalCategory.cs`, `ResponseCategoryAssignment.cs` - the new entities.
- `Models/Categorization/CategorizationProposal.cs` - the in-memory proposal stored in the cache.
- `Models/ViewModels/ResponseIndexViewModel.cs`, `ResponseCreateViewModel.cs`, `CategorizationViewModels.cs` - view models.
- `Controllers/ResponsesController.cs` - answering questions.
- `Controllers/CategorizationController.cs` - dashboard, Categorize, Approve, Accept, Reject.
- `Service/GroqOptions.cs`, `IAiCategorizationService.cs`, `GroqCategorizationService.cs` - the remote AI call.
- `Service/CategorizationProposalBuilder.cs` - validation of the AI's answer.
- `Views/Responses/` and `Views/Categorization/` - pages, each with a CSS-isolation file.
- `SeedData/seed-responses.json` - sample users, questions, categories, responses, and assignments.

---

# Assignment 8 Features

## Assignment 8: Ordering Game, JavaScript, and EF Core Migrations

Assignment 8 adds a game in which each signed-in user ranks the five most common answer categories of one question, an admin area to choose which question is active, JavaScript that improves the admin pages, and EF Core migrations replacing `EnsureCreated`. The previous work is tagged `v7-AIAPI`.

### The Ordering Game

- **Play** (`/OrderingGame`, any signed-in user): shows one of three things: the active board, the user's completed result, or a message that no game is available.
- **Board:** five categories in a shuffled order that is never already solved. The user moves them up or down and presses Submit. Category counts are never sent to the browser.
- **Scoring:** the correct order is the five categories with the most assigned responses (ties broken by category name, then id). Score is the number of categories placed in the correct position (0 to 5).
- **Submit** (`POST /OrderingGame/Submit`): the server checks that the user is signed in, that the question is still active, that the user has not already played, and that exactly five distinct IDs from the correct set were sent. It computes the correct order itself, scores, and saves one `GameAttempt`. The browser is never trusted.
- **Result:** shows the user's order, the correct order, each row marked correct or incorrect with text and a symbol (not color alone), and the score.
- **Leaderboard** (`/OrderingGame/Leaderboard`): top players by total score, with ties sharing a rank. Players are shown by the part of their email before `@`.

### Ordering Game Admin

Under Administrator Tools, **Ordering Game Admin** (`/OrderingGameAdmin`, admin only):

- Shows the active question with the number of players, the average score, and a 0-to-5 score distribution, plus an **Inactivate** button.
- Lists eligible questions in a `<select>` with a JavaScript filter box. A question is eligible if it is approved, has never been activated, and has at least five categories with responses.
- **Review** shows the question, its top-five categories with counts, and an **Activate** button. Activating inactivates any current question inside one transaction. A filtered unique index guarantees at most one active question.

### New Database Table: `GameAttempt`

| Column | Type | Notes |
| --- | --- | --- |
| `Id` | int | Primary key |
| `PlayerId` | string | Foreign key to `AspNetUsers` |
| `QuestionId` | int | Foreign key to `Questions` |
| `OrderedCategoryIds` | `integer[]` | The player's order |
| `CorrectCategoryIds` | `integer[]` | Snapshot of the correct order when played |
| `Score` | int | 0 to 5 |
| `CompletedAtUtc` | timestamp | When the attempt was saved |

A unique index on (`PlayerId`, `QuestionId`) allows one attempt per player per question. `Question` gained `IsOrderingGameActive` and `OrderingGameActivatedAtUtc`. Names, text, and ownership are not duplicated into the attempt; they are read through the foreign keys.

### Migrations

- Added `InitialSchema` (the full schema through Assignment 7) and `AddOrderingGame` (two `Questions` columns, `GameAttempts`, three indexes).
- `DbInitializerAndSeeder` now calls `MigrateAsync()` instead of `EnsureCreatedAsync()`.
- **Existing databases:** `Migrations/OneTimeSetup/RegisterInitialSchema.sql` records `InitialSchema` in `__EFMigrationsHistory` so it is not run against tables that already exist. Run it **once** per existing database (development and production), after a backup, and never on an empty database or on every deployment.
- Only one partner generated `InitialSchema`; the other pulls it. Future model changes get a new, descriptively named migration committed with the model change.
- The seeder now seeds per question, so the new "What is your favorite food?" question and users `sample11` to `sample13` are added to existing databases without duplicating anything.

### JavaScript

- `wwwroot/js/ordering-game.js`: moves categories up and down, renumbers them, and announces changes in an `aria-live` region.
- `wwwroot/js/ordering-admin.js`: filters the question `<select>` by rebuilding its options. When nothing matches it inserts a disabled "No approved questions match your filter." option, and removes it when matches return.
- `wwwroot/js/user-table-sort.js`: sorts the admin dashboard users table by clicking a column heading (text with `localeCompare`, numbers with `Number`) and sets `aria-sort`.

The admin dashboard users table now also shows each user's response count, games played, and total score.

### New Encyclopedia Pages

- **Entity Framework Core Migrations**
- **The DOM and JavaScript**

### Assignment 8 Files

- `Models/DbModels/GameAttempt.cs`, `Models/ViewModels/OrderingGameViewModels.cs`
- `Controllers/OrderingGameController.cs`, `Controllers/OrderingGameAdminController.cs`
- `Service/OrderingGameService.cs`
- `Views/OrderingGame/` and `Views/OrderingGameAdmin/` (with CSS isolation files)
- `Migrations/` and `Migrations/OneTimeSetup/RegisterInitialSchema.sql`
- `wwwroot/js/ordering-game.js`, `ordering-admin.js`, `user-table-sort.js`
- `Views/Encyclopedia/Migrations.cshtml`, `DomJavaScript.cshtml`

### Assignment 8 Known Limitations

- A question can be the active game only once; there is no way to reuse or reset it.
- Ties in category counts are broken alphabetically by name.
- Game results cannot be edited or deleted by an administrator.

---

# Assignment 9 Features

## Demographic Insights

Assignment 9 introduces an administrator-only dashboard at `/DemographicInsights`, accessible from Administrator Tools. It displays aggregate demographic information and categorized answers to approved survey questions.

### Exploring a Population

The administrator can group users by country, age range, or education level. Country, age range, and education filters can be combined to narrow the selected population. The initial demographic chart includes users with demographic records and no selected filters. Users without demographic records are not included in these calculations.

Age is estimated by subtracting the recorded birth year from the current UTC year. The age groups are Under 18, 18–24, 25–34, 35–44, 45–54, and 55+. Education options correspond to the existing `EducationLevel` enum.

Clicking a demographic chart bar selects the corresponding filter. Changing a dropdown or clicking a demographic bar updates the selected population and refreshes the charts. Reset Filters restores the unfiltered population. The administrator can also use the Update Demographics button.

### Categorized Survey Answers

The question selector lists approved questions with at least one categorized response. Selecting a question retrieves the approved category assignments for users in the selected population. The answer chart displays category labels and response counts, not original free-text answers. The answer chart is for viewing results; clicking its bars does not change the demographic filters.

### Versioned JSON API

`DemographicExplorerApiController` is separate from the MVC controller that serves the dashboard. All three endpoints are read-only GET requests under `/api/v1/demographic-explorer` and require the administrator role.

| Endpoint | Query parameters | Purpose |
| --- | --- | --- |
| `/questions` | None | Lists approved questions with categorized responses, including question IDs and prompts. |
| `/demographics` | `grouping`, `country`, `ageRange`, `educationLevel` | Returns demographic group labels and counts for the selected population. |
| `/question-answers` | `questionId`, `country`, `ageRange`, `educationLevel` | Returns categorized response labels and counts for the selected question and population. |

For example, an authenticated administrator can request:

```text
/api/v1/demographic-explorer/demographics?grouping=country
```

An example response from the local test database is:

```json
{
    "suppressed": false,
    "message": "",
    "labels": ["Indonesia", "United States"],
    "counts": [7, 6]
}
```

The aggregate endpoints return `labels`, `counts`, `suppressed`, and `message`. Invalid grouping, age, or education parameters are rejected. An unavailable question returns HTTP 404. Unauthenticated API requests return HTTP 401, and authenticated users without the administrator role receive HTTP 403.

### Privacy and Authorization

Both the MVC dashboard and the API controller enforce administrator authorization on the server. Hiding the navigation link is not the security boundary.

The minimum population and visible group size is five. Groups of one to four users are suppressed; categorized response groups with fewer than five assignments are omitted. The existing unique response and assignment constraints allow category counts to represent distinct respondents for a question. Five was chosen to balance useful aggregate results against the risk of exposing very small groups. It is a basic suppression rule, not a formal anonymity guarantee: overlapping queries may still allow inference about small groups.

The API does not return individual user IDs, names, demographic records, or original answers. User identifiers used to match responses to demographic records remain on the server. Empty populations and suppressed results return empty chart arrays with appropriate messages.

### JavaScript, Fetch API, and Chart.js

`wwwroot/js/demographic-insights.js` handles the selected grouping, population filters, question selection, API requests, chart creation, and chart updates. It uses asynchronous Fetch API requests to retrieve JSON and update the existing page without a full-page reload. Chart.js draws the demographic and answer bar charts with labels, legends, and tooltips. Text summaries accompany the charts, and status messages communicate loading, empty results, privacy suppression, and errors.

`Views/DemographicInsights/Index.cshtml` contains the dashboard controls and chart containers. The matching CSS isolation file provides responsive chart dimensions and mobile button layout. Bootstrap supplies the responsive form and card layout. No database schema changes are introduced by Assignment 9; the dashboard reads existing demographics, questions, responses, categories, and category assignments.

### Swagger

`Swashbuckle.AspNetCore` version `11.0.1` provides interactive OpenAPI documentation. The package version is pinned in `SurveySays.csproj`. `Program.cs` registers API discovery and Swagger generation, and enables Swagger and Swagger UI only in the development environment.

With the application running in Development, open `/swagger/index.html`. Expand an endpoint, choose Try it out, enter parameters, and select Execute to inspect the HTTP status and JSON response. Log in as an administrator before testing protected API endpoints. Swagger is not linked in the normal navigation and should not be exposed by a Production deployment.

### New Encyclopedia Pages

- **ASP.NET Core APIs and JSON** (`/Encyclopedia/ApiJson`)
- **JavaScript, Fetch API, and Chart.js** (`/Encyclopedia/JavaScriptChartJs`)

### Assignment 9 Files

- `Controllers/DemographicExplorerApiController.cs` — aggregate JSON endpoints, validation, filtering, and suppression.
- `Controllers/DemographicInsightsController.cs` — administrator-only dashboard MVC action.
- `Views/DemographicInsights/Index.cshtml` and `Index.cshtml.css` — dashboard and responsive styles.
- `wwwroot/js/demographic-insights.js` — asynchronous requests, filter state, chart interactions, and rendering.
- `Views/Encyclopedia/ApiJson.cshtml` and `JavaScriptChartJs.cshtml` — encyclopedia articles.
- `Controllers/EncyclopediaController.cs` — article actions.
- `Views/Shared/_Layout.cshtml` — dashboard and article navigation links.
- `Program.cs` and `SurveySays.csproj` — Swagger registration and dependency.

### Assignment 9 Testing

Local testing used thirteen synthetic demographic records: seven Indonesian users aged 25–34 and six United States users aged 18–24, all with some college education. The local favorite-food question had five categorized Burgers responses across the unfiltered population. These test records were added to the development database; they are not guaranteed to exist in a newly seeded database or either production database.

| Test | Observed result |
| --- | --- |
| .NET build | Succeeded in Codespaces, including after pinning Swashbuckle.AspNetCore to 11.0.1; no errors or warnings displayed. |
| JavaScript syntax | All five project scripts passed `node --check`. |
| Initial demographic chart | Indonesia 7, United States 6. |
| Country selection | Both country bars select the corresponding population. |
| Age selection | 18–24: 6; 25–34: 7; both bars select the corresponding age filter. |
| Education selection | Some college: 13; clicking the bar selects that education level. |
| Combined filters | Indonesia, 25–34, some college: 7 users. |
| Empty demographic population | Indonesia, 18–24, some college: empty chart and message. |
| Answer chart | Burgers: 5 for the unfiltered test population. |
| Automatic answer refresh and category suppression | United States filter clears the answer chart and displays an insufficient-responses message. |
| Swagger | All three GET endpoints visible in Development. |
| Invalid grouping | HTTP 400 with an invalid-grouping message. |
| Valid demographic API request | HTTP 200 with aggregate labels and counts only. |
| Anonymous access | Dashboard redirects to login; demographic API returns HTTP 401. |
| Regular user access | Dashboard displays Access Denied; demographic API returns HTTP 403. |
| Mobile layout | Dashboard and both charts fit an iPhone 16 simulated viewport (393 × 852). |
| Dark appearance | Dashboard charts and controls readable in the tested browser configuration. |
| Encyclopedia | Both pages loaded; visible text, code examples, and table rendered on mobile. |

### Assignment 9 Known Limitations and Pending Verification

- Demographic statistics include only users who have demographic records; age is approximate because only birth year is stored.
- The five-user threshold reduces disclosure risk but does not prevent every inference from overlapping aggregates.
- Assignment 9 originally loaded Chart.js from a CDN. The Assignment 10 publish output includes a local Chart.js library under `wwwroot/lib/chartjs/`; the earlier CDN dependency note describes the original A9 implementation.
- Remaining verification is assigned to the teammate: population and category boundaries (one to four versus five), invalid age and education parameters, nonexistent or unapproved question IDs, anonymous and non-admin access to the remaining API endpoints, missing demographic records and empty databases, rapid filter and question changes, native light mode, and production deployment. Regression checks of the earlier question, categorization, and Ordering Game workflows are also pending for this release.
- Browser console messages from apparent extension scripts were observed; their source was not conclusively isolated. The tested dashboard and charts rendered successfully.

---

# Assignment 10 Features

## Assignment 10: Survey Feud

Assignment 10 adds Survey Feud, a game in the style of a TV survey quiz built on the existing survey data. An administrator chooses one approved question. Each signed-in player types guesses for that question's most popular answer categories and scores the number of people behind every answer they find. Approved plan: `docs/A10-plan.md`. AI-assisted process log: `docs/A10-ai-log.md`.

### The Game

- **Play** (`/Feud`, any signed-in user, the same as the Ordering Game; Rando can play): the page shows one of three things: the board for the active question, the player's finished game, or "No Feud round right now".
- **Board:** the question's top answer categories that have **at least 5 responses each** (`MinimumGroupSize`), **at most 8**, ranked by response count (ties broken by name, then id, as in the Ordering Game). A question is playable only if its board has at least 3 such answers. Smaller categories never appear on the board.
- **Points:** each answer is worth its response count. Percentages and totals are never shown.
- **Guessing:** a guess of 1 to 100 characters is checked on the server and has one of three results:
  - it reveals a hidden answer
  - it repeats an answer that is already on the board (no strike, no points)
  - it is a strike
- **End of the game:** 3 strikes, every answer found, or 25 guesses (a safety cap, because repeats cost nothing). The finished page shows every answer marked "✓ Found" or "✗ Not found", the final score, and the player's own guesses.
- **One attempt** per player per question, enforced by a unique index. Refreshing mid-game resumes where the player left off, because the game state is stored on the server.
- **Board snapshot:** the board is saved when the player makes their first guess, so recategorizing responses later does not change a game in progress.
- **Matching:** the guess and the answers are normalized the same way:
  1. lowercase
  2. apostrophes removed
  3. other symbols turned into spaces
  4. spaces collapsed
  5. a leading "a", "an", or "the" removed
  6. one trailing "s" removed (not after "ss", and not when the text is 3 characters or shorter)

  A guess matches an answer if it equals the category name or the text of any response assigned to that category. For example, "beach blanket" reveals Towel.

### Survey Feud Admin

Under Administrator Tools, **Survey Feud Admin** (`/FeudAdmin`, admin only):

- **Active round:** the active question, games started, games finished, the average final score, and its current board with response counts. A Deactivate button turns the round off.
- **Questions you can activate:** each approved question other than the active one whose board has at least 3 answers, with its board. Each has an Activate button.
- **Activate:** checks the rules again on the server. Then, in one transaction, it switches off any current round and switches the new one on (the same pattern as the Ordering Game). Only one question can be active at a time.
- **Reactivation is allowed:** a deactivated question can be activated again. Players keep their saved games and still get one attempt per question.
- **Do not use the same question in both games:** a question that has 5 or more answer categories with responses is eligible for the Ordering Game too. The Ordering Game result page shows the top answers in order, so a question must not be active in the Ordering Game while it is the Feud round. The admin page shows this reminder; it is not enforced in code.

### Database: the `AddFeudGame` Migration

`Migrations/20261208211738_AddFeudGame.cs` adds two columns, two tables, and three indexes:

| Change | Why it exists |
| --- | --- |
| `Questions.IsFeudActive` (bool) | Marks the current Feud round, separate from `IsOrderingGameActive`, so each game is switched on and off on its own. |
| `Questions.FeudActivatedAtUtc` (timestamp, nullable) | When the question was most recently made the Feud round. |
| `FeudAttempts` table | One player's game for one question: `PlayerId`, `QuestionId`, the board snapshot (`BoardCategoryIds` and `BoardPoints`, PostgreSQL `integer[]`), the final `Score`, `StartedAtUtc`, and `CompletedAtUtc` (empty while the game is in progress). |
| `FeudGuesses` table | One row per guess: `GuessText` (at most 100 characters), `MatchedCategoryId` (the answer it revealed, or empty), `IsStrike`, and `GuessedAtUtc`. Strikes and the running score are counted from these rows instead of being stored as counters (but see Concurrent guesses under Known Limitations). |
| Unique index on `FeudAttempts (PlayerId, QuestionId)` | One attempt per player per question, even for a hand-crafted or double-submitted request. |
| Unique index on `FeudGuesses (FeudAttemptId, MatchedCategoryId)`, only where `MatchedCategoryId` is not null | The same answer cannot be revealed twice in one game. Strikes and repeats have no category, so they are not limited. |
| Unique index on `Questions (IsFeudActive)`, only where it is true | At most one active Feud question. |

Deleting a player or a question deletes their Feud games (cascade), and deleting a game deletes its guesses. If a category is deleted, its guesses are kept and their link is cleared (set null). Daniel generated the migration; Prameswara gets it by pulling the repository instead of generating another one. It is applied at startup by `MigrateAsync`, like the earlier migrations.

### Versioned JSON API: `POST /api/v1/feud/guesses`

`FeudApiController` (`[ApiController]`, `[Authorize]`) has exactly one endpoint. The page's JavaScript uses it to send a guess without reloading.

Request body:

```json
{ "questionId": 7, "guess": "sunscreen" }
```

Response body (the same shape for 200, 404, 409, and invalid-guess 400 replies):

```json
{
  "outcome": "revealed",
  "message": "Sunscreen is on the board for 7 points.",
  "questionId": 7,
  "slotCount": 4,
  "revealed": [ { "rank": 1, "name": "Sunscreen", "points": 7, "foundByYou": true } ],
  "strikes": 0,
  "maxStrikes": 3,
  "score": 7,
  "isComplete": false
}
```

`outcome` is one of `revealed`, `duplicate`, `strike`, `notActive`, `alreadyFinished`, or `invalid`.

| Status | Meaning |
| --- | --- |
| 200 | The guess was processed: `revealed`, `duplicate`, or `strike`. For a reveal, `revealed` lists only the answers this player has found. |
| 400 | `invalid`: the guess was empty, only symbols, or longer than 100 characters, and nothing was saved. The body has the Feud response shape with the message "Type a guess between 1 and 100 characters." A missing or wrong anti-forgery token also gives 400, but with the framework's standard problem-details JSON (`type`, `title`, `status`, `traceId`), not the Feud response shape. |
| 401 | Not signed in. The body is empty. On .NET 10, cookie authentication answers endpoints marked `[ApiController]` with 401 instead of redirecting to the login page. |
| 404 | `notActive`: no round is active, or `questionId` is not the active question. Message "That Feud round is not active.", `questionId` null, `slotCount` 0, and `revealed` empty. Nothing is saved. |
| 409 | `alreadyFinished`: the player has already finished this round. Message "You have already finished this round." The body contains the finished board: every answer, with `foundByYou` true or false. |

- **Anti-forgery:** the request must send the page's anti-forgery token in the `RequestVerificationToken` header (`[ValidateAntiForgeryToken]`).
- **Who the player is** comes from the sign-in cookie, never from the request body.
- **All rules live in `FeudService`**; the controller only turns the outcome into a status code.
- **What is never returned:** user IDs, response texts, other players' guesses, totals, and the names of answers the player has not found yet. `revealed` lists only the answers this player found, and every answer once their game is over.

### Privacy

- The board uses the same `MinimumGroupSize` of 5 as Demographic Insights. The constant now lives in `Service/PrivacyRules.cs`, and both features read it from there.
- A hidden answer's name is never sent to the browser before the player finds it: it is not in the HTML (a hidden slot is written only as "Answer 3: hidden"), and it is not in the API response. The server builds the page and the JSON from a state object that does not contain hidden names.
- Players see only their own guesses. The admin page shows only counts and averages, not player names or guess texts.

#### Documented leak: matching on response texts

Guesses are matched on the server against category names **and against the text of the individual survey responses** assigned to each board category. This makes matching friendlier ("SPF 50 sunscreen" finds Sunscreen), but it means **a guess can reveal that a response with exactly that text exists**. If a player types a guess that matches one person's exact wording, the board shows that this wording is part of a category with at least 5 responses. The game never shows the response text itself or who wrote it. We accepted this trade-off; the alternative is to match category names only.

### JavaScript

`wwwroot/js/feud-game.js` is loaded only while the player can still guess. It is progressive enhancement: the page is a normal HTML form that posts to `/Feud/Guess` and redirects back (Post/Redirect/Get), and **the game works fully without JavaScript**. When the script runs, it:

- takes over the form's submit, disables the Guess button while waiting, and sends the guess with `fetch` to `POST /api/v1/feud/guesses` with the token in the `RequestVerificationToken` header
- updates the page **only from the server's reply**: it reveals a slot, updates the score and "Strikes: N of 3", and adds a row to "Your guesses". It makes no game decisions itself.
- writes the server's message into a polite `aria-live` status line, clears the input, and puts focus back in it
- at game over, shows every remaining answer as "Not found", replaces the form with a "Game over" box, and moves focus to its heading
- shows errors (400, 404, 409, or no network) in a `role="alert"` box and re-enables the form. A 409 reply shows the finished board instead.
- writes server text only with `textContent` (never `innerHTML`)
- animates a reveal only when the user has not asked for reduced motion

### Accessibility

Built in from the start:
- one `<h1>` and headings in order
- a visible label on the guess box
- slot states shown in text ("hidden", "✓ Found", "✗ Not found") as well as border style, so nothing relies on color alone
- the site's `light-dark()` colors
- after a no-JavaScript guess, the guess box is focused and linked to the result message with `aria-describedby`, so a screen reader reads the result

A step 9 audit against the project's accessibility rules found and fixed:

| Fix | What changed |
| --- | --- |
| F1 | After a no-JavaScript guess, the message is green for a reveal, gray for a repeat, and yellow for a strike (previously every result was green). The text is unchanged. |
| F2 | The Feud admin Deactivate button uses the site's danger text color: 13.65:1 contrast in light mode and 6.45:1 in dark mode (previously 3.60:1 in dark mode). |
| F3 | The guess box, the Guess button, and the admin buttons are at least 44px tall, set in px because phones use a 14px root font. |
| F4 | `role="list"` on the board, because Safari and VoiceOver can drop list semantics when the list style is removed. |
| F5 | The JavaScript error box is always in the page and empty, instead of hidden, so screen readers announce it when it is filled. A CSS `:empty` rule makes it take no space. |
| F6 | When a no-JavaScript guess ends the game, the "Game over" heading receives focus and points to the final message. |
| I1 | Very long answer names wrap instead of overflowing on narrow screens. |
| I2 | `site.css` (site-wide): a transparent focus outline, so focus stays visible in Windows high-contrast mode, which removes box-shadows. |

Contrast was computed from the real `site.css` and Bootstrap colors in light and dark mode. What was checked in the browser is listed under testing below.

### Assignment 10 Files

- `Controllers/FeudController.cs` — player page: Index and Guess.
- `Controllers/FeudAdminController.cs` — admin page: Index, Activate, and Deactivate.
- `Controllers/FeudApiController.cs` — `POST /api/v1/feud/guesses`.
- `Service/FeudService.cs` — board, matching, guesses, game state, and admin queries.
- `Service/PrivacyRules.cs` — the shared `MinimumGroupSize`.
- `Service/OrderingGameService.cs` — `GetTopCategoriesAsync` gained an optional `take` parameter (default 5, so the Ordering Game is unchanged).
- `Models/DbModels/FeudAttempt.cs`, `FeudGuess.cs`, and `Question.cs` (two new columns).
- `Models/ViewModels/FeudViewModels.cs` and `Models/Api/FeudApiModels.cs`.
- `Data/ApplicationDbContext.cs` — DbSets, filtered unique indexes, and the set-null foreign key.
- `Migrations/20261208211738_AddFeudGame.cs`.
- `Views/Feud/Index.cshtml` and `Views/FeudAdmin/Index.cshtml`, each with a CSS isolation file, plus `Views/FeudAdmin/_FeudBoardTable.cshtml`.
- `wwwroot/js/feud-game.js`.
- `SeedData/seed-responses.json` — `sample14` to `sample23` and the beach question.
- `Views/Shared/_Layout.cshtml` — "Survey Feud" and "Survey Feud Admin" links.
- `wwwroot/css/site.css` — the high-contrast focus outline (I2).
- `docs/A10-plan.md` and `docs/A10-ai-log.md`.

### Assignment 10 Testing

Daniel tested locally in Chrome (dark mode) on a database seeded as described above, except the production deployment row, which was checked on his EC2 server.

| Test | Observed result |
| --- | --- |
| .NET build | Succeeded after every step with no warnings or errors. |
| JavaScript syntax | `feud-game.js` passed `node --check`. |
| Migration | In psql, `__EFMigrationsHistory` lists `AddFeudGame` last. `\d` shows the `integer[]` columns, the three unique indexes, the cascade foreign keys, and the set-null foreign key. |
| Seed data | Beach question: Sunscreen 7, Towel 6, Snacks 5, Umbrella 5, Book 2, 27 responses in total. A second start added nothing. `sample23` can sign in. |
| Demographic Insights still works | "What is your favorite food?" still shows Pizza (5) and hides Tacos (4). |
| Ordering Game still works | The Ordering Game review still shows 5 categories. |
| Activate | The admin activated the beach question, and it was played as `sample23`. |
| Full game with JavaScript | One `guesses` fetch per guess (200) with no page reload. A reveal; a repeat with no strike; a reveal by response text ("beach blanket" → Towel); 3 strikes → "Game over" box with focus on its heading and the remaining answers shown as "Not found". Reloading showed the same state. |
| Spaces-only guess (JavaScript on) | Red alert "Type a guess between 1 and 100 characters."; the input kept focus and the form still worked. |
| Network offline (JavaScript on) | "Could not reach the server"; guessing worked again once back online. |
| Without JavaScript | The plain form flow worked end to end. Alerts: green for a reveal, gray for a repeat with no strike, yellow for strikes. The third strike showed "Game over" with a visible focus ring on its heading. No `guesses` request was sent. |
| Guess button | After the F3 fix the label wrapped ("Gues / s"); fixed with `min-width: 5rem` and `white-space: nowrap`, and re-checked at desktop width. |
| Lighthouse Accessibility | 100 on `/Feud` (finished game, JavaScript on, desktop). |
| Admin access control | Signed out: redirected to the login page. `sample23` and `rando@rando.com`: Access Denied on `/FeudAdmin`. Admin: the page opens, and Administrator Tools lists Survey Feud Admin. |
| Navigation by role | Signed out: only Home, About, Privacy. `sample23`: Survey Feud, no Administrator Tools. Rando: Survey Feud, no My Questions and no Administrator Tools. Admin: both Survey Feud and Administrator Tools. |
| Eligibility | With the beach question active, "Questions you can activate" is empty (no other question has a board of 3 or more answers). |
| Crafted Activate POST | For the favorite-food question (id 7, which has only one answer): the request returned 200 after the redirect, but a psql query shows only question 8 is active, so nothing changed. |
| Rando can play | A `FeudAttempts` row exists for `rando@rando.com`. |
| Hidden answers | View-source of `/Feud` before guessing has no match for "Sunscreen"; hidden slots are written only as "Answer N: hidden". |
| Tampered question id | With JavaScript disabled, changing the hidden `QuestionId` to 1 and submitting shows "That Feud round is not active." and saves nothing. (With JavaScript on, the script uses the id it read at page load, so editing the input has no effect.) |
| API from the browser Console (`sample23`) | 400 (no token), 400 (empty guess), 404 (wrong question id), 200 (valid guess; the response lists only found answers), 409 (after the game ended, with the finished board), 401 (signed out, in Incognito). |
| Deactivate button in dark mode | Readable (the F2 fix), seen on the admin page. |
| Deactivate and reactivate | Deactivate then Activate again: the beach board came back. |
| Production deployment (Daniel) | On 2026-12-09, on Daniel's EC2 server: a PostgreSQL backup was taken with `pg_dump` before deploying, and `pg_restore --list` could read it. A Release build from `main` (`dotnet publish -c Release`) was copied with `rsync` excluding `appsettings*.json` (a dry run first showed no appsettings files), and the `surveysays` service was restarted. The service came up active (running) with no errors in the journal. `__EFMigrationsHistory` lists `20261208211738_AddFeudGame` as the newest, so the migration applied on startup. In the browser: the admin activated the beach question, a game was played as `sample23`, and signed out, `/FeudAdmin` was unreachable. |

#### Independent verification (Prameswara)

On 2026-12-12 (Utah time), Prameswara reviewed the merged A10 code at commit `8d2ae1a` in Codespaces on a separate `a10-review` branch tracking `origin/main`. The following tests were performed against his existing development database, using the beach question (local question ID 9). No new migration was generated and no database reset was performed.

| Test | Observed result |
| --- | --- |
| 1. Administrator activation | Before activation, the player page showed no active round. The admin board listed Sunscreen (7), Towel (6), Snacks (5), and Umbrella (5); Book was absent. Activation succeeded and the initial statistics were zero. |
| 2. Gameplay and scoring | `sample14` guessed Sunscreen, repeated it without extra points or strikes, matched Towel with "beach blanket", and received one strike for "laptop". Score: 13. |
| 3. Game over and persistence | Two additional wrong guesses ended the game at three strikes and 13 points. Remaining answers were revealed as not found, the form disappeared, and refreshing preserved the result and all six guesses. |
| 4. Administrator statistics | One game started, one finished, and average final score 13.0. |
| 5. Winning the game | `sample15` found all four answers for 23 points. Two misspelled guesses caused strikes; correctly spelled lowercase sunscreen was accepted. The game ended automatically. |
| 6. MVC access control | A regular user visiting `/FeudAdmin` received Access Denied; a signed-out visitor to `/Feud` was redirected to login. |
| 7. Mobile layout | At an emulated iPhone 16 viewport (393 × 852), the board stacked into one column, the form and history fit, and a game completed with 23 points and zero strikes. Fetch requests and visible game-over focus were observed. |
| 8. Progressive enhancement | With JavaScript disabled, the form submission returned HTTP 302 followed by HTTP 200 for the player page. The game completed with 23 points and zero strikes. |
| 9. Light mode | The completed mobile board, result message, and guess history were readable in the emulated light color scheme. Dark appearance was also checked; the existing low-contrast navbar toggler remains a limitation. |
| 10. API authentication and anti-forgery | A signed-out POST returned 401. An authenticated POST without a verification token returned 400, consistent with anti-forgery rejection. |
| 11. API input validation | With a verification token, an empty guess returned 400, an invalid question ID returned 404, and a correct guess for local question ID 9 returned 200 with a Sunscreen reveal worth 7 points. |
| 12. Server-side replay prevention | Direct API calls completed the remaining answers with HTTP 200. A further guess returned HTTP 409 with `alreadyFinished`, confirming the completed round cannot be replayed through sequential API requests. |

All twelve test stages passed within the tested scope. During testing, an initial hardcoded question ID of 8 returned 404; inspecting the actual Feud form established that the local ID was 9. One logout request returned HTTP 400, but subsequent logout succeeded after returning to the homepage and refreshing. Its cause was not established. No application code was changed during this verification.

#### Production deployment (Prameswara)

On 2026-12-12 (Utah time; 2026-12-13 UTC), Prameswara deployed commit `8d2ae1a` to his existing EC2 instance at https://surveysayspram.com.

| Deployment check | Observed result |
| --- | --- |
| PostgreSQL backup | Created `~/SurveySays-before-a10.backup` using `pg_dump -Fc`. The archive was 78 KB and `pg_restore --list` reported 101 entries. Permissions were restricted to 600. A full restore was not tested. |
| Release publish | `dotnet publish SurveySays/SurveySays.csproj -c Release -o publish` succeeded in Codespaces. |
| File transfer | An `rsync` dry run and subsequent transfer to `/var/www/SurveySays/` completed without reported errors, excluding `appsettings*.json` to preserve production configuration. |
| Service restart | `surveysays` was active (running), with ASP.NET Core hosting in Production and Kestrel listening on `127.0.0.1:5000`. The internal HTTP check returned 200 OK. |
| Migration | PostgreSQL `__EFMigrationsHistory` listed `InitialSchema`, `AddOrderingGame`, and `20261208211738_AddFeudGame`. The new migration applied on startup. |
| Live administrator page | The beach question was available with the expected four answer categories and point values; activation succeeded. |
| Live gameplay | The administrator account completed the round with 23 points, zero strikes, and all four answers found, including the singular guess "snack" matching Snacks. |
| Live persistence | Refreshing the completed game preserved the result. |

Both production deployments are now documented. Daniel's production test used a regular player account; Prameswara's production smoke test used the administrator account. No new migration or database reset was needed. The existing ASP.NET Core Data Protection warning about unencrypted key storage did not prevent startup.

**Remaining verification:**
- VoiceOver and full screen-reader behavior.
- Lighthouse on `/FeudAdmin`.
- Touch target measurements at 375px, 200% zoom, and reduced motion.
- Full light-mode and accessibility coverage beyond the observed mobile finished-game page.
- Direct schema inspection of Prameswara's development database was not repeated; the local gameplay tests and production migration history were verified.
- Regular-user gameplay and the full API/security suite were not repeated on Prameswara's production server. The documented concurrency and privacy limitations remain.

### Assignment 10 Known Limitations

- **No typo tolerance:** matching is exact after normalizing.
  - "towell" does not match Towel.
  - "spf 50" does not match "SPF 50 sunscreen".
  - Only the last word loses a trailing "s".
- **The Ordering Game overlap** (see Survey Feud Admin above) is a rule for administrators, not enforced in code.
- **Admin messages after Activate/Deactivate** are not announced to screen readers after the redirect (audit item I3, skipped: the same as the existing Ordering Game admin page).
- **Contrast left unchanged:** the Ordering Game admin Deactivate button has the same dark-mode contrast problem fixed on the Feud page (F2); it was not changed because it is outside Assignment 10. The navbar toggler icon is low contrast in dark mode; site-wide, from Assignment 6, not changed.
- **Points are response counts,** so boards with more responses are worth more; scores are not comparable across questions.
- **Concurrent guesses:** two guesses sent at the same moment (for example from two tabs, or a script) can each be counted as a strike before the game is marked finished, so a finished game can contain more than 3 strikes. This was found by testing: four guesses sent at once, then one more, recorded 5 strikes. The game still ends, and the score is correct. The page's JavaScript disables the Guess button while a request is in flight, so normal use does not trigger it. Not fixed: it would need a row lock in a transaction.
- **There is no Survey Feud leaderboard yet** (planned as an optional last step).

---

# Web Encyclopedia

The encyclopedia pages explain important course concepts demonstrated by Survey Says.

## Form Processing

Path:

```text
/Encyclopedia/FormProcessing
```

The article explains:

- GET and POST requests
- HTML form controls
- form-control name/value pairs
- the `name` attribute
- model binding
- ViewModels
- Data Annotation validation
- controller validation
- `ModelState`
- invalid POST behavior
- valid POST redirects
- Post-Redirect-Get

## HTTP Cycle

Path:

```text
/Encyclopedia/HttpCycle
```

The article explains how an HTTP request enters the ASP.NET Core MVC application, reaches routing and a controller action, produces a Razor View, and returns an HTML response to the browser.

## How a Web Request Reaches an ASP.NET Core Application

Path:

```text
/Encyclopedia/RequestLifecycle
```

The article explains:

- domain names
- DNS
- Elastic IPs
- EC2
- HTTPS
- TLS
- Nginx
- reverse proxies
- Kestrel
- ASP.NET Core routing
- controllers
- views
- HTTP responses

The two team production deployments use separate domains, Elastic IPs, EC2 servers, and PostgreSQL databases.

## Overview of Publishing Steps

Path:

```text
/Encyclopedia/PublishingOverview
```

The article explains the deployment process from development to production, including:

- AWS EC2
- security-group ports
- Elastic IP allocation
- DNS
- publishing
- transferring files
- systemd
- Nginx
- HTTPS
- Let's Encrypt
- Certbot

## Authentication, Authorization, and ASP.NET Core Identity

Path:

```text
/Encyclopedia/AuthenticationAuthorization
```

The article explains:

- authentication
- authorization
- ASP.NET Core Identity
- users
- roles
- cookies
- authorization attributes
- role checks
- framework behavior
- application-specific authorization behavior

The access diagram and table reflect the current Assignment 5 roles and permissions.

## CSS, Layout, and Responsive Design

Path:

```text
/Encyclopedia/CssLayout
```

The article explains CSS style and layout, mobile-first responsive design, `id` and `class`, dark mode, the Demographics edit improvements, the Spin and Spell dashboard, Grid and Flexbox, accessibility, and testing with Developer Tools.

## Entity Framework Core Migrations

Path:

```text
/Encyclopedia/Migrations
```

The article explains why migrations exist, `EnsureCreated` compared with `MigrateAsync`, the migration workflow (with a diagram), examples from `InitialSchema` and `AddOrderingGame`, the main `dotnet ef` commands, the generated files, adopting migrations on an existing database, and safe habits.

## The DOM and JavaScript

Path:

```text
/Encyclopedia/DomJavaScript
```

The article explains the DOM (with a tree diagram), selecting elements, events and event delegation, changing elements with `textContent`, `hidden`, and `classList`, creating and removing elements, reordering and filtering, and accessibility, using examples from the project's scripts.

---

## ASP.NET Core APIs and JSON

Path:

```text
/Encyclopedia/ApiJson
```

The article explains web APIs, JSON, HTTP methods and status codes, MVC pages compared with API responses, versioned endpoints, authorization, aggregate information, and Swagger.

## JavaScript, Fetch API, and Chart.js

Path:

```text
/Encyclopedia/JavaScriptChartJs
```

The article explains asynchronous requests, promises, `async` and `await`, JSON parsing, updating the DOM without reloading the page, Chart.js, chart interaction, and handling errors and empty results.

---

# Privacy

The Privacy page explains how demographic information is handled by the current application.

Demographic information is now associated with an authenticated account and persisted in PostgreSQL.

Normal authenticated users can access their own demographic information.

Administrators may view another user's demographic information through authorized administrator functionality.

The application still distinguishes required demographic information from optional information so users understand which fields they may leave unanswered.

Assignment 9 adds a separate aggregate-only demographic API with a minimum group size of five. The dashboard does not expose individual records. Existing authorized administrator functionality for viewing individual demographic records remains separate.

Assignment 10's Survey Feud uses the same minimum group size of five: only answer categories with at least five responses appear on its board, and a hidden answer's name is never sent to the browser before the player finds it. Guesses are also matched against response texts on the server, so a guess can reveal that a response with that exact text exists; see the Assignment 10 Privacy section.

---

# Accessibility

Survey Says uses semantic and accessible HTML throughout the project.

Accessibility practices include:

- informative `<h1>` headings
- logical heading structure
- semantic `<article>`, `<header>`, and `<section>` elements where appropriate
- `<fieldset>` and `<legend>` for related form controls
- visible labels
- correctly associated labels and inputs
- validation summaries
- field-specific validation messages
- semantic tables
- `<caption>`
- `<th scope="col">`
- `<th scope="row">`
- meaningful link text
- descriptive image `alt` text
- native buttons and controls
- clear display text for missing optional information
- visible keyboard focus
- feedback that does not rely on color alone (check marks, crosses, strikethrough, dashed borders)
- touch targets of about 44px
- `prefers-reduced-motion` support
- `prefers-color-scheme` support for light and dark mode
- decorative images hidden from assistive technology
- Survey Feud (Assignment 10): each guess result sent to an `aria-live` region or `role="alert"`, focus moved back to the guess box or to the "Game over" heading after each action, `role="list"` on the board, and 44px touch targets set in px; see the Assignment 10 Accessibility section

---

# Project Structure

## `Program.cs`

`Program.cs` configures and starts the ASP.NET Core application.

Responsibilities include:

- registering MVC
- registering Razor Pages
- configuring Entity Framework Core
- configuring PostgreSQL
- configuring ASP.NET Core Identity
- configuring Google authentication
- configuring the Groq options, typed `HttpClient`, and `IMemoryCache`
- registering API discovery and enabling Swagger only in Development
- configuring authentication and authorization middleware
- configuring routing
- starting database initialization and seeding
- starting the web application

## `Controllers/`

The Controllers directory contains MVC controllers and the JSON API controllers (Assignments 9 and 10).

Controllers:

- receive requests
- execute application logic
- query or modify database data
- perform authorization and ownership checks
- validate input
- choose Views
- redirect after successful POST operations

Important controllers include:

- `HomeController`
- `EncyclopediaController`
- `DemographicsController`
- `QuestionsController`
- `AdminQuestionsController`
- `AdminController`
- `ResponsesController` (Assignment 7)
- `CategorizationController` (Assignment 7)
- `OrderingGameController` (Assignment 8)
- `OrderingGameAdminController` (Assignment 8)
- `DemographicInsightsController` (Assignment 9)
- `DemographicExplorerApiController` (Assignment 9)
- `FeudController` (Assignment 10)
- `FeudAdminController` (Assignment 10)
- `FeudApiController` (Assignment 10)

## `Views/`

The Views directory contains Razor `.cshtml` files.

Views generate the HTML returned to the browser.

They display:

- page content
- database-backed data
- forms
- validation messages
- navigation controls
- question workflows
- administrator tools

## `Views/Shared/`

The shared Views directory contains reusable page components.

Important examples include:

- `_Layout.cshtml`
- `_Layout.cshtml.css`
- `_LoginPartial.cshtml`
- `_ValidationScriptsPartial.cshtml`

`_Layout.cshtml` provides the common page structure and navigation.

`_Layout.cshtml.css` is the CSS isolation file for the layout.

`_LoginPartial.cshtml` provides the Identity login/account controls.

## `Models/`

The Models directory contains application data structures.

The project separates persisted database entities from ViewModels.

### `Models/DbModels/`

Contains entities persisted through Entity Framework Core, including:

- `Demographic`
- `Question`
- `Response`
- `CanonicalCategory`
- `ResponseCategoryAssignment`
- `GameAttempt` (Assignment 8)
- `FeudAttempt` and `FeudGuess` (Assignment 10)

### `Models/Categorization/`

Contains `CategorizationProposal`, the in-memory object that holds an AI proposal in the cache until an administrator approves or rejects it.

### `Models/ViewModels/`

Contains data structures specifically designed for Views and forms, including:

- `DemographicViewModel`
- `QuestionViewModel`
- `QuestionReviewViewModel`
- `ResponseIndexViewModel`, `ResponseCreateViewModel`, and the categorization view models
- `OrderingGameViewModels.cs` (game, leaderboard, admin, and admin user-table view models)
- `FeudViewModels.cs` (Survey Feud player and admin view models, Assignment 10)
- demographic enums and related presentation data

This separation prevents the application's web forms from directly exposing or trusting every property of a database entity.

### `Models/Api/`

Contains `FeudApiModels.cs` (Assignment 10): the request and response classes for `POST /api/v1/feud/guesses`.

## `Service/`

Contains the AI integration (Assignment 7), the Ordering Game logic (Assignment 8), and the Survey Feud logic (Assignment 10):

- `OrderingGameService` - top categories of a question (five by default), submission validation, scoring, and board shuffling
- `FeudService` - Survey Feud board, guess matching, guesses, game state, and admin queries (Assignment 10)
- `PrivacyRules` - the shared `MinimumGroupSize` of five, used by Demographic Insights and Survey Feud (Assignment 10)

- `GroqOptions` - settings bound from the `Groq` configuration section
- `IAiCategorizationService` - the interface and request/result records
- `GroqCategorizationService` - builds the HTTP request, sends the API key, handles errors, and parses JSON into C# objects
- `CategorizationProposalBuilder` - validates the AI's untrusted answer

## `Migrations/`

Contains the EF Core migrations (`InitialSchema`, `AddOrderingGame`, `AddFeudGame`), their designer files, `ApplicationDbContextModelSnapshot.cs`, and `OneTimeSetup/RegisterInitialSchema.sql`.

## `SeedData/`

Contains `seed-responses.json`, the sample users, questions, categories, responses, and assignments loaded by the seeder.

## `Data/ApplicationUser.cs`

Defines the application's ASP.NET Core Identity user.

It extends Identity's user model and contains application-specific relationships where appropriate.

## `Data/ApplicationDbContext.cs`

Defines the Entity Framework Core database context.

It manages:

- Identity database entities
- application `DbSet` properties
- application model configuration
- entity relationships and indexes

## `Data/DbInitializerAndSeeder.cs`

Initializes and seeds the database.

It is responsible for creating or ensuring the required:

- roles
- seeded accounts
- role assignments
- initial questions

## `Data/RoleNames.cs`

Centralizes application role-name strings so controllers, Views, registration code, and seed logic consistently use the same role names.

## `Areas/Identity/`

Contains the scaffolded ASP.NET Core Identity Razor Pages used for:

- registration
- login
- logout
- account management
- external login

Assignment-specific changes are kept focused on required application behavior, such as assigning the default `user` role after a newly created account succeeds.

## `wwwroot/`

Contains static files served directly to the browser, including:

- CSS
- JavaScript (`js/ordering-game.js`, `js/ordering-admin.js`, `js/user-table-sort.js`, `js/demographic-insights.js`, `js/feud-game.js`)
- Bootstrap resources
- site images
- encyclopedia diagrams

## CSS Isolation Files

Some Views have a matching `.cshtml.css` file in the same folder. ASP.NET Core adds a unique scope attribute to that View's elements and rewrites the selectors so the rules apply only to that View. The styles are bundled into `SurveySays.styles.css` at build time.

Examples:

- `Views/Demographics/Edit.cshtml.css`
- `Views/Responses/Index.cshtml.css` and `Create.cshtml.css`
- `Views/Categorization/Index.cshtml.css`, `Categorize.cshtml.css`, and `Approve.cshtml.css`
- `Views/OrderingGame/` and `Views/OrderingGameAdmin/` page styles
- `Views/Encyclopedia/SpinOrSpellStyleOnly.cshtml.css`
- `Views/Encyclopedia/SpinOrSpell.cshtml.css`
- `Views/Shared/_Layout.cshtml.css`
- `Views/DemographicInsights/Index.cshtml.css`
- `Views/Feud/Index.cshtml.css` and `Views/FeudAdmin/Index.cshtml.css`

## `wwwroot/images/SpinOrSpell/`

Contains the wheel, marquee, and advertisement images used by the Spin and Spell pages.

## `wwwroot/images/Encyclopedia/`

Contains supporting diagrams for encyclopedia articles, including diagrams describing:

- request flow
- deployment
- DNS and Elastic IPs
- authentication and authorization
- ASP.NET Core Identity
- role access

---

# User Ownership and Security

Survey Says does not rely only on hiding links and buttons.

Server-side controller logic performs authorization and ownership checks.

Examples include:

- an authenticated user may access their own demographic record
- an ordinary user cannot choose another user's demographic owner ID
- a normal user only queries their own questions
- changing a question ID in a URL does not grant ownership
- administrator-only actions are protected on the server
- question approval cannot be changed merely by manually crafting a normal-user form request

This demonstrates the difference between:

```text
UI visibility
```

and:

```text
server-side authorization
```

The server-side rule is the security boundary.

---

# Entity Framework Core Concepts Demonstrated

Survey Says uses Entity Framework Core to demonstrate ORM concepts.

## Entities and Tables

C# entity classes correspond to database tables.

Entity properties correspond to database columns.

## Primary Keys

Entity IDs identify database records.

For example, a `Question.Id` identifies one question record.

## Foreign Keys

Foreign keys connect related database records.

Examples include:

- demographic `UserId`
- question `AuthorId`
- question `ReviewerId`

## Navigation Properties

Navigation properties allow C# code to move between related objects.

Examples include:

- Question → Author
- Question → Reviewer
- Demographic → User

## DbSet

A `DbSet<T>` represents a collection of database entities that EF Core can query or modify.

## LINQ

Controllers use LINQ to retrieve the records needed by a particular user or administrator.

A normal user's question query filters by ownership.

An administrator question query can retrieve all questions because the administrator is authorized to review system-wide question data.

## Change Tracking and SaveChanges

EF Core tracks loaded or newly added entities.

After modifications are made, calls such as:

```csharp
await db.SaveChangesAsync();
```

translate those tracked C# changes into database operations.

---

# Testing Accounts

The seeded testing accounts are:

```text
admin@surveysays.org
jim@surveysays.org
jess@surveysays.org
rando@rando.com
sample01@surveysays.org ... sample23@surveysays.org
```

Password:

```text
xyzzy123
```

Expected behavior:

### Admin

- Administrator Tools visible
- Review Questions available
- Admin Dashboard available
- can review all questions
- can approve/reject questions
- can view another user's demographics
- can open Demographic Insights and execute its aggregate API requests

### Jim and Jess

- My Questions available
- Web Encyclopedia available
- own demographics available
- administrator tools unavailable
- each user sees their own question list

### Sample users (Assignment 7)

The following describes the original seed data, before additional local testing records are added.

- `sample10@surveysays.org` has answered no questions, so the Answer Questions page lists all three open questions
- `sample09@surveysays.org` has also answered none
- the others have answered some or all seeded questions

### Ordering Game (Assignment 8)

- Log in as admin, open Administrator Tools, then Ordering Game Admin, filter the list, Review "What is your favorite food?", and Activate it.
- Log in as any user (for example `sample10`), open Ordering Game, reorder the five categories, and Submit. The result page shows the score, and the user cannot play that question again.
- `sample11` to `sample13` and others can play too; the Leaderboard totals scores.
- Rando can open the game (authenticated) but not the admin pages.

### Demographic Insights (Assignment 9)

- Log in as admin and open Administrator Tools, then Demographic Insights.
- Select country, age, and education filters individually and in combination; click demographic bars and reset filters.
- Select an approved question and confirm the answer chart updates. Populations and categories below the threshold must not display their suppressed counts.
- In Development, use Swagger to inspect valid and invalid API responses.
- Log out or use a regular user account to confirm the administrator-only dashboard and API are protected.
- Use browser Developer Tools to check the mobile layout. See the Assignment 9 testing table for observed results and pending checks.

### Survey Feud (Assignment 10)

- Log in as admin, open Administrator Tools, then Survey Feud Admin, and Activate "Name something people bring to the beach." Its board is Sunscreen (7), Towel (6), Snacks (5), and Umbrella (5); Book (2) is below the threshold and not on the board.
- Log in as a player who has not played it, for example `sample14` to `sample23`, and open Survey Feud. Try "sunscreen" (a reveal), "beach blanket" (reveals Towel through a response's text), the same answer again (no strike), and wrong guesses until "Game over".
- Do not activate the beach question in the Ordering Game while it is the Feud round.
- Rando can play (authenticated) but cannot open Survey Feud Admin.

To play the same question again locally, delete that player's game in psql. Their guesses are deleted with it (cascade):

```sql
DELETE FROM "FeudAttempts"
WHERE "PlayerId" = (SELECT "Id" FROM "AspNetUsers" WHERE "Email" = 'sample23@surveysays.org');
```

Alternatively, "Reset database" on the Admin Dashboard deletes and reseeds everything; activate the beach question again afterwards.

### Rando

- authenticated
- Web Encyclopedia available
- own demographics available
- My Questions unavailable
- Administrator Tools unavailable

Rando demonstrates that authentication alone does not give the application-specific `user` role.

---

# Division of Work

Survey Says was developed collaboratively by Daniel Endara Guarderas and Prameswara Wardhana.

The team worked together across the assignments on:

- MVC pages
- navigation
- demographics
- validation
- encyclopedia articles
- deployment
- ASP.NET Core Identity
- role authorization
- Entity Framework Core
- user-owned database data
- question workflows
- administrator workflows
- CSS, dark mode, and responsive layout
- survey responses, AI categorization, and the Groq integration
- the Ordering Game, the `GameAttempt` table, EF Core migrations, and JavaScript on the admin pages
- Assignment 9 demographic exploration, JSON API, chart interactions, and encyclopedia material
- testing and debugging
- documentation

Assignment 10: Daniel designed and built Survey Feud in small reviewed steps with Claude Code (game rules, admin page, JSON API, JavaScript, accessibility fixes), generated and applied the AddFeudGame migration, ran the verification tests, reviewed and corrected the README and docs/A10-ai-log.md (drafted by Claude Code), and deployed the release to his own production server.

Assignment 10: Prameswara reviewed the merged implementation, independently performed the twelve local test stages in Codespaces, verified gameplay and API access restrictions, checked mobile and light-mode appearance, backed up his production database, deployed the Release build to his own EC2 server, verified the AddFeudGame migration and live gameplay, and updated the README with these results. He did not generate a second migration or modify Daniel's game implementation during this verification.

Each student maintains a complete copy of the repository and is responsible for understanding the complete submitted application.

Each student separately configures and maintains their own production infrastructure, including:

- AWS EC2
- Elastic IP
- DNS
- production PostgreSQL
- production configuration
- Google OAuth configuration
- Groq API key and production configuration
- HTTPS

---

# AI Usage

AI tools, including ChatGPT and Claude, were used as development and learning aids.

AI assistance included:

- explaining ASP.NET Core MVC concepts
- explaining HTTP request flow
- reviewing form processing and model binding
- explaining ASP.NET Core Identity
- reviewing role-based authorization
- explaining Entity Framework Core
- debugging PostgreSQL issues
- reviewing user-ownership logic
- reviewing question CRUD behavior
- checking administrator workflows
- explaining deployment commands
- explaining CSS Grid, Flexbox, media queries, CSS isolation, and dark mode
- reviewing responsive layouts at different viewport widths
- designing the response and category tables, the Groq request, and the validation of the AI's output
- explaining `HttpClient`, JSON parsing, rate limits, and `IMemoryCache`
- designing the Ordering Game, the `GameAttempt` table, its unique indexes, and server-side scoring
- explaining EF Core migrations and adopting them on an existing database
- explaining the DOM, events, and the JavaScript used for sorting, filtering, and reordering
- Assignment 9: assistance with API and dashboard implementation, including generated replacement controller, Razor, JavaScript, and CSS code, debugging, and test planning
- reviewing documentation
- helping identify mismatches between assignment requirements and application behavior
- Assignment 10 (an AI-assisted assignment): Claude Code (Claude Opus 5.5) in VS Code generated the Survey Feud implementation (service, controllers, views, JavaScript, accessibility fixes) in small steps that Daniel reviewed, following the rules in CLAUDE.md; Claude in chat reviewed each step's output and gave test and deployment commands. Daniel ran every command, generated the migration himself, and verified the results. The prompts, the AI's mistakes and how they were corrected, and the verification evidence are recorded in docs/A10-ai-log.md.

For Assignment 10, Prameswara used ChatGPT to review the merged source, organize independent tests, interpret browser and API results, troubleshoot deployment commands, and draft this README update. Prameswara executed the commands and verified the results himself. ChatGPT initially assumed the wrong local question ID (8 instead of 9) and provided a placeholder SSH key path that had to be replaced with the existing key path. The distinction between the Codespaces build terminal and the AWS SSH terminal also required clarification. These errors were corrected before the successful deployment.

AI-generated suggestions were reviewed and tested during development. Assignment 9 assistance included generated implementation code, not only conceptual explanations. The team must review this use against the instructor’s Assignment 9 AI restrictions before submission.

Both students are responsible for understanding the submitted code and being able to explain how it works during the course code review.

---

# Known Problems / Incomplete Requirements

No known major Assignment 8 requirements were intentionally left incomplete. For Assignment 9, see the testing and known limitations sections above; production verification remains pending. For Assignment 10, both production deployments and the independent local test stages are documented above. Remaining accessibility checks and known limitations are listed in the Assignment 10 Testing and Known Limitations sections.

The application has been tested with:

- the seeded admin account
- seeded `user` accounts
- the seeded roleless Rando account
- newly registered local accounts
- first-time Google-created accounts
- user-owned demographics
- question creation
- question editing
- draft deletion
- submission for review
- administrator question review
- database reset and reseeding
- light and dark mode on pages tested in earlier assignments (native light mode for Assignment 9 remains pending)
- the Demographics edit page at phone and desktop widths
- the Spin and Spell responsive layout at 375, 700, 850, 1100, 1500, and 1900 pixels

Transitive NuGet packages that reported vulnerability warnings are pinned to patched versions in `SurveySays.csproj`.

The Spin and Spell pages are static layouts. The game is not playable.

Assignment 7 limitations:

- Each categorization request sends at most `Groq:MaxResponsesPerRequest` (default 40) uncategorized responses. Larger sets are categorized by running the request again.
- AI proposals live in `IMemoryCache`; they are lost when the application restarts or after 20 minutes. The administrator simply asks again.
- The administrator can approve or reject a whole proposal but cannot yet change individual assignments before approving.
- Groq's free plan has rate limits; when one is hit, a message is shown and nothing is changed.
- Extra feature: the Answer Questions page also lists the user's own previous answers.

Assignment 8 limitations: see the "Assignment 8 Known Limitations" list in the Assignment 8 section (a question can be the active game only once, ties are broken alphabetically, and administrators cannot edit or delete results).

---

# Production Deployment Reminder

Assignment releases are published separately to each student's own production EC2 deployment.

Production URLs:

- Daniel: https://surveysayshub.com
- Prameswara: https://surveysayspram.com

Before submission, the team verifies that:

- the application builds
- the Git repository contains the current code
- production deployment is updated
- required pages load
- authorization rules behave correctly
- seeded accounts work
- user-owned data is separated correctly
- question workflows work
- administrator workflows work
- the CSS and Layout article and the three Spin and Spell pages load
- the production database is backed up as appropriate and the existing Assignment 8 migrations are applied; `RegisterInitialSchema.sql` is used only once for an older database that still requires migration registration
- the Ordering Game can be activated by an admin and played once by a user in production
- the Groq key and model are configured in production and one categorization works
- light and dark mode work
- HTTPS works
- the Demographic Insights dashboard and aggregate API work on both production deployments
- production Swagger is unavailable
- the two Assignment 9 encyclopedia pages load
- the Assignment 10 migration (AddFeudGame) is applied after a database backup, and the Survey Feud round can be activated by an admin and played once by a user in production
- the final repository is submitted to Gradescope
