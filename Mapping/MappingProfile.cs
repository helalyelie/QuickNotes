using AutoMapper;
using QuickNotes.Models.DTOs;
using QuickNotes.Models.Entities;

namespace QuickNotes.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Note, NoteDto>();
        CreateMap<Note, NoteDetailDto>()
            .IncludeBase<Note, NoteDto>()
            .ForMember(d => d.History, o => o.MapFrom(s => s.History));
        CreateMap<NoteHistory, NoteHistoryDto>();
    }
}
