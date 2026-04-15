using System.ComponentModel.DataAnnotations;
using QuickNotes.Models.Enums;

namespace QuickNotes.Models.DTOs;

public class NoteUpdateDto
{
    [Required, MaxLength(250)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Content { get; set; }

    public NoteCategory Category { get; set; }

    public DateTime? ReminderDate { get; set; }
}
