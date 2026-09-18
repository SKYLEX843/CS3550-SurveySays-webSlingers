# CS3550-SurveySays-webSlingers

**Live domain:** https://surveysayshub.com (Daniel Endara Guarderas)
**Partner domain:** https://[PARTNER-DOMAIN-HERE] (Prameswara Wardhana)

## Survey Says

Survey Says is an ASP.NET Core MVC web application created for CS 3550 Web Software Development I at the University of Utah.

The current version demonstrates MVC structure, HTTP request and response flow, form processing, model binding, ViewModels, client-side and server-side validation, accessibility, and temporary in-memory storage, and production deployment to a Linux server on AWS EC2.

## Team

**Team Name:** Web Slingers

**Team Members:**
- Daniel Endara Guarderas: https://github.com/SKYLEX843 — domain: surveysayshub.com
- Prameswara Wardhana: https://github.com/thebambeh — domain: [PARTNER-DOMAIN-HERE]

## Description

Survey Says is an ASP.NET Core MVC application that will eventually allow users to provide demographic information, answer survey questions, compare responses among groups, and play games based on predicting survey responses.

Assignment 2 adds an interactive demographics feature. Users can enter demographic information, receive validation feedback, save valid information temporarily, review saved information, and return to edit their responses.

Assignment 3 deploys the application to a production Linux server on AWS EC2, configures Nginx as a reverse proxy, enables HTTPS with a trusted certificate, runs the application as a persistent systemd service, and adds two additional encyclopedia articles covering deployment concepts.

## Current Pages

- Home
- About
- Privacy
- Demographics
- Demographics Edit
- Web Encyclopedia
- HTTP Cycle
- Form Processing
- How a Web Request Reaches an ASP.NET Core Application
- Overview of Publishing Steps

## Technologies

- ASP.NET Core MVC
- C#
- Razor / CSHTML
- HTML
- Bootstrap
- CSS
- JavaScript validation
- Git and GitHub
- AWS EC2 (Ubuntu Linux)
- Nginx (reverse proxy)
- Let's Encrypt / Certbot (HTTPS)
- systemd (process management)
- rsync / SSH (deployment)

## Building and Running the Application

1. Clone the repository:

   `git clone https://github.com/SKYLEX843/CS3550-SurveySays-webSlingers.git`

2. Enter the repository directory:

   `cd CS3550-SurveySays-webSlingers`

3. Enter the application directory:

   `cd SurveySays`

4. Build the application:

   `dotnet build`

5. Run the application:

   `dotnet run`

6. Open the URL shown in the terminal.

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

The Demographics Edit page allows users to enter or modify demographic information.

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

`name="Country"`

is matched to:

`model.Country`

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

## Valid and Invalid Submissions

If validation fails, the POST action returns the Edit view with the submitted ViewModel:

`return View(model);`

This preserves the user's submitted values and displays validation errors.

If validation succeeds, the information is saved and the browser is redirected to the Demographics Index page:

`return RedirectToAction(nameof(Index));`

This follows the Post-Redirect-Get pattern and prevents accidental duplicate form submission when the browser is refreshed.

## Temporary Storage

For this assignment, the most recently saved demographic information is stored in a static `DemographicViewModel` field inside `DemographicsController`.

This storage is temporary:

- only one demographic record is stored
- newer saved information replaces the previous record
- the information is shared by the running application
- the information disappears when the application restarts
- the information is not stored in a database

Database storage and user-specific accounts are outside the scope of this assignment.

## Demographics Index Page

The Demographics Index page displays the currently saved information.

If no demographic information has been saved, the page displays a message and provides a link to add information.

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

The encyclopedia pages are handled by `EncyclopediaController`.

### HTTP Cycle

`/Encyclopedia/HttpCycle`

Explains the ASP.NET Core MVC HTTP request and response cycle:

1. The browser sends a request.
2. ASP.NET Core routing selects a controller and action.
3. The controller handles the request.
4. The controller returns a Razor view.
5. Razor generates HTML using the view and shared layout.
6. The server sends an HTTP response.
7. The browser renders the returned HTML.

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

Explains the production request path, building on the HTTP Cycle article:

- DNS resolution of the domain name
- the AWS Elastic IP and why it stays stable across server restarts
- the HTTPS/TLS handshake
- Nginx acting as a reverse proxy
- Kestrel receiving the forwarded request
- ASP.NET Core routing to a Controller and View
- the response returning back through the same layers

### Overview of Publishing Steps (From Dev to Deployed)

`/Encyclopedia/PublishingOverview`

Summarizes the steps used to deploy this application to production, with a high-level overview, a condensed walkthrough, and detailed appendices linked by in-page anchors:

- purchasing a domain name
- creating and configuring an EC2 instance
- installing the .NET runtime
- allocating an Elastic IP and configuring DNS
- publishing the app and transferring it with `rsync`
- running the app as a systemd service
- configuring Nginx as a reverse proxy
- enabling HTTPS with Let's Encrypt

