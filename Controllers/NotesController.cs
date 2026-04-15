using Microsoft.AspNetCore.Mvc;
using QuickNotes.Models.DTOs;
using QuickNotes.Services;

namespace QuickNotes.Controllers;

/// <summary>CRUD + search + history for notes.</summary>
[ApiController]
[Route("api/notes")]
public class NotesController : ControllerBase
{
    private readonly INoteService _notes;

    public NotesController(INoteService notes)
    {
        _notes = notes;
    }

    /// <summary>List notes, optionally filtered by category and/or creation-date range.</summary>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] NoteQuery query)
    {
        var result = await _notes.GetAsync(query);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Get a single note plus its full history log.</summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _notes.GetByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>Search notes by keyword (matches Title or Content).</summary>
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        var result = await _notes.SearchAsync(q);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Create a new note. Category and reminder are optional.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] NoteCreateDto dto)
    {
        var result = await _notes.CreateAsync(dto);
        return result.Success
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result)
            : BadRequest(result);
    }

    /// <summary>Update an existing note. Changing the ReminderDate resets IsReminderSent.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] NoteUpdateDto dto)
    {
        var result = await _notes.UpdateAsync(id, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    /// <summary>Soft-delete a note (sets IsDeleted = true, keeps the row).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _notes.DeleteAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    /// <summary>Return the history log for a note (most recent first).</summary>
    [HttpGet("{id:int}/history")]
    public async Task<IActionResult> History(int id)
    {
        var result = await _notes.GetHistoryAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }
}
