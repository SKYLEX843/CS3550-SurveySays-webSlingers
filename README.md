# CS3550-SurveySays-webSlingers

## Survey Says

Survey Says is an ASP.NET Core MVC web application created for CS 3550 Web Software Development I at the University of Utah.

The current version demonstrates MVC structure, HTTP request and response flow, form processing, model binding, ViewModels, client-side and server-side validation, accessibility, temporary in-memory storage, and production deployment to Linux servers running on AWS EC2.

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

Each student deployed Survey Says individually using their own AWS EC2 instance, Elastic IP, and domain. The team collaborated on the shared application and encyclopedia articles.

## Description

Survey Says is an ASP.NET Core MVC application that will eventually allow users to provide demographic information, answer survey questions, compare responses among groups, and play games based on predicting survey responses.

Assignment 2 added an interactive demographics feature. Users can enter demographic information, receive validation feedback, save valid information temporarily, review saved information, and return to edit their responses.

Assignment 3 deploys the application to production Linux servers on AWS EC2, configures Nginx as a reverse proxy, enables HTTPS with trusted certificates, runs the application as a systemd service, and adds two additional encyclopedia articles covering deployment concepts.

## Current Pages

- Home
- About
- Privacy
- Demographics
- Demographics Edit
- Web Encyclopedia
- Form Processing
- HTTP Cycle
- How a Web Request Reaches an ASP.NET Core Application
- Overview of Publishing Steps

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

4. Build the application:

   ```bash
   dotnet build
   ```

5. Run the application:

   ```bash
   dotnet run
   ```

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

Each domain uses its own DNS configuration, Elastic IP, and EC2 instance.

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
→ MVC Controller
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

### Publishing

The application is published from the development environment using:

```bash
dotnet publish SurveySays/SurveySays.csproj -c Release
```

The production output is created under:

```text
SurveySays/bin/Release/net10.0/publish
```

The published files are then transferred to the production server over SSH.

The course deployment workflow uses `rsync` to efficiently synchronize published files with the EC2 server.

### systemd

The application runs as a Linux `systemd` service named:

```text
surveysays.service
```

The service uses:

```text
/home/ubuntu/SurveySays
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

The service is enabled so it can start automatically when the EC2 instance starts.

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
2. Publish the application again.
3. Transfer the updated published files to EC2.
4. Restart the Survey Says service.

For example:

```bash
dotnet publish SurveySays/SurveySays.csproj -c Release
```

After the new files are transferred:

```bash
sudo systemctl restart surveysays
sudo systemctl status surveysays
```

There is no need to recreate the EC2 instance, domain, Elastic IP, DNS records, Nginx configuration, systemd service, or HTTPS certificate for every application update.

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
  Explains how a production web request reaches the ASP.NET Core application through DNS, Elastic IP, HTTPS, Nginx, and Kestrel.

- **Views/Encyclopedia/PublishingOverview.cshtml**  
  Summarizes the deployment process from development to production and contains linked deployment appendices.

- **Views/Home/**  
  Contains Home, About, and Privacy Views.

- **Views/Shared/_Layout.cshtml**  
  Defines the shared navigation, page structure, footer, styles, and scripts.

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

All AI-generated suggestions were reviewed, tested, and modified by the team before inclusion in the project.

## Known Limitations

The demographics feature intentionally uses temporary static storage rather than a database.

The saved information:

- is not permanent
- disappears when the application restarts
- stores only the most recently saved demographic record
- is not associated with individual authenticated users

These limitations are expected for the current assignment and will be addressed in future versions of the application.