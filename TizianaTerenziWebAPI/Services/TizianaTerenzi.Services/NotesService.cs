namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public class NotesService : INotesService
    {
        private readonly IRepository<Note> notesRepository;

        public NotesService(IRepository<Note> productsTypesRepository)
        {
            this.notesRepository = productsTypesRepository;
        }

        public bool Any()
        {
            return this.notesRepository.All().Any();
        }

        public async Task<bool> CreateNoteAsync(NoteServiceModel noteServiceModel)
        {
            Note note = new Note
            {
                Name = noteServiceModel.Name
            };

            await this.notesRepository.AddAsync(note);
            int result = await this.notesRepository.SaveChangesAsync();

            return result > 0;
        }

        public async Task CreateNotesRangeAsync(IEnumerable<NoteServiceModel> noteServiceModels)
        {
            IEnumerable<Note> notes = noteServiceModels
               .Select(productType => new Note()
               {
                   Name = productType.Name
               });

            await this.notesRepository.AddRangeAsync(notes);
            await this.notesRepository.SaveChangesAsync();
        }

        public IQueryable<Note> GetAllNotes()
        {
            return this.notesRepository.All();
        }
    }
}
