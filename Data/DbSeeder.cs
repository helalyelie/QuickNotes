using Microsoft.EntityFrameworkCore;
using QuickNotes.Models.Entities;
using QuickNotes.Models.Enums;

namespace QuickNotes.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        await db.Database.MigrateAsync();

        if (await db.Notes.IgnoreQueryFilters().AnyAsync()) return;

        var now = DateTime.UtcNow;

        var notes = new List<Note>
        {
            new() { Title = "Draft Q2 OKRs",            Content = "Outline team objectives for Q2 review.",               Category = NoteCategory.Work,     CreatedByEmail = "admin@quicknotes.local" },
            new() { Title = "Buy groceries",            Content = "Milk, bread, coffee, olive oil.",                       Category = NoteCategory.Personal, CreatedByEmail = "admin@quicknotes.local" },
            new() { Title = "Renew passport",           Content = "Expires in 6 months. Book consulate slot.",             Category = NoteCategory.Urgent,   CreatedByEmail = "admin@quicknotes.local" },
            new() { Title = "Call dentist",             Content = "Annual cleaning due.",                                  Category = NoteCategory.Personal, CreatedByEmail = "admin@quicknotes.local" },
            new() { Title = "Code review: payments",    Content = "Review PR #418 before EOD.",                            Category = NoteCategory.Work,     CreatedByEmail = "admin@quicknotes.local" },
            new() { Title = "Schedule annual medical",  Content = null,                                                    Category = NoteCategory.Personal, CreatedByEmail = "admin@quicknotes.local" },
            new() { Title = "Deploy hotfix",            Content = "Database connection pool fix ready.",                   Category = NoteCategory.Urgent,   CreatedByEmail = "admin@quicknotes.local",
                    ReminderDate = now.AddMinutes(3), IsReminderSent = false },
            new() { Title = "Prep demo slides",         Content = "Stakeholder demo next week.",                           Category = NoteCategory.Work,     CreatedByEmail = "admin@quicknotes.local",
                    ReminderDate = now.AddDays(3),   IsReminderSent = false },
            new() { Title = "Birthday — Sarah",         Content = "Pick up card + gift.",                                  Category = NoteCategory.Personal, CreatedByEmail = "admin@quicknotes.local",
                    ReminderDate = now.AddDays(7),   IsReminderSent = false },
            new() { Title = "Submit expense report",    Content = "March receipts already scanned.",                       Category = NoteCategory.Work,     CreatedByEmail = "admin@quicknotes.local",
                    ReminderDate = now.AddDays(-2),  IsReminderSent = true },
            new() { Title = "Pay electric bill",        Content = "Auto-pay failed last month; verify.",                   Category = NoteCategory.Personal, CreatedByEmail = "admin@quicknotes.local",
                    ReminderDate = now.AddDays(-5),  IsReminderSent = true }
        };

        db.Notes.AddRange(notes);
        await db.SaveChangesAsync();

        // Seed "Created" history for every note
        foreach (var n in notes)
        {
            db.NoteHistories.Add(new NoteHistory
            {
                NoteId = n.Id,
                Action = NoteAction.Created,
                Details = "Seeded sample note."
            });
        }

        // Seed "ReminderSent" history for the two already-sent notes
        foreach (var n in notes.Where(x => x.IsReminderSent))
        {
            db.NoteHistories.Add(new NoteHistory
            {
                NoteId = n.Id,
                Action = NoteAction.ReminderSent,
                Details = $"Reminder previously dispatched to {n.CreatedByEmail}."
            });
        }

        await db.SaveChangesAsync();
    }
}
