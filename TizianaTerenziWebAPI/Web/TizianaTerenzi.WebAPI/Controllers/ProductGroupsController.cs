namespace TizianaTerenzi.WebAPI.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using AutoMapper;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Web.ViewModels.ProductGroups;

    [Route("api/[controller]/[action]")]
    public class ProductGroupsController : ApiController
    {
        private readonly IProductGroupsService productGroupsService;

        private readonly IMapper mapper;

        public ProductGroupsController(IProductGroupsService productGroupsService, IMapper mapper)
        {
            this.productGroupsService = productGroupsService;
            this.mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<ProductGroupsViewModel>> GetAll()
        {
            return this.productGroupsService
                .GetAllProductGroups()
                .Select(productGroups => this.mapper.Map<ProductGroupsViewModel>(productGroups))
                .ToList();
        }
    }
}