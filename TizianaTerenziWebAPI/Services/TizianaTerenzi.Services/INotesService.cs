namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using TizianaTerenzi.Services.Models;

    public interface INotesService
    {
        Task<bool> CreateNoteAsync(NoteServiceModel noteServiceModel);

        Task CreateNotesRangeAsync(IEnumerable<NoteServiceModel> notesServiceModels);

        IEnumerable<NoteServiceModel> GetAllNotes();

        NoteServiceModel FindByName(string noteName);

        bool Any();
    }
}