## Navigation

The shared navigation contains:

- Home
- Demographics
- About
- Web Encyclopedia
  - Form Processing
  - How a Web Request Reaches an ASP.NET Core Application
  - HTTP Cycle
  - Overview of Publishing Steps
- Privacy

The Web Encyclopedia uses a Bootstrap dropdown menu with articles listed alphabetically.

## Privacy

The Privacy page explains:

- what demographic information is collected
- why demographic information is useful
- which information may be skipped
- handling of personal and sensitive information
- temporary static storage
- limitations of the current prototype
- future improvements needed for production storage and security

## Accessibility

The application uses semantic and accessible HTML throughout the project.

Accessibility features include:

- one informative `<h1>` per page
- logical heading order
- `<article>`, `<header>`, and `<section>` on encyclopedia pages
- `<fieldset>` and `<legend>` for related form questions
- visible form labels
- connected `for` and `id` attributes on ordinary HTML inputs
- accessible validation messages
- `role="alert"` on the validation summary
- accessible table captions and headers
- meaningful link text
- `Not provided` instead of blank cells for unanswered optional values
- descriptive `alt` text on all encyclopedia diagram images

## Deployment

The application is deployed to a production environment as follows:

- **Server:** AWS EC2 instance running Ubuntu Linux
- **Runtime:** ASP.NET Core runtime installed directly on the server
- **Process management:** the application runs as a systemd service (`surveysays.service`), which starts automatically on boot and restarts automatically if it crashes
- **Reverse proxy:** Nginx listens on ports 80/443 and forwards requests to the application running on `localhost:5000`
- **HTTPS:** enabled via Let's Encrypt/Certbot, with automatic certificate renewal
- **DNS:** an Elastic IP is assigned to the EC2 instance so the public IP address remains stable, and the domain's DNS A record points to that Elastic IP
- **Deployment process:** the application is built locally with `dotnet publish`, then transferred to the server with `rsync` over SSH; the systemd service is restarted to pick up new files

## Project Structure

- **Program.cs**  
  Configures and starts the ASP.NET Core application.

- **Controllers/HomeController.cs**  
  Handles the Home, About, and Privacy pages.

- **Controllers/DemographicsController.cs**  
  Handles displaying, editing, validating, saving, and redisplaying demographic information.

- **Controllers/EncyclopediaController.cs**  
  Handles the HTTP Cycle, Form Processing, Request Lifecycle, and Publishing Overview encyclopedia pages.

- **Models/ViewModels/DemographicViewModel.cs**  
  Defines the demographic form data and its validation metadata.

- **Models/ViewModels/DemographicEnums.cs**  
  Defines fixed-choice demographic values used by select controls.

- **Views/Demographics/Edit.cshtml**  
  Contains the demographics form.

- **Views/Demographics/Index.cshtml**  
  Displays saved demographic information using accessible tables.

- **Views/Encyclopedia/HttpCycle.cshtml**  
  Explains the HTTP request and response cycle.

- **Views/Encyclopedia/FormProcessing.cshtml**  
  Explains ASP.NET Core MVC form processing and model binding.

- **Views/Encyclopedia/RequestLifecycle.cshtml**  
  Explains how a web request reaches the deployed application in production, including DNS, Elastic IP, HTTPS, Nginx, and Kestrel.

- **Views/Encyclopedia/PublishingOverview.cshtml**  
  Summarizes the deployment process from development to production, with detailed appendices.

- **Views/Home/**  
  Contains Home, About, and Privacy views.

- **Views/Shared/_Layout.cshtml**  
  Defines the shared navigation, page structure, footer, styles, and scripts.

- **wwwroot/**  
  Contains static assets such as CSS, JavaScript, images, Bootstrap, and supporting libraries.

- **wwwroot/images/Encyclopedia/**  
  Contains diagram images used by the deployment-related encyclopedia articles.

## Division of Work

The assignment was completed through pair programming.

Both team members worked on the project structure, controllers, ViewModel, views, form processing, validation, accessibility, deployment, testing, documentation, and code review.

Both team members are responsible for understanding and explaining the complete submission.

## AI Usage

Claude and ChatGPT were used as development and learning aids.

AI assistance was used for:

- explaining ASP.NET Core MVC concepts
- reviewing form processing
- debugging routing and validation issues
- reviewing accessibility
- checking project structure
- helping revise documentation
- walking through AWS EC2 deployment steps, systemd configuration, Nginx setup, and Let's Encrypt/Certbot usage
- generating diagram images for the deployment-related encyclopedia articles

All AI-generated suggestions were reviewed, tested, and modified by the team before inclusion in the project.

## Known Limitations

The demographics feature intentionally uses temporary static storage rather than a database.

The saved information:

- is not permanent
- disappears when the application restarts
- stores only the most recently saved demographic record
- is not associated with individual authenticated users

These limitations are expected for the current assignment and will be addressed in future versions of the application.