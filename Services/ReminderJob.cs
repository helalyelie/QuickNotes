using Microsoft.EntityFrameworkCore;
using QuickNotes.Data;
using QuickNotes.Models.Entities;
using QuickNotes.Models.Enums;

namespace QuickNotes.Services;

/// <summary>
/// Hangfire recurring job: checks for due reminders every minute and "sends" them
/// (in this sample we log instead of actually emailing).
/// </summary>
public class ReminderJob
{
    public const string RecurringJobId = "send-reminders";

    private readonly ApplicationDbContext _db;
    private readonly ILogger<ReminderJob> _logger;

    public ReminderJob(ApplicationDbContext db, ILogger<ReminderJob> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        var now = DateTime.UtcNow;

        var due = await _db.Notes
            .Where(n => n.ReminderDate != null
                        && n.ReminderDate <= now
                        && !n.IsReminderSent)
            .ToListAsync();

        if (due.Count == 0)
        {
            _logger.LogDebug("ReminderJob tick: no notes due at {Now}.", now);
            return;
        }

        foreach (var note in due)
        {
            _logger.LogInformation(
                "Sending reminder for note: {Title} to {Email}",
                note.Title, note.CreatedByEmail);

            note.IsReminderSent = true;

            _db.NoteHistories.Add(new NoteHistory
            {
                NoteId = note.Id,
                Action = NoteAction.ReminderSent,
                Details = $"Reminder dispatched to {note.CreatedByEmail} at {now:u}."
            });
        }

        await _db.SaveChangesAsync();
        _logger.LogInformation("ReminderJob processed {Count} due notes.", due.Count);
    }
}
