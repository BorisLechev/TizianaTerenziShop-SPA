using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TizianaTerenzi.Data;
using TizianaTerenzi.Data.Common;
using TizianaTerenzi.Data.Models;
using TizianaTerenzi.Services;
using TizianaTerenzi.Services.Models;
using Xunit;

namespace TizianaTerenzi.Tests
{
    public class NoteServiceTests
    {
        private readonly IRepository<Note> notesRepository;

        private readonly NotesService noteService;

        public NoteServiceTests()
        {
            var options = new DbContextOptionsBuilder<TizianaTerenziDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var dbContext = new TizianaTerenziDbContext(options);
            this.notesRepository = new EfRepository<Note>(dbContext);
            //this.noteService = new NotesService(this.notesRepository);
        }

        [Fact]
        public async Task AnyMethodShouldReturnTrue()
        {
            await this.noteService.CreateNoteAsync(new NoteServiceModel { Name = "Rose" });

            Assert.True(this.noteService.Any());
        }

        [Fact]
        public void AnyMethodShouldReturnFalse()
        {
            Assert.False(this.noteService.Any());
        }

        [Fact]
        public async Task CreateAsyncMethodShouldCreateNoteSuccessfully()
        {
            await this.noteService.CreateNoteAsync(new NoteServiceModel { Name = "Ambergris" });

            Assert.Equal(1, this.notesRepository.All().Count());
            Assert.Equal("Ambergris", this.notesRepository.All().First().Name);
        }

        [Fact]
        public async Task CreateRangeAsyncMethodShouldCreateNotesSuccessfully()
        {
            await this.noteService.CreateNotesRangeAsync(new List<NoteServiceModel>
            {
                new NoteServiceModel { Name = "Civet" },
                new NoteServiceModel { Name = "Oud" },
            });

            Assert.Equal(2, this.notesRepository.All().Count());
            Assert.Equal("Civet", this.notesRepository.All().First().Name);
            Assert.Equal("Oud", this.notesRepository.All().Last().Name);
        }

        //[Fact]
        //public async Task AllMethodShouldReturnCorrectValues()
        //{
        //    await this.noteService.CreateNotesRangeAsync(new List<NoteServiceModel>
        //    {
        //        new NoteServiceModel { Name = "Civet" },
        //        new NoteServiceModel { Name = "Oud" },
        //    });

        //    Assert.Equal(this.noteService.GetAllNotes(), this.notesRepository.All());
        //}
    }
}
