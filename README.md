# CS3550-SurveySays-webSlingers

## Survey Says

Survey Says is an ASP.NET Core MVC web application created for CS 3550 Web Software Development I at the University of Utah.

The current version demonstrates MVC structure, HTTP request and response flow, form processing, model binding, ViewModels, client-side and server-side validation, accessibility, user authentication and role-based authorization with ASP.NET Core Identity, an Entity Framework Core-backed relational data model evolved with real migrations, PostgreSQL-backed persistence, Google sign-in, and production deployment to Linux servers running on AWS EC2.

## Team

Team Name: Web Slingers

Team Members:

- Daniel Endara Guarderas
  UID: [u1616359]    
  GitHub: https://github.com/SKYLEX843  
  Domain: https://surveysayshub.com

- Prameswara Wardhana
  UID: [u1558647]    
  GitHub: https://github.com/thebambeh  
  Domain: https://surveysayspram.com

Each student deployed Survey Says individually using their own AWS EC2 instance, Elastic IP, domain, and PostgreSQL database. The team collaborated on the shared application and encyclopedia articles.

## Description

Survey Says is an ASP.NET Core MVC application that will eventually allow users to provide demographic information, answer survey questions, compare responses among groups, and play games based on predicting survey responses.

Assignment 2 added an interactive demographics feature. Users can enter demographic information, receive validation feedback, save valid information temporarily, review saved information, and return to edit their responses.

Assignment 3 deploys the application to production Linux servers on AWS EC2, configures Nginx as a reverse proxy, enables HTTPS with trusted certificates, runs the application as a systemd service, and adds two additional encyclopedia articles covering deployment concepts.

Assignment 4 adds identity to the application. Survey Says now understands who its users are, persists users and roles in a PostgreSQL database using ASP.NET Core Identity, restricts pages and actions based on role, allows users to log in with a Google account, and adds an encyclopedia article explaining authentication, authorization, and how ASP.NET Core Identity implements both.

Assignment 5 introduces a real Object-Relational Mapping layer. Demographic information moves out of temporary, shared, in-memory storage and into its own per-user PostgreSQL table, managed with Entity Framework Core migrations instead of a schema recreated from scratch on every run. The application also gains a new Question feature: users propose freeform survey questions, submit them for review, and administrators approve or reject them with a reason. The `student` role is renamed to `user` throughout the application, newly registered accounts (whether through normal registration or Google sign-in) are automatically assigned the `user` role, and an Admin Dashboard lists all users and their roles and can reset and reseed the database on demand.

## Current Pages

- Home (public)
- About (requires login)
- Privacy (public)
- My Demographics — view and edit own information (any authenticated user; linked from the account Manage page)
- View another user's Demographics (admin only)
- My Questions — propose, edit, submit, and delete own unapproved questions (user role)
- Review Questions — approve or reject any question (admin only)
- Admin Dashboard — list users and roles, reset and reseed the database (admin only)
- Web Encyclopedia (any authenticated user)
  - Form Processing
  - HTTP Cycle
  - How a Web Request Reaches an ASP.NET Core Application
  - Overview of Publishing Steps
  - Authentication, Authorization, and ASP.NET Core Identity
- Register / Login / Logout / Manage Account (ASP.NET Core Identity, scaffolded)

## Technologies

- ASP.NET Core MVC
- .NET 10
- C#
- Razor / CSHTML
- HTML
- Bootstrap
- CSS
- JavaScript validation
- Git and GitHub
- ASP.NET Core Identity
- PostgreSQL
- Npgsql Entity Framework Core provider
- Entity Framework Core
- Entity Framework Core Migrations
- Google OAuth 2.0 (Google Sign-In)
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

4. Install PostgreSQL locally and set the `postgres` user's password to match the connection string below (see the Identity and Database section).

