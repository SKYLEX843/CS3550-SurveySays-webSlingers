# CS3550-SurveySays-webSlingers

## Survey Says

Survey Says is an ASP.NET Core MVC web application created for CS 3550 Web Software Development I at the University of Utah.

The current version demonstrates MVC structure, HTTP request and response flow, form processing, model binding, ViewModels, client-side and server-side validation, accessibility, ASP.NET Core Identity, role-based authorization, Entity Framework Core, PostgreSQL persistence, Google sign-in, user-owned database records, question-management workflows, and production deployment to AWS EC2. Assignment 6 adds site-wide dark mode, a restyled Demographics edit page, a responsive Spin and Spell dashboard, and an encyclopedia article on CSS and responsive layout.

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

Survey Says is an ASP.NET Core MVC application designed to support demographic information, survey questions, and future survey-response features.

Assignment 1 created the initial ASP.NET Core MVC walking skeleton, navigation, informational pages, HTTP request-flow material, accessible HTML structure, and shared project organization.

Assignment 2 added an interactive demographics feature using a ViewModel, model binding, validation, form processing, accessible form controls, and Post-Redirect-Get behavior.

Assignment 3 deployed the application to production Linux servers on AWS EC2 using Nginx, Kestrel, systemd, HTTPS, DNS, and Elastic IPs. It also added encyclopedia material explaining how a request reaches the deployed ASP.NET Core application and how the application is published.

Assignment 4 added ASP.NET Core Identity, PostgreSQL-backed user accounts, roles, authentication, authorization, Google login, and an encyclopedia article explaining authentication, authorization, and ASP.NET Core Identity.

Assignment 5 moves application-owned data into PostgreSQL through Entity Framework Core. Demographic information is now stored separately for each authenticated user rather than in shared static memory. Users with the `user` role can create and manage their own survey questions, while administrators can review questions, manage approval state, view system-wide information that is authorized for administrators, and use an Admin Dashboard. Newly created local and Google accounts are automatically assigned the `user` role.

Assignment 6 focuses on CSS and responsive design. It adds site-wide light and dark modes, restyles the Demographics edit page with Bootstrap and CSS isolation, and builds the Spin and Spell game dashboard three ways: raw HTML, visual styling only, and a fully responsive CSS Grid and Flexbox layout. It also adds an encyclopedia article explaining CSS, dark mode, responsive layout, accessibility, and testing with browser developer tools.

## Current Pages

- Home — public
- About — public
- Privacy — public
- My Demographics — any authenticated user can view and edit their own information
- View another user's demographics — admin only
- My Questions — user role
- Propose a Question — user role
- Edit Question — user role for their own unapproved questions
- Review Questions — admin only
- Admin Dashboard — admin only
- Web Encyclopedia — any authenticated user
  - Form Processing
  - HTTP Cycle
  - How a Web Request Reaches an ASP.NET Core Application
  - Overview of Publishing Steps
  - Authentication, Authorization, and ASP.NET Core Identity
  - CSS, Layout, and Responsive Design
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
- Git and GitHub
- ASP.NET Core Identity
- Entity Framework Core
- Npgsql Entity Framework Core provider
- PostgreSQL
- Google OAuth 2.0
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

7. Build the application:

```bash
dotnet build
```

8. Run the application:

```bash
dotnet run
```

9. Open the URL displayed in the terminal.

The application initializes the database through Entity Framework Core and seeds the required roles, users, and initial application data.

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

When the Entity Framework Core database model changes while the project is using `EnsureCreated`, the database may also need to be recreated so that the schema matches the current C# entity model.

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

All four seeded accounts use:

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

Users in the `user` role can see:

- My Questions

Administrators can see an:

```text
Administrator Tools
```

dropdown containing:

- Review Questions
- Admin Dashboard

The demographics link is available from the authenticated user's Identity Profile page.

## Admin Dashboard

The Admin Dashboard is restricted to administrators.

It displays users and their assigned roles.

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

The project currently uses:

```csharp
await context.Database.EnsureCreatedAsync();
```

The seed process creates missing:

- roles
- users
- role assignments
- initial question data

without intentionally creating duplicate seed records every time the application starts.

Because this project currently uses `EnsureCreated` rather than applying migrations to an existing schema, the database must be recreated when necessary after incompatible entity/schema changes.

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

---

# Privacy

The Privacy page explains how demographic information is handled by the current application.

Demographic information is now associated with an authenticated account and persisted in PostgreSQL.

Normal authenticated users can access their own demographic information.

Administrators may view another user's demographic information through authorized administrator functionality.

The application still distinguishes required demographic information from optional information so users understand which fields they may leave unanswered.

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
- configuring authentication and authorization middleware
- configuring routing
- starting database initialization and seeding
- starting the web application

## `Controllers/`

The Controllers directory contains MVC controllers.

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

### `Models/ViewModels/`

Contains data structures specifically designed for Views and forms, including:

- `DemographicViewModel`
- `QuestionViewModel`
- `QuestionReviewViewModel`
- demographic enums and related presentation data

This separation prevents the application's web forms from directly exposing or trusting every property of a database entity.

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
- JavaScript
- Bootstrap resources
- site images
- encyclopedia diagrams

## CSS Isolation Files

Some Views have a matching `.cshtml.css` file in the same folder. ASP.NET Core adds a unique scope attribute to that View's elements and rewrites the selectors so the rules apply only to that View. The styles are bundled into `SurveySays.styles.css` at build time.

Examples:

- `Views/Demographics/Edit.cshtml.css`
- `Views/Encyclopedia/SpinOrSpellStyleOnly.cshtml.css`
- `Views/Encyclopedia/SpinOrSpell.cshtml.css`
- `Views/Shared/_Layout.cshtml.css`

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

### Jim and Jess

- My Questions available
- Web Encyclopedia available
- own demographics available
- administrator tools unavailable
- each user sees their own question list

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
- testing and debugging
- documentation

Each student maintains a complete copy of the repository and is responsible for understanding the complete submitted application.

Each student separately configures and maintains their own production infrastructure, including:

- AWS EC2
- Elastic IP
- DNS
- production PostgreSQL
- production configuration
- Google OAuth configuration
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
- reviewing documentation
- helping identify mismatches between assignment requirements and application behavior

AI-generated suggestions were reviewed, tested, and adjusted by the team before being included in the project.

Both students are responsible for understanding the submitted code and being able to explain how it works during the course code review.

---

# Known Problems / Incomplete Requirements

At the time of submission, no known major Assignment 6 requirements are intentionally left incomplete.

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
- light and dark mode on every page
- the Demographics edit page at phone and desktop widths
- the Spin and Spell responsive layout at 375, 700, 850, 1100, 1500, and 1900 pixels

Transitive NuGet packages that reported vulnerability warnings are pinned to patched versions in `SurveySays.csproj`.

The Spin and Spell pages are static layouts. The game is not playable.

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
- light and dark mode work
- HTTPS works
- the final repository is submitted to GradeScope