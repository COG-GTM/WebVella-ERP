<!--{"sort_order":2, "name": "getting-started", "label": "Getting started"}-->
# Getting started

## Setting up environment
 
1. We use Windows as the main development operating system. Linux also works with the `dotnet` CLI; see
[Build and run on Linux](#build-and-run-on-linux-command-line) below.

2. The WebVella ERP project is a set of .NET applications and libraries. Every project in `WebVella.ERP3.sln` targets `net10.0`,
so install the [.NET 10 SDK](https://dotnet.microsoft.com/download).

3. To build and run from an IDE, use Visual Studio 2026 or newer (or JetBrains Rider) with .NET 10 support.
You can also use the `dotnet` CLI only.

4. WebVella ERP uses a PostgreSQL database (we use PostgreSQL 16). Download it from https://www.postgresql.org/download/ .
If you don't have any management tool for PostgreSQL install also pgAdmin. You can download it from https://www.pgadmin.org/download/ .
The PostGIS extension is optional: the ERP tries to enable it and starts without it, but you can only create geography fields when it is installed.

## Start with seed project

1. Download or Clone the repository sources ($ git clone https://github.com/WebVella/WebVella-ERP-Seed.git ) .
This project contains ready to start web site project with all ERP libraries and resources installed from nuget packages.

2. Create an empty PostgreSQL database for the erp. When erp starts for first time, it will create 
necessary structure and data.

3. Edit the Config.json file and set the correct sql connection string. 

4. Run the project.

## Get, build and run the sources

1. Download or Clone the repository sources ($ git clone https://github.com/COG-GTM/WebVella-ERP.git) .

2. Create an empty PostgreSQL database for the erp. When erp starts for first time, it will create 
necessary structure and data.

3. Open the solution file WebVella.ERP3.sln with Visual Studio and build the solution. 
Set as startup  (if is not already set). Edit the Config.json file 
in project WebVella.Erp.Site and set the correct sql connection string. 
Also replace `Settings:Jwt:Key` with your own random value of at least 32 characters: the committed key is public, and anyone
who knows it can sign API tokens the site accepts.
You may also want to change other configuration values (like timezone), but is not required.

4. Run the application. The project is configured to open browser open on login screen when started. 
All erp functionality requires authentication. Use the default account email "**erp@webvella.com**" and password "**erp**"
to authenticate. 
Set the environment to Development before you start the site. Otherwise it runs in Production and the SDK plugin scripts
under `/_content/` are not served. The repository has no launch profile that sets it: in Visual Studio or Rider, add the
environment variable `ASPNETCORE_ENVIRONMENT` with the value `Development` to the WebVella.Erp.Site run configuration. If you
use `dotnet run` instead, run it from the `WebVella.Erp.Site` folder (the site reads its configuration from the current folder)
and set the variable first (PowerShell: `$env:ASPNETCORE_ENVIRONMENT="Development"`). Development shows detailed error pages,
so use it only on your own machine.

5. If you want to develop your own components or applications, be sure that the WebVella.Erp.Plugins.SDK is included in your solution.
This application will help you greatly to create and manage ERP objects like Entities and Relations, although its not required because
ERP API can used directly to create and manage these objects.

## Build and run on Linux (command line)

These steps were checked on Ubuntu 24.04 with the .NET 10 SDK and PostgreSQL 16. Linux file names are case-sensitive,
which needs two extra steps that Windows doesn't.

1. Clone the sources and add a `WebVella.ERP` link. The solution and several project files refer to the core library folder as
`WebVella.ERP`, but the folder is `WebVella.Erp`. The `chmod` makes the checkout readable only by you before step 3 puts a
database password in it; this matters on a machine other people can sign in to.
```
git clone https://github.com/COG-GTM/WebVella-ERP.git
chmod 700 WebVella-ERP
cd WebVella-ERP
ln -s WebVella.Erp WebVella.ERP
```

2. Install the time zone data. `WebVella.Erp.Site/Config.json` sets `TimeZoneName` to the Windows ID `FLE Standard Time`, which
.NET maps to `Europe/Kiev`. On Ubuntu 24.04 that name is only in the `tzdata-legacy` package; without it the first start fails
while creating the system entities (the log shows `System error 10060. Entity: user. Field: created_on`).
```
sudo apt-get install -y tzdata tzdata-legacy
```
You can instead set `TimeZoneName` in `WebVella.Erp.Site/Config.json` to a zone your system has, for example `UTC`.

3. Create the database user and the empty database. The connection string in `WebVella.Erp.Site/Config.json`
(`Settings:ConnectionString`) expects user `dev` and database `erp` on `localhost:5432`. Pick your own password instead of
the example `dev`, and put the same value in the connection string's `Password=` part. Use only letters and digits: a `;`
ends the value in the connection string, and quotes would need escaping in the JSON file.
`\password` asks for the password at a prompt, so it doesn't end up in your shell history.
These commands expect a server with no `dev` role and no `erp` database yet. If either already exists, a command fails: stop
there and use a fresh server, or pick other names and change them in the connection string too.
Local socket logins use peer authentication on Ubuntu, so a Linux account named `dev` could sign in as this role without the
password. If someone else on the machine has a Linux account with that name, pick another role name.
```
sudo -u postgres psql -c "CREATE ROLE dev LOGIN SUPERUSER;"
sudo -u postgres psql -c "\password dev"
sudo -u postgres createdb -O dev erp
```
The user must be a superuser: on first start the ERP creates the `uuid-ossp` extension and casts between built-in types
(`text`/`varchar` to `uuid`), which only a superuser can do. A superuser can read and change every database on the server,
so do this only on a local development server.
The connection string then holds that superuser's password in plain text, so don't commit your edited `Config.json`.
In the same file, replace `Settings:Jwt:Key` with your own random value of at least 32 characters, for example the output of
`openssl rand -hex 32`. The committed key is public, and anyone who knows it can sign API tokens this site accepts.

4. Build the solution.
```
dotnet build WebVella.ERP3.sln
```

5. Add a lowercase `config.json` link and start the site. The site reads `config.json` from the folder it runs in, while the
file in the repository is `Config.json`. Create the link after building and run with `--no-build`: building with both names
present fails with `NETSDK1022: Duplicate 'Content' items`. Remove the link before you build again.
Set `ASPNETCORE_ENVIRONMENT=Development`: without it the site starts in Production, where the plugin scripts under `/_content/`
(used by the SDK sitemap editor, page builder and page model editor) are not served from the build output.
Development also shows detailed error pages with stack traces, so use it only on your own machine. By default the site listens
only on `localhost`; don't expose a Development instance to other users or networks.
```
cd WebVella.Erp.Site
ln -s Config.json config.json
ASPNETCORE_ENVIRONMENT=Development dotnet run --no-build
```
The first start creates the ERP tables and data, which takes a minute or two. When the log shows
`Now listening on: http://localhost:5000`, open http://localhost:5000 and sign in with "**erp@webvella.com**" / "**erp**".
This administrator account and its password are public, so change the password after you first sign in.
