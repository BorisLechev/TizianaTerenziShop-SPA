namespace TizianaTerenzi.WebAPI.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using AutoMapper;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Web.ViewModels.ProductTypes;

    [Route("api/[controller]/[action]")]
    public class ProductTypesController : ApiController
    {
        private readonly IProductTypesService productTypesService;

        private readonly IMapper mapper;

        public ProductTypesController(IProductTypesService productTypesService, IMapper mapper)
        {
            this.productTypesService = productTypesService;
            this.mapper = mapper;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<ProductTypesViewModel>> GetAll()
        {
            return this.productTypesService
                .GetAllProductTypes()
                .Select(productTypes => this.mapper.Map<ProductTypesViewModel>(productTypes))
                .ToList();
        }
    }
}