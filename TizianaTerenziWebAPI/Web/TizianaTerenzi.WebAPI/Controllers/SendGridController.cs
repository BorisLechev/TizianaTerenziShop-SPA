using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using SendGrid;
using SendGrid.Helpers.Mail;
using TizianaTerenzi.Services;
using TizianaTerenzi.Services.Models;
using TizianaTerenzi.Web.BindingModels;
using TizianaTerenzi.Web.ViewModels;

namespace TizianaTerenzi.WebAPI.Controllers
{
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
            //var sendGridServiceModel = new SendGridServiceModel
            //{
            //    SenderName = sendGridBindingModel.SenderName,
            //    Email = sendGridBindingModel.Email,
            //    Message = sendGridBindingModel.Message
            //};

            //await this.sendGridService.CreateProductAsync(sendGridServiceModel);
            try
            {
                //var apiKey = this.configuration["SendGrid:ApiKey"];
                //var client = new SendGridClient(apiKey);
                //var from = new EmailAddress(sendGridBindingModel.Email, sendGridBindingModel.SenderName);
                //var subject = "App";
                //var to = new EmailAddress("b.k.lechev@gmail.com", "Boris");
                //var plainMessageContent = sendGridBindingModel.Message;
                //var htmlMessageContent = $"<strong>{plainMessageContent}</strong>";
                //var message = MailHelper.CreateSingleEmail(from, to, subject, plainMessageContent, htmlMessageContent);
                //var response = await client.SendEmailAsync(message);


                var apiKey = this.configuration["SendGrid:ApiKey"];
                var client = new SendGridClient(apiKey);
                var from = new EmailAddress(sendGridBindingModel.Email, "From");
                var subject = "Test";
                var to = new EmailAddress("b.k.lechev@gmail.com", "To");
                var plainMessageContent = sendGridBindingModel.Message;
                var htmlMessageContent = $"<strong>{plainMessageContent}</strong>";
                //var response = this.sendGridService.SendEmailAsync(from, "Boris", to, subject, htmlMessageContent);
                var message = MailHelper.CreateSingleEmail(from, to, subject, plainMessageContent, htmlMessageContent);
                var response = await client.SendEmailAsync(message);

                return Ok(new
                {
                    Message = "Email sent successfully."
                });
            }
            catch (Exception)
            {                                
                return BadRequest(new BadRequestViewModel
                {
                    Message = "Something went wrong."
                });
            } 
        }
    }
}