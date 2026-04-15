using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuickNotes.Data;
using QuickNotes.Models;
using QuickNotes.Models.DTOs;
using QuickNotes.Models.Entities;
using QuickNotes.Models.Enums;

namespace QuickNotes.Services;

public class NoteService : INoteService
{
    private readonly ApplicationDbContext _db;
    private readonly IMapper _mapper;

    public NoteService(ApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<ApiResponse<List<NoteDto>>> GetAsync(NoteQuery query)
    {
        var q = _db.Notes.AsNoTracking().AsQueryable();

        if (query.Category.HasValue) q = q.Where(n => n.Category == query.Category.Value);
        if (query.From.HasValue)     q = q.Where(n => n.CreatedAt >= query.From.Value);
        if (query.To.HasValue)       q = q.Where(n => n.CreatedAt <= query.To.Value);

        var results = await q.OrderByDescending(n => n.CreatedAt).ToListAsync();
        return ApiResponse<List<NoteDto>>.Ok(_mapper.Map<List<NoteDto>>(results));
    }

    public async Task<ApiResponse<NoteDetailDto>> GetByIdAsync(int id)
    {
        var note = await _db.Notes
            .AsNoTracking()
            .Include(n => n.History.OrderByDescending(h => h.ActionDate))
            .FirstOrDefaultAsync(n => n.Id == id);

        if (note is null) return ApiResponse<NoteDetailDto>.Fail("Note not found.");
        return ApiResponse<NoteDetailDto>.Ok(_mapper.Map<NoteDetailDto>(note));
    }

    public async Task<ApiResponse<List<NoteDto>>> SearchAsync(string? q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return ApiResponse<List<NoteDto>>.Fail("Search term is required.");
        }

        var term = $"%{q.Trim()}%";
        var results = await _db.Notes
            .AsNoTracking()
            .Where(n => EF.Functions.Like(n.Title, term) ||
                        (n.Content != null && EF.Functions.Like(n.Content, term)))
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return ApiResponse<List<NoteDto>>.Ok(_mapper.Map<List<NoteDto>>(results));
    }

    public async Task<ApiResponse<NoteDto>> CreateAsync(NoteCreateDto dto)
    {
        var note = new Note
        {
            Title = dto.Title,
            Content = dto.Content,
            Category = dto.Category,
            ReminderDate = dto.ReminderDate,
            CreatedByEmail = dto.CreatedByEmail
        };
        _db.Notes.Add(note);
        await _db.SaveChangesAsync();

        _db.NoteHistories.Add(new NoteHistory
        {
            NoteId = note.Id,
            Action = NoteAction.Created,
            Details = "Note created."
        });
        await _db.SaveChangesAsync();

        return ApiResponse<NoteDto>.Ok(_mapper.Map<NoteDto>(note), "Note created.");
    }

    public async Task<ApiResponse<NoteDto>> UpdateAsync(int id, NoteUpdateDto dto)
    {
        var note = await _db.Notes.FindAsync(id);
        if (note is null) return ApiResponse<NoteDto>.Fail("Note not found.");

        note.Title = dto.Title;
        note.Content = dto.Content;
        note.Category = dto.Category;

        // If reminder date is reset to a future time, allow re-sending.
        if (dto.ReminderDate != note.ReminderDate)
        {
            note.ReminderDate = dto.ReminderDate;
            note.IsReminderSent = false;
        }

        await _db.SaveChangesAsync();

        _db.NoteHistories.Add(new NoteHistory
        {
            NoteId = note.Id,
            Action = NoteAction.Updated,
            Details = "Note updated."
        });
        await _db.SaveChangesAsync();

        return ApiResponse<NoteDto>.Ok(_mapper.Map<NoteDto>(note), "Note updated.");
    }

    public async Task<ApiResponse> DeleteAsync(int id)
    {
        var note = await _db.Notes.FindAsync(id);
        if (note is null) return ApiResponse.Fail("Note not found.");

        note.IsDeleted = true;
        await _db.SaveChangesAsync();

        // Note.IsDeleted now filters the note out of further queries, but we write
        // the history record before the filter takes effect on the next request.
        _db.NoteHistories.Add(new NoteHistory
        {
            NoteId = note.Id,
            Action = NoteAction.Deleted,
            Details = "Note soft-deleted."
        });
        await _db.SaveChangesAsync();

        return ApiResponse.Ok("Note deleted.");
    }

    public async Task<ApiResponse<List<NoteHistoryDto>>> GetHistoryAsync(int id)
    {
        var exists = await _db.Notes.AnyAsync(n => n.Id == id);
        if (!exists) return ApiResponse<List<NoteHistoryDto>>.Fail("Note not found.");

        var history = await _db.NoteHistories
            .AsNoTracking()
            .Where(h => h.NoteId == id)
            .OrderByDescending(h => h.ActionDate)
            .ToListAsync();

        return ApiResponse<List<NoteHistoryDto>>.Ok(_mapper.Map<List<NoteHistoryDto>>(history));
    }
}
