using QuickNotes.Models.Enums;

namespace QuickNotes.Models.Entities;

public class NoteHistory
{
    public int Id { get; set; }

    public int NoteId { get; set; }
    public Note Note { get; set; } = null!;

    public NoteAction Action { get; set; }
    public DateTime ActionDate { get; set; } = DateTime.UtcNow;
    public string? Details { get; set; }
}
