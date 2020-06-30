namespace TizianaTerenzi.WebAPI.Controllers
{
    using System;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Configuration;
    using SendGrid;
    using SendGrid.Helpers.Mail;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Services.Models;
    using TizianaTerenzi.Web.BindingModels;
    using TizianaTerenzi.Web.ViewModels;

    [Route("api/[controller]/[action]")]
    public class SendGridController : ApiController
    {
        private readonly IMapper mapper;

        private readonly IConfiguration configuration;

        private readonly ISendGridService sendGridService;

        public SendGridController(IMapper mapper, ISendGridService sendGridService, IConfiguration configuration)
        {
            this.mapper = mapper;
            this.configuration = configuration;
            this.sendGridService = sendGridService;
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult> Send([FromBody] SendGridBindingModel sendGridBindingModel)
        {
            var sendGridServiceModel = new SendGridServiceModel
            {
                SenderName = sendGridBindingModel.SenderName,
                Email = sendGridBindingModel.Email,
                Message = sendGridBindingModel.Message
            };

            try
            {
                var apiKey = this.configuration["SendGrid:ApiKey"];
                var client = new SendGridClient(apiKey);
                var from = new EmailAddress(sendGridServiceModel.Email, sendGridServiceModel.SenderName);
                var subject = "Customer support";
                var to = new EmailAddress("b.k.lechev@gmail.com", "Boris");
                var plainMessageContent = sendGridServiceModel.Message;
                var htmlMessageContent = $"<strong>{plainMessageContent}</strong>";
                var message = MailHelper.CreateSingleEmail(from, to, subject, plainMessageContent, htmlMessageContent);
                var response = await client.SendEmailAsync(message);

                return this.Ok(new
                {
                    Message = "Email sent successfully."
                });
            }
            catch (Exception)
            {
                return this.BadRequest(new BadRequestViewModel
                {
                    Message = "Something went wrong."
                });
            }
        }
    }
}