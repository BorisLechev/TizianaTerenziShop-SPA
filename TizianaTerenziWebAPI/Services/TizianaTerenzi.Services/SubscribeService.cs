namespace TizianaTerenzi.Services
{
    using AutoMapper;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public class SubscribeService : ISubscribeService
    {
        private readonly IRepository<Subscriber> subscribersRepository;

        private readonly IMapper mapper;

        public SubscribeService(IRepository<Subscriber> subscribersRepository, IMapper mapper)
        {
            this.subscribersRepository = subscribersRepository;
            this.mapper = mapper;
        }

        public async Task DeleteEmailAsync(string emailId)
        {
            var email = await this.subscribersRepository
                .All()
                .SingleAsync(e => e.Id == emailId);

            this.subscribersRepository.Delete(email);
            await this.subscribersRepository.SaveChangesAsync();
        }

        public SubscribeServiceModel FindByNameAsync(string email)
        {
            var selectedEmail = this.subscribersRepository
                .All()
                .AsEnumerable() // EntityFramework Core >= 3.0.0
                .Select(subscribers => this.mapper.Map<SubscribeServiceModel>(subscribers))
                .SingleOrDefault(subscriber => subscriber.Email == email);

            return selectedEmail;
        }

        public IEnumerable<SubscribeServiceModel> GetAllEmails()
        {
            return this.subscribersRepository
                .All()
                .Select(subscribers => this.mapper.Map<SubscribeServiceModel>(subscribers))
                .ToList();
        }

        public async Task SubscribeForNewsletterAsync(SubscribeServiceModel subscribeServiceModel)
        {
            Subscriber subscriber = new Subscriber
            {
                Email = subscribeServiceModel.Email
            };

            await this.subscribersRepository.AddAsync(subscriber);
            await this.subscribersRepository.SaveChangesAsync();
        }
    }
}
