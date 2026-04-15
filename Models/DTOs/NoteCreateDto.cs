using System.ComponentModel.DataAnnotations;
using QuickNotes.Models.Enums;

namespace QuickNotes.Models.DTOs;

public class NoteCreateDto
{
    [Required, MaxLength(250)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(4000)]
    public string? Content { get; set; }

    public NoteCategory Category { get; set; } = NoteCategory.Personal;

    public DateTime? ReminderDate { get; set; }

    [Required, EmailAddress, MaxLength(256)]
    public string CreatedByEmail { get; set; } = string.Empty;
}
