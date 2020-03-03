namespace TizianaTerenzi.WebAPI.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using AutoMapper;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Web.ViewModels.Notes;

    [Route("api/[controller]/[action]")]
    public class NotesController : ApiController
    {
        private readonly INotesService notesService;

        private readonly IMapper mapper;

        public NotesController(INotesService notesService, IMapper mapper)
        {
            this.notesService = notesService;
            this.mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<NoteViewModel>> GetAll()
        {
            return this.notesService
                .GetAllNotes()
                .Select(productTypes => this.mapper.Map<NoteViewModel>(productTypes))
                .ToList();
        }
    }
}