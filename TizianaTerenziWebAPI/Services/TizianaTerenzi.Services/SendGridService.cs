using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TizianaTerenzi.Services
{
    public class SendGridService : ISendGridService
    {
        //private readonly SendGridClient client;

        //public SendGridService(string apiKey)
        //{
        //    this.client = new SendGridClient(apiKey);
        //}

        public async Task SendEmailAsync(string from, string fromName, string to, string subject, string htmlContent, IEnumerable<EmailAttachment> attachments = null)
        {
            if (string.IsNullOrWhiteSpace(subject) && string.IsNullOrWhiteSpace(htmlContent))
            {
                throw new ArgumentException("Subject and message should be provided.");
            }

            var apiKey = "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";
            var client = new SendGridClient(apiKey);
            var fromAddress = new EmailAddress(from, fromName);
            var toAddress = new EmailAddress(to);
            var message = MailHelper.CreateSingleEmail(fromAddress, toAddress, subject, null, htmlContent);
            if (attachments?.Any() == true)
            {
                foreach (var attachment in attachments)
                {
                    message.AddAttachment(attachment.FileName, Convert.ToBase64String(attachment.Content), attachment.MimeType);
                }
            }

            try
            {
                var response = await client.SendEmailAsync(message);
                Console.WriteLine(response.StatusCode);
                Console.WriteLine(await response.Body.ReadAsStringAsync());
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }


        //public SendGridService(IConfiguration configuration)
        //{
        //    Configuration = configuration;
        //}

        //public IConfiguration Configuration { get; }

        //public async Task CreateProductAsync(SendGridServiceModel model)
        //{
        //    var apiKey = this.Configuration["SendGrid:ApiKey"];
        //    var client = new SendGridClient(apiKey);
        //    var senderEmail = new EmailAddress(model.Email, model.SenderName);
        //    var subject = "App";
        //    var recipientEmail = new EmailAddress("b.lechev@abv.bg", "Boris");
        //    var plainMessageContent = model.Message;
        //    var htmlMessageContent = $"<strong>{plainMessageContent}</strong>";
        //    var message = MailHelper.CreateSingleEmail(senderEmail, recipientEmail, subject, plainMessageContent, htmlMessageContent);
        //    await client.SendEmailAsync(message);
        //}
    }
}
