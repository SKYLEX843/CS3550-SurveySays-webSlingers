# CS3550-SurveySays-webSlingers

## Survey Says

Survey Says is an ASP.NET Core MVC web application created for CS 3550 Web Software Development I at the University of Utah.

The current version demonstrates MVC structure, HTTP request and response flow, form processing, model binding, ViewModels, client-side and server-side validation, accessibility, ASP.NET Core Identity, role-based authorization, Entity Framework Core, PostgreSQL persistence, Google sign-in, and production deployment to AWS EC2.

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

Each student deployed Survey Says individually using their own AWS EC2 instance, Elastic IP, domain, PostgreSQL database, and Google OAuth configuration.

## Description

Survey Says is an ASP.NET Core MVC application designed to support demographic information, survey questions, and future survey-response features.

Assignment 2 introduced the demographics form, ViewModels, validation, model binding, and accessible form design.

Assignment 3 deployed the application to production Linux servers on AWS EC2 using Nginx, Kestrel, systemd, HTTPS, DNS, and Elastic IPs.

Assignment 4 added ASP.NET Core Identity, PostgreSQL-backed user accounts, roles, authorization, Google login, and an encyclopedia article explaining authentication and authorization.

Assignment 5 adds Entity Framework Core persistence for application data. Demographic information is stored per authenticated user in PostgreSQL rather than in shared static memory. Users with the `user` role can create and manage their own survey questions, while administrators can review questions, edit approved questions, and approve or reject questions. Assignment 5 also replaces the old `student` role with `user`, automatically assigns the `user` role to newly created accounts, and adds an Admin Dashboard.

## Current Pages

- Home — public
- About — public
- Privacy — public
- My Demographics — any authenticated user can view and edit their own information
- View another user's demographics — admin only
- My Questions — user role
- Review Questions — admin only
- Admin Dashboard — admin only
- Web Encyclopedia — any authenticated user
  - Form Processing
  - HTTP Cycle
  - How a Web Request Reaches an ASP.NET Core Application
  - Overview of Publishing Steps
  - Authentication, Authorization, and ASP.NET Core Identity
- Register / Login / Logout / Manage Account — ASP.NET Core Identity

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