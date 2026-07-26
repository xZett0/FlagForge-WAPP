# FlagForge

A web based Capture The Flag platform built for CT050-3-2-WAPP (Web Applications), Group 41.
Built with ASP.NET Web Forms (C#, .NET Framework 4.8) and a local SQL Server database.

## What you need

- Visual Studio 2026 with the **ASP.NET and web development** workload.
- The **.NET Framework 4.8 targeting pack** (Visual Studio Installer > Individual components).
- **SQL Server Express 2026 LocalDB** (Visual Studio Installer > Individual components >
  "SQL Server Express 2026 LocalDB", under Cloud, database, and server). This gives you the
  `(LocalDB)\MSSQLLocalDB` engine the app connects to.

## Set up the database

1. Open Visual Studio, then go to **View > SQL Server Object Explorer**.
2. Expand `(localdb)\MSSQLLocalDB`. Right-click **Databases > Add New Database** and name it
   **`FlagForge`**.
3. Right-click the new `FlagForge` database > **New Query**.
4. Open `Database/schema.sql` from this project, copy all of it into the query window, and
   click **Execute**. This creates the tables and adds the sample data.

The app already has the connection string in `Web.config`, so no change is needed if you use
LocalDB.

## Run the site

1. Open `FlagForge.sln` in Visual Studio.
2. If prompted, let it **restore NuGet packages**.
3. Press **F5** to run.

## Test logins

The database comes with sample accounts and challenges.

- Admin: `admin` / `admin123`
- Members: `alice` / `Alice123`, `bob` / `Bob12345`, `carol` / `Carol123`

Sample flags for testing a submission are listed in the comment at the top of
`Database/schema.sql`.
