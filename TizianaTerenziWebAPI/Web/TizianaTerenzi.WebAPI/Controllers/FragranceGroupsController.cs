namespace TizianaTerenzi.WebAPI.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Web.ViewModels.FragranceGroups;

    [Route("api/[controller]/[action]")]
    public class FragranceGroupsController : ApiController
    {
        private readonly IFragranceGroupsService fragranceGroupsService;

        private readonly IMapper mapper;

        public FragranceGroupsController(IFragranceGroupsService fragranceGroupsService, IMapper mapper)
        {
            this.fragranceGroupsService = fragranceGroupsService;
            this.mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<FragranceGroupsViewModel>>> All()
        {
            return await this.fragranceGroupsService
                .GetAllFragranceGroups()
                .Select(fragranceGroups => this.mapper.Map<FragranceGroupsViewModel>(fragranceGroups))
                .AsNoTracking()
                .ToListAsync();
        }
    }
}