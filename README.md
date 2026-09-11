# CS3550-SurveySays-webSlingers

## Survey Says

Survey Says is an ASP.NET Core MVC web application created for CS 3550 Web Software Development I at the University of Utah.

The project currently demonstrates the structure of an MVC application, HTTP request/response flow, form processing, validation, accessibility, navigation, and temporary demographic-data storage.

## Team

**Team Name:** Web Slingers

**Team Members:**
- Daniel Endara Guarderas: https://github.com/SKYLEX843
- Prameswara Wardhana: https://github.com/thebambeh

## Description

Survey Says is an ASP.NET Core MVC application that will eventually allow users to create, share, and respond to surveys.

The current version includes informational pages from the walking-skeleton milestone as well as a demographics form-processing feature. Users can enter demographic information, receive validation feedback, save valid responses temporarily, review saved information, and edit previously submitted answers.

## Current Pages

- Home
- About
- Request Flow
- Form Processing
- Demographics
- Privacy

## Technologies

- ASP.NET Core MVC
- C#
- Razor / CSHTML
- HTML
- CSS
- Bootstrap
- Git and GitHub

## Building and Running the Application

1. Clone the repository:

   `git clone https://github.com/SKYLEX843/CS3550-SurveySays-webSlingers.git`

2. Enter the repository directory:

   `cd CS3550-SurveySays-webSlingers`

3. Enter the application directory:

   `cd SurveySays`

4. Restore dependencies and build:

   `dotnet build`

5. Run the application:

   `dotnet run`

   Or run with automatic reload:

   `dotnet watch`

6. Open the URL shown in the terminal.

## Features Added

- **Home page (`/Home/Index`)**  
  Introduces Survey Says, its purpose, intended users, and planned capabilities.

- **About page (`/Home/About`)**  
  Introduces the development team using semantic HTML such as `<section>`, `<article>`, `<nav>`, `<figure>`, lists, and accessible links.

- **Request Flow page (`/Home/RequestFlow`)**  
  Explains how an HTTP request moves from the browser through ASP.NET Core routing, a controller action, a Razor view, and back to the browser as HTML.

- **Form Processing page (`/Home/FormProcessing`)**  
  Explains the ASP.NET Core MVC form cycle, including GET and POST requests, model binding, validation, `ModelState`, valid and invalid submissions, redirect-after-POST, client-side validation, server-side validation, accessibility, and privacy.

- **Demographics page (`/Demographics/Index`)**  
  Displays saved demographic information in a two-column table or shows a helpful message when no information has been entered.

- **Demographics Edit page (`/Demographics/Edit`)**  
  Provides a form for entering and editing demographic information using ASP.NET Core tag helpers and validation.

- **Privacy page (`/Home/Privacy`)**  
  Explains what demographic information is collected, why it is collected, which information is optional, how sensitive information is handled, how the current prototype stores information, and how a production application should improve privacy and security.

- **Shared navigation (`Views/Shared/_Layout.cshtml`)**  
  Provides links to Home, Demographics, About, Request Flow, Form Processing, and Privacy.

## Demographics Form Processing

The demographics feature uses the standard ASP.NET Core MVC form-processing cycle.

1. The browser sends a GET request for `/Demographics/Edit`.
2. `DemographicsController.Edit()` returns the Edit view with either previously saved data or a new `Demographics` object.
3. The Razor view generates the HTML form.
4. The user submits the form using POST.
5. ASP.NET Core model binding copies the submitted values into a `Demographics` model.
6. Data annotations validate individual properties.
7. The controller performs cross-field validation where multiple answers depend on each other.
8. If `ModelState.IsValid` is false, the Edit view is returned with the submitted model so the user keeps their entries and sees validation messages.
9. If the model is valid, it is saved in temporary static storage and the controller redirects to the Index page.

Redirecting after a successful POST helps prevent accidental duplicate form submissions when the page is refreshed. :contentReference[oaicite:0]{index=0}

## Validation

Validation is performed at multiple levels:

- `[Required]` checks required fields.
- `[Range]` checks numeric limits.
- `[RegularExpression]` restricts fields such as country and state/region to valid text input.
- `asp-validation-for` displays property-specific validation messages.
- `asp-validation-summary` displays general or model-level errors.
- Controller validation checks relationships between multiple fields.

For example, if a user says they have never had a full-time job but enters a positive number of years worked full-time, the controller adds a validation error and redisplays the form. :contentReference[oaicite:1]{index=1}

Client-side validation provides quick feedback, but server-side validation is still required because browser validation can be bypassed. :contentReference[oaicite:2]{index=2}

## Temporary Data Storage

The demographics feature currently stores one `Demographics` object in a static variable inside `DemographicsController`.

This is only a temporary stand-in for a database:

- the data is shared by users of the running application
- the data may be lost when the application restarts
- it is not secure or permanent storage

A production version should use a secure database and associate information with authenticated users. :contentReference[oaicite:3]{index=3}

## Browser Request and HTTP Investigation

The Request Flow page documents the MVC request/response cycle using the site's own routing.

Example:

`GET /Home/RequestFlow HTTP/1.1`

ASP.NET Core routing maps the request to:

`HomeController.RequestFlow()`

The controller returns the corresponding Razor view, ASP.NET Core generates HTML, and the server returns an HTTP response such as:

`HTTP/1.1 200 OK`

`Content-Type: text/html`

The browser receives the HTML, builds the DOM, and displays the page.

## Privacy and Responsible Data Use

Demographic information can help evaluate whether a service reaches different communities, but it should not be used to discriminate against users, profile individuals without consent, or expose sensitive information.

The prototype clearly explains that its static storage is not secure or permanent. Optional and sensitive questions should allow users to decline where appropriate, and users can review or edit their saved information. :contentReference[oaicite:4]{index=4}

## Division of Work

The assignments were completed through pair programming. Both team members worked together on page structure, controller actions, form processing, validation, accessibility, privacy review, testing, and code review rather than dividing the project into isolated sections.

Both team members are responsible for understanding all submitted code.

## AI Usage

Claude and ChatGPT were used as development and learning aids.

AI assistance was used for:
- reviewing MVC structure
- explaining form processing and validation
- checking accessibility decisions
- reviewing documentation
- helping identify errors during testing

All AI-suggested code and text was reviewed, tested, and adjusted by the team before being committed.

## Known Problems / Incomplete Requirements

No known problems with the implemented walking-skeleton and demographics form-processing features.

Survey creation, survey response storage, authentication, and permanent database storage are planned future features and are outside the current assignment scope.

## Project Structure

- **Program.cs**  
  The application entry point. It registers services such as MVC, configures the HTTP request pipeline and routing, builds the application, and starts the server.

- **Controllers/**  
  Contains controller classes that receive routed requests and return views or other results. `HomeController` handles informational pages, while `DemographicsController` handles the demographics display and form-processing actions.

- **Models/**  
  Contains C# classes representing application data. `Demographics.cs` defines the demographic fields and their data-annotation validation rules.

- **Views/**  
  Contains Razor `.cshtml` files that generate the HTML returned to the browser.

- **Views/Home/**  
  Contains the Home, About, Privacy, Request Flow, and Form Processing views.

- **Views/Demographics/**  
  Contains the Demographics Index and Edit views.

- **Views/Shared/**  
  Contains shared view content, especially `_Layout.cshtml`, which provides the site header, navigation, `<main>` region, footer, styles, and scripts used by the other views.

- **wwwroot/**  
  Contains static browser resources such as CSS, JavaScript, images, and supporting libraries.

- **.gitignore**  
  Prevents generated files and local build output such as `bin/` and `obj/` from being committed to the repository.