5. Configure the local database connection string and, if testing Google login, Google OAuth credentials in User Secrets:

   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=SurveySays;Username=postgres;Password=randomtext"
   dotnet user-secrets set "Authentication:Google:ClientId" "YOUR_CLIENT_ID"
   dotnet user-secrets set "Authentication:Google:ClientSecret" "YOUR_CLIENT_SECRET"
   ```

6. Build the application:

   ```bash
   dotnet build
   ```

7. Apply the Entity Framework Core migrations to create the database schema:

   ```bash
   dotnet ef database update
   ```

8. Run the application:

   ```bash
   dotnet run
   ```

   On every run, the application seeds the roles, accounts, and sample questions described below if they do not already exist.

9. Open the URL shown in the terminal.

## Assignment 5 Features: ORM, Per-User Demographics, Questions, and the Admin Dashboard

### From EnsureCreated to Real Migrations

Earlier assignments created the database schema with `EnsureCreatedAsync()`, which builds tables directly from the current C# model and has no concept of incremental schema change. Assignment 5 replaces this with Entity Framework Core migrations: `dotnet ef migrations add <Name>` records each schema change as its own migration file, and `dotnet ef database update` (or, at application startup, `context.Database.MigrateAsync()`) applies any migrations not yet reflected in the database's `__EFMigrationsHistory` table. This allows the schema to evolve over time — adding the `Demographics` and `Questions` tables, for example — without dropping and recreating the whole database on every change.

### Per-User Demographics

Demographic information is no longer a single static, in-memory record shared by the whole running application. It is now a `Demographic` entity stored in PostgreSQL, with a one-to-one relationship to `ApplicationUser` enforced by a unique index on the foreign key. Every authenticated user can view and edit their own demographic record from a link on their account Manage page; administrators can additionally view (but not edit) any other user's demographic record through `DemographicsController.ViewUser`.

### Questions

Users propose freeform survey questions through a new `Question` entity with its own workflow:

- **Draft** — a question only its author can see, edit, or delete.
- **PendingApproval** — submitted for review; the author can no longer edit or delete it.
- **Approved** / **Rejected** — set only by an administrator, who may also attach a rejection reason and note when rejecting.

`QuestionsController` (restricted to the `user` role) handles an author's own questions — creating, editing and deleting drafts, and submitting a draft for review. `AdminQuestionsController` (restricted to the `admin` role) handles reviewing every question in the system and setting its approval status. Ownership and status rules are enforced server-side in both controllers — for example, a user cannot edit another user's question, and cannot edit their own question once it has left the Draft state, regardless of what a submitted form claims.

### Role Rename and Automatic Role Assignment

The `student` role used in Assignment 4 is renamed to `user` throughout the application — in the seeded `AspNetRoles` table, every `[Authorize(Roles = "...")]` attribute, and the shared navigation. Newly created accounts are no longer left without a role: both normal Identity registration (`Areas/Identity/Pages/Account/Register.cshtml.cs`) and first-time Google sign-in (`Areas/Identity/Pages/Account/ExternalLogin.cshtml.cs`) now call `UserManager.AddToRoleAsync(user, "user")` immediately after the account is created, so every new account starts in the `user` role rather than with no role at all.

### Admin Dashboard

`AdminController`, restricted to the `admin` role, lists every user account and the role(s) each one holds. It also exposes a "Reset Database" action, protected against cross-site request forgery and guarded by a JavaScript confirmation prompt, which clears the `Questions`, `Demographics`, `GroceryItems`, and user tables and then re-runs the same seeding logic used at application startup — restoring the default admin, jim, jess, and rando accounts along with the sample questions, without needing a terminal or a fresh `dotnet ef database update`.

## Assignment 4 Features: Identity, Roles, and Authorization

### ASP.NET Core Identity

Survey Says uses ASP.NET Core Identity, backed by PostgreSQL through Entity Framework Core, to manage user accounts, passwords, roles, and authenticated sessions. Identity's scaffolded Razor Pages (under `Areas/Identity`) provide Register, Login, Logout, and account management, and are linked from the shared navigation through the `_LoginPartial` partial.

The classroom password policy is simplified in `Program.cs` to require only a minimum length of eight characters and at least one digit, rather than ASP.NET Core's stricter default.

### Seeded Roles and Accounts

On startup, `Data/DbInitializerAndSeeder.cs` seeds two roles and four accounts, without duplicating them on subsequent runs:

| Role     | Account                    | Password    |
|----------|-----------------------------|-------------|
| admin    | admin@surveysays.org         | xyzzy123    |
| user     | jim@surveysays.org           | xyzzy123    |
| user     | jess@surveysays.org           | xyzzy123    |
| (none)   | rando@rando.com               | xyzzy123    |

`rando@rando.com` can authenticate but has no role, demonstrating that authentication (confirming identity) and authorization (deciding permissions) are separate concerns. `jim` and `jess` are additionally seeded with sample survey questions in a mix of Draft, PendingApproval, and Approved states (see Assignment 5 Features above).

### Authorization Rules

| Page                                | Anonymous | Rando (no role) | User | Admin |
|--------------------------------------|:---------:|:----------------:|:----:|:-----:|
| Home / Privacy                       | ✅        | ✅               | ✅   | ✅    |
| About                                 | ❌        | ✅               | ✅   | ✅    |
| Web Encyclopedia                      | ❌        | ✅               | ✅   | ✅    |
| My Demographics (view / edit own)     | ❌        | ✅               | ✅   | ✅    |
| Another user's Demographics (view)    | ❌        | ❌               | ❌   | ✅    |
| My Questions (create / list / edit / delete own unapproved) | ❌ | ❌ | ✅ | ❌ |
| Review Questions (approve / reject / edit approved) | ❌ | ❌ | ❌ | ✅ |
| Admin Dashboard                       | ❌        | ❌               | ❌   | ✅    |

These rules are enforced with `[Authorize]` and `[Authorize(Roles = "...")]` attributes on the relevant controller actions in `HomeController`, `EncyclopediaController`, `DemographicsController`, `QuestionsController`, `AdminQuestionsController`, and `AdminController`, plus manual ownership and status checks inside `QuestionsController` and `AdminQuestionsController` that an attribute alone cannot express. The shared navigation additionally hides links to pages a signed-in user's role cannot access. The attributes and manual checks on the controller actions are the actual security boundary; the hidden navigation links are a usability improvement layered on top — requesting a restricted action's URL directly, without the required role or ownership, is rejected by the framework or the controller regardless of what the navigation shows.

### Google Login

Users may also sign in with a Google account. `Program.cs` registers Google authentication using a Client ID and Client Secret read from configuration — User Secrets in development, `appsettings.Production.json` in production — never committed to source control. A user who signs in with Google for the first time is created automatically as an `ApplicationUser` and, as of Assignment 5, is automatically assigned the `user` role, the same as a normal registration.

Each production deployment (each student's own EC2 and domain) registers its own Authorized JavaScript origin and redirect URI in the Google Cloud Console, matching that student's own domain.

### Authentication and Authorization Encyclopedia Article

`/Encyclopedia/AuthenticationAuthorization`

This article explains the difference between authentication and authorization, why authentication middleware must run before authorization middleware, and how ASP.NET Core Identity implements both — including which parts of Identity are handled automatically ("magic," such as scaffolded login pages and password hashing) and which parts still require application-specific code ("manual," such as seeding roles and hiding role-specific UI). It includes original diagrams illustrating the authentication/authorization flow, Identity's internal components, and role-based access across the application's pages.

## Assignment 2 Features

### Demographic ViewModel

The demographics form uses `DemographicViewModel` to represent the information displayed by the form and received by the controller.

The ViewModel contains:

- required demographic information
- encouraged optional information
- very optional personal information
- nullable properties for unanswered optional questions
- enums for fixed-choice questions
- Data Annotation validation attributes where appropriate

The required core information is:

- Birth year
- Country
- Highest level of education completed

## Demographics Form

The Demographics Edit page allows any authenticated user to enter or modify their own demographic information. Administrators can view, but not edit, another user's saved demographic information through a separate read-only page.

The form uses:

- `<fieldset>` and `<legend>` to group related questions
- visible labels for every form control
- a validation summary with `role="alert"`
- field-level validation messages
- appropriate number, text, Boolean, and select controls
- a link to the Privacy page
- the ASP.NET Core Form Tag Helper
- the validation scripts partial for browser-side validation

### Raw HTML and Tag Helpers

The first two controls are intentionally written with ordinary HTML:

- Birth year
- Country

Their `name` attributes exactly match the corresponding ViewModel property names so ASP.NET Core model binding can connect the submitted values to the ViewModel.

The remaining controls use ASP.NET Core Tag Helpers such as:

- `asp-for`
- `asp-items`
- `asp-validation-for`

This demonstrates both the HTML required by the browser and the HTML that ASP.NET Core can generate from Razor Tag Helpers.

## Model Binding

When the demographics form is submitted, the browser sends form-control name/value pairs to the server.

ASP.NET Core model binding creates a `DemographicViewModel` and matches submitted control names with ViewModel property names.

For example:

```html
name="Country"
```

is matched to:

```csharp
model.Country
```

## Validation

Validation is performed both through Data Annotation attributes and manually in the controller.

Attribute-based validation includes rules such as:

- Country is required.
- Country must contain between 2 and 100 characters.
- Country and region accept valid text input.
- Education level is required.
- Region cannot exceed 100 characters.
- Countries lived in must be between 1 and 250 when supplied.
- Number of siblings must be a valid non-negative value when supplied.
- Enum properties use `EnumDataType`.

### Manual Birth Year Validation

Birth year is intentionally validated manually in `DemographicsController`.

The controller verifies that:

- a birth year was supplied
- the year is at least 1900
- the year is not later than the current year

This is performed before checking `ModelState.IsValid`.

### Manual Full-Time Employment Validation

The relationship between full-time-job history and years worked is also validated manually.

- If the user has had a full-time job, years worked must be supplied and must be between 0 and 80.
- If the user has not had a full-time job, years worked must be blank.
- If full-time-job history is unanswered, years worked must also be blank.

Validation errors are added to `ModelState` and displayed next to the appropriate form control.

### Manual Question Review Validation

A rejection reason is intentionally validated manually in `AdminQuestionsController`, rather than with a Data Annotation on the entity: a rejection reason is required only when an administrator sets a question's status to Rejected, and is cleared whenever the status is anything else. This conditional, status-dependent rule is a better fit for controller-level validation than for an attribute that cannot see a sibling property's value.

## Valid and Invalid Submissions

If validation fails, the POST action returns the Edit view with the submitted ViewModel:

```csharp
return View(model);
```

This preserves the user's submitted values and displays validation errors.

If validation succeeds, the information is saved and the browser is redirected to the Demographics Index page:

```csharp
return RedirectToAction(nameof(Index));
```

This follows the Post-Redirect-Get pattern and prevents accidental duplicate form submission when the browser is refreshed.

## Demographics Storage

As of Assignment 5, demographic information is stored in a `Demographics` table in PostgreSQL, with a one-to-one relationship to the authenticated user who owns it, enforced by a unique index on the foreign key column. Each user has their own record, which persists across application restarts and is never shared with or visible to other non-admin users. This replaces the temporary, single-record, shared static storage used in Assignments 2 through 4.

## Demographics Index Page

The Demographics Index page displays the signed-in user's own saved information. If no demographic information has been saved yet for that user, the page displays a message and a link to add information. Administrators viewing another user's demographic information through `DemographicsController.ViewUser` see the same categorized, read-only layout without any edit controls.

If information has been saved, it is displayed in categorized tables:

- Core Information
- Current Location and Living
- Education and Work Experience
- Technology and Personal Characteristics
- Personality and Optional Information

Each table uses:

- `<caption>`
- `<th scope="col">`
- `<th scope="row">`
- Bootstrap `table`
- Bootstrap `table-striped`

Missing optional information is displayed as:

`Not provided`

Nullable Boolean values are displayed as:

- `Yes`
- `No`
- `Not provided`

The Index page only displays saved information and does not use form controls.

## Web Encyclopedia

The encyclopedia pages are handled by `EncyclopediaController` and are available to any authenticated user.

### Form Processing

`/Encyclopedia/FormProcessing`

The article **How Form Data Moves Through ASP.NET Core MVC** explains:

- GET and POST requests
- form-control name/value pairs
- the HTML `name` attribute
- model binding
- `DemographicViewModel`
- Data Annotation validation
- manual controller validation
- `ModelState`
- invalid POST behavior
- valid POST redirects
- Post-Redirect-Get
- temporary static storage

### How a Web Request Reaches an ASP.NET Core Application

`/Encyclopedia/RequestLifecycle`

This article explains the production request path and builds on the existing HTTP Cycle article.

It covers:

- domain names
- DNS resolution
- AWS Elastic IPs
- HTTPS and TLS
- Nginx as a reverse proxy
- `localhost:5000`
- Kestrel
- ASP.NET Core routing
- Controllers and Views
- the response returning to the browser

The team uses two separate production deployments:

- `surveysayshub.com` points to Daniel's deployment.
- `surveysayspram.com` points to Prameswara's deployment.

Each domain uses its own DNS configuration, Elastic IP, EC2 instance, and PostgreSQL database.

### HTTP Cycle

`/Encyclopedia/HttpCycle`

Explains the ASP.NET Core MVC HTTP request and response cycle:

1. The browser sends a request.
2. ASP.NET Core routing selects a controller and action.
3. The controller handles the request.
4. The controller returns a Razor View.
5. Razor generates HTML using the View and shared layout.
6. The server sends an HTTP response.
7. The browser renders the returned HTML.

### Overview of Publishing Steps (From Dev to Deployed)

`/Encyclopedia/PublishingOverview`

This article summarizes the steps necessary to deploy the application to a production Linux server.

It contains:

- a high-level overview
- a condensed walkthrough
- detailed appendices linked with in-page anchors
- supporting deployment diagrams

The article covers:

- purchasing a domain name
- creating and configuring an EC2 instance
- configuring ports 22, 80, and 443
- installing the ASP.NET Core 10 runtime
- allocating an Elastic IP
- configuring DNS
- publishing the application
- transferring published files to the Linux server
- configuring a systemd service
- configuring Nginx
- enabling HTTPS with Let's Encrypt and Certbot

### Authentication, Authorization, and ASP.NET Core Identity

`/Encyclopedia/AuthenticationAuthorization`

See "Assignment 4 Features" above for a summary of this article's content.

## Navigation

The shared navigation contains:

- Home (always visible)
- About (always visible; requires login to open)
- My Questions (visible to the `user` role)
- Review Questions (visible to the `admin` role)
- Admin Dashboard (visible to the `admin` role)
- Web Encyclopedia (visible to any authenticated user)
  - Form Processing
  - How a Web Request Reaches an ASP.NET Core Application
  - HTTP Cycle
  - Overview of Publishing Steps
  - Authentication, Authorization, and ASP.NET Core Identity
- Privacy (always visible)
- Login / Register / Logout (via `_LoginPartial`)
- My Demographics (linked from the account Manage page rather than the main navigation)

Navigation items that lead to role-restricted pages are hidden from users who lack the required role, in addition to the underlying controller actions being protected directly.

## Privacy

The Privacy page explains:

- what demographic information is collected
- why demographic information is useful
- which information may be skipped
- handling of personal and sensitive information
- how demographic information is stored
- limitations of the current prototype
- future improvements needed for production storage and security

## Accessibility

The application uses semantic and accessible HTML throughout the project.

Accessibility features include:

- one informative `<h1>` per page
- logical heading order
- semantic `<article>`, `<header>`, and `<section>` elements where appropriate
- `<fieldset>` and `<legend>` for related form questions
- visible form labels
- connected `for` and `id` attributes on ordinary HTML inputs
- accessible validation messages
- `role="alert"` on the validation summary
- accessible table captions and headers
- meaningful link text
- `Not provided` instead of blank cells for unanswered optional values
- descriptive `alt` text on encyclopedia diagrams
- native semantic controls where appropriate

## Assignment 3 Deployment

Each student individually deploys Survey Says using their own AWS EC2 instance.

### Production Domains

**Daniel Endara Guarderas**

https://surveysayshub.com

**Prameswara Wardhana**

https://surveysayspram.com

### Production Request Path

The production request path is:

```text
Browser
→ Domain / DNS
→ Elastic IP
→ AWS EC2
→ HTTPS / Nginx
→ localhost:5000
→ Kestrel / ASP.NET Core
→ Authentication / Authorization middleware
→ MVC Controller
→ PostgreSQL (Identity, Demographics, and Questions data)
→ Razor View
→ HTTP response
→ Browser
```

### AWS EC2

Each deployment runs on an AWS EC2 Ubuntu Linux instance.

The AWS security group allows the network ports required by the assignment:

- 22 for SSH
- 80 for HTTP
- 443 for HTTPS

The ASP.NET Core application's private port is not exposed directly to the public internet.

### Elastic IP and DNS

Each EC2 instance has its own AWS Elastic IP.

The Elastic IP provides a stable public address so the domain's DNS record does not need to change whenever the EC2 instance is stopped and started.

Each domain has an `A` record pointing to that student's Elastic IP.

The `www` version of the domain is also configured to reach the same deployment.

### ASP.NET Core Runtime

The production server uses the ASP.NET Core 10 runtime.

The runtime can be verified using:

```bash
dotnet --info
```

### Identity and Database (Assignments 4 and 5)

Each student installs PostgreSQL on both their development machine and their EC2 instance, and sets the `postgres` role's password identically on both (for classroom purposes only; this is not a production-appropriate practice).

The development connection string is stored in User Secrets and is never committed to source control. The production connection string is stored in `appsettings.Production.json` on the EC2 instance itself, which is also excluded from source control.

Google OAuth credentials (Client ID and Client Secret) follow the same pattern: User Secrets in development, `appsettings.Production.json` in production. Each student registers their own Google OAuth client, with Authorized JavaScript origins and redirect URIs matching both their local development URL and their own production domain.

On startup, `Data/DbInitializerAndSeeder.cs` seeds the `admin` and `user` roles and the four seed accounts described above, without duplicating them on subsequent restarts. The database schema itself is created and evolved using Entity Framework Core migrations (`dotnet ef database update`, or `context.Database.MigrateAsync()` at startup) rather than being recreated from scratch, so production deployments must apply any new migrations before restarting the service with updated code.

### Publishing

The application is published from the development environment using:

```bash
dotnet publish SurveySays/SurveySays.csproj -c Release
```

The production output is created under:

```text
SurveySays/bin/Release/net10.0/publish
```

The published files are then transferred to the production server over SSH. Files that exist only on the production server — `appsettings.Production.json` in particular — are not part of the published output and are left untouched by a normal deployment copy.

The course deployment workflow uses `rsync` to efficiently synchronize published files with the EC2 server.

### systemd

The application runs as a Linux `systemd` service named:

```text
surveysays.service
```

The service uses:

```text
/var/www/SurveySays
```

as its working directory and runs:

```text
SurveySays.dll
```

using the installed .NET runtime.

Useful service commands include:

```bash
sudo systemctl start surveysays
sudo systemctl stop surveysays
sudo systemctl restart surveysays
sudo systemctl status surveysays
```

The service is enabled so it can start automatically when the EC2 instance starts. Service logs, including unhandled startup exceptions, can be viewed with:

```bash
sudo journalctl -u surveysays -n 50 --no-pager
```

### Nginx

Nginx acts as the public-facing reverse proxy.

It listens for HTTP and HTTPS traffic and forwards requests internally to:

```text
http://localhost:5000
```

where Kestrel and the ASP.NET Core application are running.

This allows the ASP.NET Core application to remain behind Nginx instead of exposing its application port directly to the public internet.

### HTTPS

HTTPS is enabled using:

- TLS
- Let's Encrypt
- Certbot

Certbot obtains a trusted certificate for the domain and updates the Nginx configuration to support HTTPS.

HTTPS encrypts communication between the browser and server and allows the browser to verify the identity represented by the certificate.

## Updating the Production Application

After making changes to Survey Says:

1. Update the development copy of the project.
2. Add and apply any new Entity Framework Core migrations (`dotnet ef migrations add <Name>`, `dotnet ef database update`), including against the production database if the schema changed.
3. Publish the application again.
4. Transfer the updated published files to EC2.
5. Restart the Survey Says service.

For example:

```bash
dotnet publish SurveySays/SurveySays.csproj -c Release -r linux-x64 --self-contained false -o ./publish
```

After the new files are transferred:

```bash
sudo systemctl restart surveysays
sudo systemctl status surveysays
```

There is no need to recreate the EC2 instance, domain, Elastic IP, DNS records, Nginx configuration, systemd service, PostgreSQL installation, or HTTPS certificate for every application update. `appsettings.Production.json` and the PostgreSQL database itself are not overwritten by a normal publish/transfer, since they are not part of the published build output.

## Project Structure

- **Program.cs**  
  Configures and starts the ASP.NET Core application, including MVC, Razor Pages, Entity Framework Core with PostgreSQL, ASP.NET Core Identity, Google authentication, the authentication/authorization middleware pipeline, and database seeding on startup.

- **Data/ApplicationUser.cs**  
  The application's Identity user class, extending `IdentityUser`, with a navigation property to the user's own `Demographic` record.

- **Data/ApplicationDbContext.cs**  
  The Entity Framework Core database context for Identity and the application's own entities, extending `IdentityDbContext<ApplicationUser>`. Declares `DbSet`s for `GroceryItems`, `Demographics`, and `Questions`, and configures the unique index enforcing one `Demographic` record per user.

- **Data/DbInitializerAndSeeder.cs**  
  Seeds the `admin` and `user` roles, the four seed accounts, and sample questions for `jim` and `jess` on every run, without duplicating them on subsequent runs. Also invoked by the Admin Dashboard's Reset Database action.

- **Migrations/**  
  Entity Framework Core migration files recording each schema change (adding Identity's tables, then `Demographics`, then `Questions`) and the model snapshot they were generated from.

- **Models/DbModels/Demographic.cs**  
  The `Demographic` entity stored in PostgreSQL, with a required foreign key to the owning `ApplicationUser` and fields mirroring the demographics form.

- **Models/DbModels/Question.cs**  
  The `Question` entity, including its `QuestionType`, `QuestionStatus` (Draft, PendingApproval, Approved, Rejected), and `RejectionReason` enums, and separate `AuthorId`/`Author` and `ReviewerId`/`Reviewer` foreign keys to `ApplicationUser`.

- **Models/DbModels/GroceryItem.cs**  
  A simple entity used in an earlier in-class exercise, retained in the data model.

- **Controllers/HomeController.cs**  
  Handles the Home, About, and Privacy pages. About requires the user to be logged in.

- **Controllers/DemographicsController.cs**  
  Handles displaying, editing, validating, and saving a signed-in user's own demographic information, and a read-only view of another user's information for administrators.

- **Controllers/QuestionsController.cs**  
  Restricted to the `user` role. Handles creating, listing, editing, submitting, and deleting a user's own survey questions, enforcing ownership and Draft-only editing rules.

- **Controllers/AdminQuestionsController.cs**  
  Restricted to the `admin` role. Lists every question in the system and handles approving or rejecting them, including the conditionally required rejection reason.

- **Controllers/AdminController.cs**  
  Restricted to the `admin` role. Lists every user account and role, and exposes the Reset Database action.

- **Controllers/EncyclopediaController.cs**  
  Handles the HTTP Cycle, Form Processing, Request Lifecycle, Publishing Overview, and Authentication/Authorization encyclopedia pages. Available to any authenticated user.

- **Models/ViewModels/DemographicViewModel.cs**  
  Defines the demographics form data and its validation metadata.

- **Models/ViewModels/DemographicEnums.cs**  
  Defines fixed-choice demographic values used by select controls.

- **Models/ViewModels/QuestionViewModel.cs**  
  Defines the data submitted when a user creates or edits their own question.

- **Models/ViewModels/QuestionReviewViewModel.cs**  
  Defines the data submitted when an administrator reviews a question, including its status and optional rejection details.

- **Models/ViewModels/AdminUserListItemViewModel.cs**  
  Defines a single row of the Admin Dashboard's user/role listing.

- **Areas/Identity/**  
  Scaffolded ASP.NET Core Identity Razor Pages: Register, Login, Logout, and account management. `Register.cshtml.cs` and `ExternalLogin.cshtml.cs` additionally assign the `user` role to every newly created account.

- **Views/Demographics/Edit.cshtml**  
  Contains the demographics form.

- **Views/Demographics/Index.cshtml**  
  Displays the signed-in user's own saved demographic information using accessible tables.

- **Views/Demographics/ViewUser.cshtml**  
  Displays another user's saved demographic information, read-only, for administrators.

- **Views/Questions/**  
  Index, Create, and Edit views for a user's own questions.

- **Views/AdminQuestions/**  
  Index and Edit views for an administrator reviewing every question in the system.

- **Views/Admin/Index.cshtml**  
  The Admin Dashboard: the user/role listing and the Reset Database form.

- **Views/Encyclopedia/HttpCycle.cshtml**  
  Explains the HTTP request and response cycle.

- **Views/Encyclopedia/FormProcessing.cshtml**  
  Explains ASP.NET Core MVC form processing and model binding.

- **Views/Encyclopedia/RequestLifecycle.cshtml**  
  Explains how a production web request reaches the ASP.NET Core application through DNS, Elastic IP, HTTPS, Nginx, and Kestrel.

- **Views/Encyclopedia/PublishingOverview.cshtml**  
  Summarizes the deployment process from development to production and contains linked deployment appendices.

- **Views/Encyclopedia/AuthenticationAuthorization.cshtml**  
  Explains authentication, authorization, and how ASP.NET Core Identity implements both.

- **Views/Home/**  
  Contains Home, About, and Privacy Views.

- **Views/Shared/_Layout.cshtml**  
  Defines the shared navigation, page structure, footer, styles, and scripts, including role-conditional navigation links and the `_LoginPartial`.

- **Views/Shared/_LoginPartial.cshtml**  
  Scaffolded Identity partial providing Login, Register, and Logout links and the current user's display name.

- **wwwroot/**  
  Contains static assets such as CSS, JavaScript, images, Bootstrap, and supporting libraries.

- **wwwroot/images/Encyclopedia/**  
  Contains diagrams used by the encyclopedia articles.

## Division of Work

Survey Says was developed collaboratively by Daniel Endara Guarderas and Prameswara Wardhana.

The team collaborated on:

- application structure
- Controllers
- ViewModels
- Views
- demographics functionality
- form processing
- validation
- accessibility
- Identity, roles, and authorization rules
- Google login integration
- the Entity Framework Core data model and migrations
- the Questions feature and its approval workflow
- the Admin Dashboard
- encyclopedia articles
- testing
- documentation

For Assignment 3, each student individually configured and deployed their own production environment using their own:

- EC2 instance
- Elastic IP
- domain name
- DNS configuration
- systemd service
- Nginx configuration
- HTTPS certificate

For Assignment 4, each student additionally configured, on their own machine and EC2 instance:

- a PostgreSQL installation and database
- their own Google OAuth client and credentials

For Assignment 5, each student additionally applied the Entity Framework Core migrations introduced this assignment to their own development and production databases.

Both students are responsible for understanding and explaining the complete submission.

## AI Usage

Claude and ChatGPT were used as development and learning aids.

AI assistance was used for:

- explaining ASP.NET Core MVC concepts
- reviewing form processing
- debugging routing and validation issues
- reviewing accessibility
- checking project structure
- revising documentation
- understanding AWS EC2 deployment
- configuring systemd
- configuring Nginx
- understanding DNS and Elastic IPs
- configuring Let's Encrypt and Certbot
- reviewing deployment troubleshooting
- generating and reviewing encyclopedia diagrams
- explaining authentication versus authorization
- configuring ASP.NET Core Identity, PostgreSQL, and Entity Framework Core
- debugging PostgreSQL installation and password configuration
- debugging a malformed `appsettings.Production.json` that prevented the production service from starting
- configuring Google OAuth and diagnosing a `redirect_uri_mismatch` error caused by an incorrect development port
- designing the `Demographic` and `Question` entities and their Entity Framework Core mappings, including two separate foreign keys from `Question` to `ApplicationUser` (author and reviewer)
- setting up and recovering from an Entity Framework Core migrations conflict caused by mixing `EnsureCreatedAsync()`-created tables with a fresh migration, resolved with `dotnet ef database drop` followed by `dotnet ef database update`
- diagnosing a silent demographics save failure traced to a required `HairColor` field present on the ViewModel but missing from the Edit form, causing every save to fail server-side validation and redisplay the submitted (not saved) values
- designing and implementing the Questions approval workflow, including server-side ownership and status checks not expressible with authorization attributes alone
- renaming the `student` role to `user` throughout the application, distinguishing genuine role references from unrelated `IsCurrentlyStudent` demographic fields during the search
- adding automatic `user` role assignment to both the normal registration and first-time Google sign-in paths
- designing the Admin Dashboard's Reset Database action, including the foreign-key deletion order required before users can be removed
- updating project documentation to reflect Assignment 5's data model, authorization rules, and navigation changes

All AI-generated suggestions were reviewed, tested, and modified by the team before inclusion in the project.

## Known Limitations

Demographic information is now persisted per-user in PostgreSQL rather than in temporary shared storage, and survives an application restart.

Google-authenticated users are automatically assigned the `user` role on first sign-in, the same as a normal registration, rather than being left without a role.

The Admin Dashboard's Reset Database action deletes all user accounts, demographic records, grocery items, and questions before reseeding; it does not selectively back up or preserve any data created after the initial seed, which is an intentional simplification for a classroom reset tool rather than a production-appropriate feature.

These limitations are expected for the current assignment and will be addressed in future versions of the application.