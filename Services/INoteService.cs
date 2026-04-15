using QuickNotes.Models;
using QuickNotes.Models.DTOs;

namespace QuickNotes.Services;

public interface INoteService
{
    Task<ApiResponse<List<NoteDto>>> GetAsync(NoteQuery query);
    Task<ApiResponse<NoteDetailDto>> GetByIdAsync(int id);
    Task<ApiResponse<List<NoteDto>>> SearchAsync(string? q);
    Task<ApiResponse<NoteDto>> CreateAsync(NoteCreateDto dto);
    Task<ApiResponse<NoteDto>> UpdateAsync(int id, NoteUpdateDto dto);
    Task<ApiResponse> DeleteAsync(int id);
    Task<ApiResponse<List<NoteHistoryDto>>> GetHistoryAsync(int id);
}
