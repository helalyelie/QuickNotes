using System.ComponentModel.DataAnnotations;
using QuickNotes.Models.Enums;

namespace QuickNotes.Models.Entities;

public class Note
{
    public int Id { get; set; }

    [Required, MaxLength(250)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Content { get; set; }

    public NoteCategory Category { get; set; } = NoteCategory.Personal;

    public DateTime? ReminderDate { get; set; }
    public bool IsReminderSent { get; set; }

    [Required, EmailAddress, MaxLength(256)]
    public string CreatedByEmail { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; }

    public ICollection<NoteHistory> History { get; set; } = new List<NoteHistory>();
}
