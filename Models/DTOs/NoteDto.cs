using QuickNotes.Models.Enums;

namespace QuickNotes.Models.DTOs;

public class NoteDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Content { get; set; }
    public NoteCategory Category { get; set; }
    public DateTime? ReminderDate { get; set; }
    public bool IsReminderSent { get; set; }
    public string CreatedByEmail { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class NoteDetailDto : NoteDto
{
    public List<NoteHistoryDto> History { get; set; } = new();
}

public class NoteHistoryDto
{
    public int Id { get; set; }
    public NoteAction Action { get; set; }
    public DateTime ActionDate { get; set; }
    public string? Details { get; set; }
}

public class NoteQuery
{
    public NoteCategory? Category { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}
