namespace TizianaTerenzi.WebAPI.Areas.Admin.Controllers
{
    using System;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Web.ViewModels;
    using TizianaTerenzi.Web.ViewModels.Notes;
    using TizianaTerenzi.WebAPI.Areas.Admin.Models.Products.BindingModels;
    using TizianaTerenzi.WebAPI.Controllers;

    [Route("api/admin/[controller]/[action]")]
    [ApiController]
    public class NotesController : ApiController
    {
        private readonly INotesService notesService;

        private readonly IMapper mapper;

        public NotesController(
            INotesService notesService,
            IMapper mapper)
        {
            this.notesService = notesService;
            this.mapper = mapper;
        }

        [HttpPost]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<SuccessViewModel<NoteViewModel>>> Create([FromBody] NotesBindingModel model)
        {
            if (this.User.IsInRole("Administrator"))
            {
                try
                {
                    await this.notesService.CreateNoteAsync(model.Name);

                    var note = this.notesService.FindByName(model.Name);

                    return new SuccessViewModel<NoteViewModel>
                    {
                        Data = this.mapper.Map<NoteViewModel>(note),
                        Message = "Note added successfully."
                    };
                }
                catch (Exception error)
                {
                    throw error;
                    //return BadRequest(new BadRequestViewModel
                    //{
                    //    Message = "Something went wrong."
                    //});
                }

            }

            return Unauthorized();
        }
    }
}