namespace TizianaTerenzi.Services
{
    using System.Collections.Generic;
    using System.Linq;
    using AutoMapper;
    using Microsoft.EntityFrameworkCore;
    using System.Threading.Tasks;
    using TizianaTerenzi.Data.Common;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services.Models;

    public class DiscountCodesService : IDiscountCodesService
    {

        private readonly IRepository<DiscountCode> discountCodesRepository;

        private readonly IMapper mapper;

        public DiscountCodesService(
            IRepository<DiscountCode> discountCodesRepository,
            IMapper mapper)
        {
            this.discountCodesRepository = discountCodesRepository;
            this.mapper = mapper;
        }

        public bool Any()
        {
            return this.discountCodesRepository
                .All()
                .Any();
        }

        public async Task CreateDiscountCodeAsync(DiscountCodeServiceModel model)
        {
            DiscountCode discountCode = new DiscountCode
            {
                Name = model.Name,
                Discount = model.Discount
            };

            await this.discountCodesRepository.AddAsync(discountCode);
            await this.discountCodesRepository.SaveChangesAsync();
        }

        public async Task DeleteDiscountCodeAsync(string discountCodeId)
        {
            var discountCode = await this.discountCodesRepository
                .All()
                .SingleAsync(code => code.Id == discountCodeId);

            this.discountCodesRepository.Delete(discountCode);
            await this.discountCodesRepository.SaveChangesAsync();
        }

        public DiscountCodeServiceModel FindByNameAsync(string discountCodeName)
        {
            var discountCode = this.discountCodesRepository
                .All()
                .AsEnumerable() // EntityFramework Core >= 3.0.0
                .Select(notes => this.mapper.Map<DiscountCodeServiceModel>(notes))
                .SingleOrDefault(note => note.Name == discountCodeName);

            return discountCode;
        }

        public IEnumerable<DiscountCodeServiceModel> GetAllDiscountCodes()
        {
            return this.discountCodesRepository
                .All()
                .Select(c => this.mapper.Map<DiscountCodeServiceModel>(c))
                .ToList();
        }

        public bool Exists(string discountCodeId)
        {
            return this.discountCodesRepository
                .All()
                .Any(discountCode => discountCode.Id == discountCodeId);
        }
    }
}
