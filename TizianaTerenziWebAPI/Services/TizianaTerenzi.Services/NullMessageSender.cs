using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace TizianaTerenzi.Services
{
    public class NullMessageSender : ISendGridService
    {
        public Task SendEmailAsync(string from, string fromName, string to, string subject, string htmlContent, IEnumerable<EmailAttachment> attachments = null)
        {
            return Task.CompletedTask;
        }
    }
}
