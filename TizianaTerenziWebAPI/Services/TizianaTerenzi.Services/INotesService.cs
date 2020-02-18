namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public interface INotesService
    {
        Task<bool> CreateNoteAsync(NoteServiceModel noteServiceModel);

        Task CreateNotesRangeAsync(IEnumerable<NoteServiceModel> notesServiceModels);

        IQueryable<Note> GetAllNotes();

        bool Any();
    }
}
