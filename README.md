# People Directory (WPF)

A Windows desktop app that adds people to a SQL Server table and lists them, built with **WPF** and **Entity Framework 6** (database-first, EDMX model).

Built in November 2020.

## Features

- **Write** window: enter a first and last name and save. Input is validated (required, at most 50 characters) and errors are shown in a dialog instead of crashing the app.
- **Read** window: load every person into a data grid.
- Each database call opens and disposes its own EF context.

## Project layout

| File | Purpose |
| --- | --- |
| `MainWindow.xaml` | Start screen with Read and Write buttons |
| `WriteWindow.xaml(.cs)` | Add-a-person form and validation |
| `ReadWindow.xaml(.cs)` | Data grid of all people |
| `Person.edmx` | Entity Framework model of the `dbo.Person` table |

## Run it

Requirements: Visual Studio 2019 or later with the **.NET desktop development** workload, and SQL Server Express.

1. Create the table:
   ```sql
   CREATE TABLE dbo.Person (
       Id INT NOT NULL PRIMARY KEY,
       Firstname NVARCHAR(50) NOT NULL,
       Lastname NVARCHAR(50) NOT NULL
   );
   ```
2. In `WPF/App.config`, change `data source=MSI\SQLEXPRESS;initial catalog=NABA` to your server and database.
3. Open `WPF.sln` and press **F5**.
