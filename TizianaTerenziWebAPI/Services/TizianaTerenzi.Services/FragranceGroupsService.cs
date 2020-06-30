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

    public class FragranceGroupsService : IFragranceGroupsService
    {
        private readonly IRepository<FragranceGroup> fragranceGroupsRepository;

        private readonly IMapper mapper;

        public FragranceGroupsService(IRepository<FragranceGroup> fragranceGroupsRepository, IMapper mapper)
        {
            this.fragranceGroupsRepository = fragranceGroupsRepository;
            this.mapper = mapper;
        }

        public bool Any()
        {
            return this.fragranceGroupsRepository
                .All()
                .AsNoTracking()
                .Any();
        }

        public async Task<bool> CreateFragranceGroupAsync(FragranceGroupServiceModel fragranceGroupServiceModel)
        {
            FragranceGroup fragranceGroup = new FragranceGroup
            {
                Name = fragranceGroupServiceModel.Name
            };

            await this.fragranceGroupsRepository.AddAsync(fragranceGroup);
            int result = await this.fragranceGroupsRepository.SaveChangesAsync();

            return result > 0;
        }

        public async Task CreateFragranceGroupsRangeAsync(IEnumerable<FragranceGroupServiceModel> fragranceGroups)
        {
            IEnumerable<FragranceGroup> groups = fragranceGroups
                .Select(fragranceGroup => new FragranceGroup()
                {
                    Name = fragranceGroup.Name
                });

            await this.fragranceGroupsRepository.AddRangeAsync(groups);
            await this.fragranceGroupsRepository.SaveChangesAsync();
        }

        public FragranceGroup FindByNameAsync(string fragranceGroupName)
        {
            return this.fragranceGroupsRepository
                .All()
                .AsNoTracking()
                .SingleOrDefault(group => group.Name == fragranceGroupName);
        }

        public IQueryable<FragranceGroup> GetAllFragranceGroups()
        {
            return this.fragranceGroupsRepository
                .All()
                .AsNoTracking()
                .OrderBy(fragranceGroup => fragranceGroup.Name);
        }
    }
}
