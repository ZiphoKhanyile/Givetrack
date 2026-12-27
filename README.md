<div align="center">
<img src="docs/banner.svg" alt="GiveTrack — donation and inventory tracker. C#, WinForms, SQL Server." width="100%">
</div>

**GiveTrack** is a Windows desktop app for a community organisation that collects donations and hands them out to schools. It replaces the notebook: every donation coming in, every item sitting in stock, and every distribution going out is recorded, so you can always answer "what do we have, who gave it, and where did it go?"

## Features

- **Dashboard** with live stat cards for the whole operation.
- **Log Donation** from a donor, with items and quantities.
- **Log Distribution** to a school, which draws the stock down.
- **Inventory** view of what is on hand right now.
- **Categories & Items** management, and a **Schools** register.
- **Reports** for donations and distributions.
- **Users**: two roles, `Admin` and `Staff`. There is no public signup; an admin creates accounts. Passwords are hashed with BCrypt.

## Tech

| | |
| :-- | :-- |
| Language / UI | C# 7, Windows Forms (.NET Framework 4.7.2) |
| Database | Microsoft SQL Server, via `System.Data.SqlClient` |
| Security | `BCrypt.Net-Next` password hashing, role-based screens |
| Structure | Repository classes per table (`Data/`), user controls per screen (`Controls/`), dialogs (`Dialogs/`) |

## Database

Seven tables: `Users`, `Donors`, `Categories`, `Items`, `Donations`, `Schools`, `Distributions`.

## Run it

You need **Visual Studio 2022** (with the .NET desktop workload) and **SQL Server** (Express or LocalDB is fine).

1. Create a database and run `GiveTrack/GiveTrack/Database/Schema.sql` against it.
2. Open `GiveTrack/GiveTrack/GiveTrack.slnx` in Visual Studio.
3. In `App.config`, point the `GiveTrackDb` connection string at your SQL Server instance.
4. Press **F5**.

The schema seeds a single admin account so you can sign in the first time (see the comment above the `INSERT` in `Schema.sql`). **Sign in and change that password straight away.**

## Project layout

```text
GiveTrack/GiveTrack/
├─ Controls/     Dashboard, LogDonation, LogDistribution, Inventory, Reports, ...
├─ Data/         one repository per table + DbConnectionFactory
├─ Database/     Schema.sql
├─ Dialogs/      category, item, school and user dialogs
├─ Models/       Entities.cs
├─ Security/     PasswordHasher.cs
├─ LoginForm.cs  MainForm.cs  Session.cs  Theme.cs
```

## Notes

Built as a second-year project at Mangosuthu University of Technology for a real community organisation.

<div align="center"><sub>Built by <a href="https://github.com/ZiphoKhanyile">Zipho Khanyile</a> · Durban, South Africa</sub></div>
