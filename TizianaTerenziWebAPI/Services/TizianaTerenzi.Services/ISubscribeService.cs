namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using TizianaTerenzi.Services.Models;

    public interface ISubscribeService
    {
        Task SubscribeForNewsletterAsync(SubscribeServiceModel subscribeServiceModel);

        Task DeleteEmailAsync(string emailId);

        IEnumerable<SubscribeServiceModel> GetAllEmails();

        SubscribeServiceModel FindByNameAsync(string email);
    }
}
