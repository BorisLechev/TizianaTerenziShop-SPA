namespace TizianaTerenzi.WebAPI.Controllers
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Services.Models;
    using TizianaTerenzi.Web.BindingModels;
    using TizianaTerenzi.Web.ViewModels;
    using TizianaTerenzi.Web.ViewModels.Subscribe;

    [Route("api/[controller]/[action]")]
    public class SubscribeController : ApiController
    {
        private readonly ISubscribeService subscribeService;

        private readonly IMapper mapper;

        public SubscribeController(ISubscribeService subscribeService, IMapper mapper)
        {
            this.subscribeService = subscribeService;
            this.mapper = mapper;
        }

        [HttpPost]
        [AllowAnonymous]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<SuccessViewModel<SubscribeViewModel>>> Newsletters([FromBody] SubscribeBindingModel model)
        {
            try
            {
                if (this.subscribeService
                    .GetAllEmails()
                    .Any(code => code.Email == model.Email))
                {
                    //    //return BadRequest(new BadRequestViewModel
                    //    //{
                    //    //    Message = "The email already exists."
                    //    //});
                }

                var subscribeServiceModel = new SubscribeServiceModel
                {
                    Email = model.Email
                };

                await this.subscribeService.SubscribeForNewsletterAsync(subscribeServiceModel);

                var email = this.subscribeService.FindByNameAsync(model.Email);

                return new SuccessViewModel<SubscribeViewModel>
                {
                    Data = this.mapper.Map<SubscribeViewModel>(email),
                    Message = "Subscribed successfully."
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
    }
}