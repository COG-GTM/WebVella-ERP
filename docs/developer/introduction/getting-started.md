<!--{"sort_order":2, "name": "getting-started", "label": "Getting started"}-->
# Getting started

## Setting up environment
 
1. We use Windows 10 and Windows 2012 Server as development operating systems. Update your windows before continue installing required software. 
*Other operating systems - when we get more experience we will extend this document.*
 
2. The WebVella ERP project is a set of .NET Core application and libraries. 
If you want to run, develop and extend it, first you need .NET Core framework installed.
At the moment of creating this document we use .NET Core version 2.1.
Go to https://dotnet.microsoft.com/download download latest SDK and Runtime and install both.

3. You will also need the Microsoft Visual Studio to build and run the project. 
We use Visual Studio Community 2017 version and it can be downloaded from https://visualstudio.microsoft.com/downloads/ . 
Note its free for open-source contributors like ourself. Once its installed, check notifications panel for updates and install them.

4. WebVella ERP use PotgreSQL database. You can go download the latest version from https://www.postgresql.org/download/ . 
If you don't have any management tool for PostgreSQL install also pgAdmin. You can download it from https://www.pgadmin.org/download/ . 

## Start with seed project

1. Download or Clone the repository sources ($ git clone https://github.com/WebVella/WebVella-ERP-Seed.git ) .
This project contains ready to start web site project with all ERP libraries and resources installed from nuget packages.

2. Create an empty PostgreSQL database for the erp. When erp starts for first time, it will create 
necessary structure and data.

3. Edit the Config.json file and set the correct sql connection string. 

4. Set the `OIDC_ISSUER`, `OIDC_CLIENT_ID` and `OIDC_CLIENT_SECRET` environment variables (see below) and run the project.

## Get, build and run the sources

1. Download or Clone the repository sources ($ git clone https://github.com/WebVella/WebVella-ERP.git) .

2. Create an empty PostgreSQL database for the erp. When erp starts for first time, it will create 
necessary structure and data.

3. Open the solution file WebVella.ERP3.sln with Visual Studio and build the solution. 
Set as startup  (if is not already set). Edit the Config.json file 
in project WebVella.Erp.Site and set the correct sql connection string. 
You may also want to change other configuration values (like timezone), but is not required.

4. Run the application. The project is configured to open browser open on login screen when started. 
All erp functionality requires authentication through your OpenID Connect provider. Before starting the site, set the environment variables
`OIDC_ISSUER` (the provider's issuer URL), `OIDC_CLIENT_ID` and `OIDC_CLIENT_SECRET` for an application registered with the provider
(redirect URI `https://<host>/signin-oidc`, post-logout redirect URI `https://<host>/signout-callback-oidc`); the site will not start without them.
Sign in with a provider account whose email matches an enabled ERP user, such as the default account "**erp@webvella.com**". 
The WebAssembly client (WebVella.Erp.WebAssembly) talks to the Project site (WebVella.Erp.Site.Project), which also needs `OIDC_WASM_CLIENT_ID`:
a separate public client (authorization code + PKCE, no secret, redirect URI `https://<wasm-host>/authentication/login-callback`,
post-logout redirect URI `https://<wasm-host>/authentication/logout-callback`) whose access tokens carry `OIDC_CLIENT_ID` in their
audience and the user's `email` claim (`email_verified`, if present, must be `true`) (e.g. via mappers), with the WASM origin allowed as a web origin (CORS) for the token exchange.
Without it the WebAssembly client cannot start.

5. If you want to develop your own components or applications, be sure that the WebVella.Erp.Plugins.SDK is included in your solution.
This application will help you greatly to create and manage ERP objects like Entities and Relations, although its not required because
ERP API can used directly to create and manage these objects.

