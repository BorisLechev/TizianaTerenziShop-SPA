namespace TizianaTerenzi.WebAPI.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using AutoMapper;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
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
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<FragranceGroupsViewModel>> All()
        {
            return this.fragranceGroupsService
                .GetAllFragranceGroups()
                .Select(fragranceGroups => this.mapper.Map<FragranceGroupsViewModel>(fragranceGroups))
                .ToList();
        }
    }
}