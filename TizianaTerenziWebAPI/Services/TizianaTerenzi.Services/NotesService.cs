namespace TizianaTerenzi.Services
{
    using AutoMapper;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public class NotesService : INotesService
    {
        private readonly IMapper mapper;

        private readonly IRepository<Note> notesRepository;

        public NotesService(IRepository<Note> productsTypesRepository, IMapper mapper)
        {
            this.notesRepository = productsTypesRepository;
            this.mapper = mapper;
        }

        public bool Any()
        {
            return this.notesRepository
                .All()
                .Any();
        }

        public async Task<bool> CreateNoteAsync(string noteName)
        {
            Note note = new Note
            {
                Name = noteName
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

        public NoteServiceModel FindByName(string noteName)
        {
            var note = this.notesRepository
                .All()
                .AsEnumerable() // EntityFramework Core >= 3.0.0
                .Select(note => this.mapper.Map<NoteServiceModel>(note))
                .SingleOrDefault(note => note.Name == noteName);

            return note;
        }

        public IEnumerable<NoteServiceModel> GetAllNotes()
        {
            return this.notesRepository
                .All()
                .Select(note => this.mapper.Map<NoteServiceModel>(note))
                .AsEnumerable() // Entity Framework >= 3.0.0
                .OrderBy(note => note.Name);
        }
    }
}
