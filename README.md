# CS3550-SurveySays-webSlingers

## Survey Says

Survey Says is an ASP.NET Core MVC web application created for CS 3550 Web Software Development I at the University of Utah.

The purpose of this assignment is to build a walking skeleton of the application while practicing MVC structure, routing, semantic HTML, accessibility, and the HTTP request/response cycle.

## Team

**Team Name:** Web Slingers

**Team Members:**
- Daniel Endara Guarderas: https://github.com/SKYLEX843
- Prameswara Wardhana: https://github.com/thebambeh

## Description 
Description

Survey Says is an ASP.NET Core MVC web application that will let users create, share, and respond to surveys. This early milestone establishes the project's core site structure — a Home page, an About page introducing the team, and a learning-exercise page walking through how ASP.NET Core MVC handles an HTTP request from browser to rendered HTML.

## Current Pages

- Home
- About
- Request Flow
- Privacy

## Technologies

- ASP.NET Core MVC
- C#
- Razor / CSHTML
- HTML
- Bootstrap
- Git and GitHub
-CSS

## Running the Project

Building and Running the Application
Clone the repository: git clone https://github.com/your-github-username/CS3550-SurveySays-webSlin.git

Open the solution file (SurveySays.sln) in the IDE.

Restore dependencies and build: dotnet build
Run the application: dotnet run --project SurveySays

Open a browser to the URL shown in the console (typically https://localhost:xxxx) to view the site.

## Features Added
Home page (/Home/Index) — Introduces Survey Says, its purpose, intended users, and planned capabilities.
About page (/Home/About) — Introduces the team using semantic HTML (<section>, <article>, <nav>, <figure>, description lists, etc.).
Request Flow page (/Home/RequestFlow) — An educational "encyclopedia" page, including a diagram and written explanation, describing how ASP.NET Core MVC processes a browser request into an HTML response.
Updated shared navigation (_Layout.cshtml) linking all required pages.

## Browser Request and HTTP Investigation
We buiild a dedicated page (/Home/RequestFlow) that documents the full MVC request/response cycle, using the site's own routing.

The page includes both a diagram and a written explanation of this cycle so the information isn't conveyed by the image alone.

## Division of Work

The assingment was completed through pair programming, with both team members working together on page structure, controller actions, and accessibility review rather than splitting work into isolated pieces.

## AI Usage
We used Claude (Anthropic) and ChatGPT (OpenAI) as a development aid and all AI-suggested code and text was reviewed, tested, and adjusted by the team before being committed.

## Known Problems / Incomplete Requirements
* survey creation/response functionality is not yet implemented; this milestone covers only the informational/static pages.
* Note any accessibility items you haven't verified yet, e.g., color contrast, if CSS/styling is added later.

## PRAM CHECK THIS!!!
## Project Structure
* Program.cs: The application's entry point. It configures and builds the ASP.NET Core web host: registering services (like MVC controllers and views), setting up the HTTP request pipeline (middleware such as HTTPS redirection, static file serving, and routing), and starting the server that listens for incoming requests.

* Controllers/: Contains the C# classes that handle incoming requests. Each controller (e.g., HomeController) groups related action methods; each action method corresponds to one page or endpoint, decides what data or logic is needed, and returns a view (or other result) to send back to the browser.

* Views/: Contains the Razor (.cshtml) files that generate the HTML sent to the browser. Views are organized into subfolders matching their controller name (e.g., Views/Home/ holds the views for HomeController), and each view's file name matches the action method that renders it by default.

* Views/Shared/: Holds content used across multiple pages, most importantly _Layout.cshtml, which defines the common page structure (header, navigation, <main> region, and footer) that wraps every individual view so the site has a consistent look and consistent navigation without repeating that markup on every page.
* Models/: Intended to hold the C# classes representing the application's data (e.g., a survey, a question, a response) once that functionality is added. Models define the shape of the data that controllers pass to views for display, or receive back from user input.
* wwwroot/: The folder for static files served directly to the browser without going through a controller — CSS stylesheets, JavaScript files, images, and other client-side assets.