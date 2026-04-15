# QuickNotes

A compact ASP.NET Core 8 Web API for jotting down notes with optional reminders. A **Hangfire** recurring job runs every minute, picks up notes whose reminder time has passed, logs the reminder (stand-in for "send email"), and writes an immutable audit record.

---

## Tech Stack

![.NET 8](https://img.shields.io/badge/.NET_8-512BD4?style=flat&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core_Web_API-512BD4?style=flat&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core_8-512BD4?style=flat&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat&logo=microsoftsqlserver&logoColor=white)
![Hangfire](https://img.shields.io/badge/Hangfire-B22222?style=flat)
![AutoMapper](https://img.shields.io/badge/AutoMapper-BE202E?style=flat)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=flat&logo=swagger&logoColor=black)

---

## Features

- **Notes CRUD** with soft delete (rows stay, `IsDeleted = true`, hidden by a global query filter)
- **Filtering**: `GET /api/notes?category=Urgent&from=2026-01-01&to=2026-04-15`
- **Keyword search**: `GET /api/notes/search?q=deploy` — matches Title or Content
- **History / audit log** per note (Created, Updated, Deleted, ReminderSent)
- **Hangfire recurring job** `send-reminders` (`Cron.Minutely`) picks up due reminders, logs them, marks `IsReminderSent = true`, and writes a `NoteHistory` row
- **Hangfire dashboard** at `/hangfire` — local requests only (safe default; add proper auth before exposing)
- **Swagger UI** at `/swagger` with XML-documented endpoints

---

## Architecture

Single-project, pragmatic layout:

```
QuickNotes/
├── QuickNotes.csproj
├── Program.cs                   <- DI, EF, Hangfire, Swagger, recurring job registration
├── appsettings.json             <- DefaultConnection (data) + HangfireConnection (jobs)
├── Controllers/
│   └── NotesController.cs
├── Data/
│   ├── ApplicationDbContext.cs  <- soft-delete filters, audit fields
│   ├── DbSeeder.cs              <- 10 sample notes (3 future reminders, 2 already sent)
│   └── Migrations/
├── Mapping/
│   └── MappingProfile.cs        <- AutoMapper
├── Models/
│   ├── ApiResponse.cs           <- { Success, Data, Message, Errors } envelope
│   ├── DTOs/
│   │   ├── NoteCreateDto.cs
│   │   ├── NoteUpdateDto.cs
│   │   └── NoteDto.cs           <- NoteDto, NoteDetailDto, NoteHistoryDto, NoteQuery
│   ├── Entities/
│   │   ├── Note.cs
│   │   └── NoteHistory.cs
│   └── Enums/
│       ├── NoteCategory.cs      <- Personal | Work | Urgent
│       └── NoteAction.cs        <- Created | Updated | Deleted | ReminderSent
└── Services/
    ├── INoteService.cs
    ├── NoteService.cs
    └── ReminderJob.cs           <- Hangfire job body
```

Hangfire stores its own job state in a separate SQL Server database (`QuickNotesHangfire`) so job metadata doesn't clutter the app's schema.

---

## Entities

### Note

| Column          | Type           | Notes                                |
| --------------- | -------------- | ------------------------------------ |
| Id              | int            | PK                                   |
| Title           | nvarchar(250)  | required                             |
| Content         | nvarchar(4000) | nullable                             |
| Category        | int            | enum (`Personal=1`, `Work=2`, `Urgent=3`) |
| ReminderDate    | datetime2 null |                                      |
| IsReminderSent  | bit            | set by `ReminderJob`                 |
| CreatedByEmail  | nvarchar(256)  | required                             |
| CreatedAt       | datetime2      | default `GETUTCDATE()`               |
| UpdatedAt       | datetime2      | auto-bumped on save                  |
| IsDeleted       | bit            | soft-delete flag                     |

### NoteHistory

| Column      | Type           | Notes                                      |
| ----------- | -------------- | ------------------------------------------ |
| Id          | int            | PK                                         |
| NoteId      | int            | FK → Notes, cascade                        |
| Action      | int            | enum (`Created`, `Updated`, `Deleted`, `ReminderSent`) |
| ActionDate  | datetime2      | default `GETUTCDATE()`                     |
| Details     | nvarchar(max)  | free-text context                          |

---

## API Endpoints

Every response is wrapped in `ApiResponse<T>`:

```json
{ "success": true, "data": {}, "message": "...", "errors": [] }
```

| Method | Route                               | Purpose                                                 |
| ------ | ----------------------------------- | ------------------------------------------------------- |
| GET    | `/api/notes`                        | List notes. Query: `category`, `from`, `to`.            |
| GET    | `/api/notes/{id}`                   | Single note with its full history log.                  |
| GET    | `/api/notes/search?q=keyword`       | Keyword search (Title or Content).                      |
| POST   | `/api/notes`                        | Create a note (returns 201 + location).                 |
| PUT    | `/api/notes/{id}`                   | Update. Changing `ReminderDate` resets `IsReminderSent`.|
| DELETE | `/api/notes/{id}`                   | Soft delete.                                            |
| GET    | `/api/notes/{id}/history`           | History log ordered by most recent.                     |

Plus:

| URL         | Purpose                                               |
| ----------- | ----------------------------------------------------- |
| `/swagger`  | Swagger UI                                            |
| `/hangfire` | Hangfire dashboard (local-only by default)            |

---

## The Reminder Job

`Services/ReminderJob.cs` is invoked every minute by Hangfire. Each tick it:

1. Loads notes where `ReminderDate <= UtcNow` and `IsReminderSent == false`
2. For each, logs `"Sending reminder for note: {Title} to {Email}"` via `ILogger`
3. Sets `IsReminderSent = true`
4. Writes a `NoteHistory` row with `Action = ReminderSent`
5. Persists everything in a single `SaveChangesAsync`

No actual email is sent — this sample uses logging to keep local setup zero-dependency. Swap the log line for an email provider (SendGrid, MailKit SMTP, etc.) in production.

---

## Running Locally

### Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB, Express, or full)
- `dotnet-ef`: `dotnet tool install --global dotnet-ef`

### 1. Clone + configure

```bash
git clone https://github.com/helalyelie/QuickNotes.git
cd QuickNotes
```

Two connection strings in `appsettings.json`:

```json
"DefaultConnection":   "Server=.\\SQLEXPRESS;Database=QuickNotesDb;...",
"HangfireConnection":  "Server=.\\SQLEXPRESS;Database=QuickNotesHangfire;..."
```

Common values for `Server=`:

| Setup              | Value                       |
| ------------------ | --------------------------- |
| SQL Server Express | `.\SQLEXPRESS`              |
| LocalDB            | `(localdb)\MSSQLLocalDB`    |
| Default instance   | `.` or `localhost`          |

### 2. Migrations

```bash
dotnet ef database update
```

Hangfire creates its own schema on first run — just make sure the account can connect to `HangfireConnection` and has `CREATE TABLE` permission there.

### 3. Run

```bash
dotnet run
```

The seeder creates 10 notes: 3 with future reminders, 2 already marked sent, plus one with `ReminderDate = UtcNow + 3 minutes` so you see the Hangfire job fire within a couple of ticks.

---

## Quick smoke test

1. Start the app, open `/swagger`.
2. `GET /api/notes` — returns 10 items.
3. Open `/hangfire` in another tab → **Recurring Jobs** → you'll see `send-reminders` with its `Cron.Minutely` schedule.
4. Wait 1–2 minutes. The job fires; the console shows `Sending reminder for note: Deploy hotfix to admin@quicknotes.local`.
5. `GET /api/notes/7` (or whatever id the Deploy-hotfix note got) — `isReminderSent` is now `true` and `history` contains a `ReminderSent` entry.

---

## License

Internal / private by default.
