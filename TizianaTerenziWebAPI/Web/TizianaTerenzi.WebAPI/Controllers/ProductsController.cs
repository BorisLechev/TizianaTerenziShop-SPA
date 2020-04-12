namespace TizianaTerenzi.WebAPI.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using AutoMapper;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Web.ViewModels.Products;

    [Route("api/[controller]/[action]")]
    public class ProductsController : ApiController
    {
        private readonly IMapper mapper;

        private readonly IProductsService productsService;

        public ProductsController(IMapper mapper, IProductsService productsService)
        {
            this.mapper = mapper;
            this.productsService = productsService;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<ProductViewModel>> All()
        {
            var products = this.productsService
                .GetAllProducts()
                .Select(p => this.mapper.Map<ProductViewModel>(p))
                .ToList();

            return products;
        }
    }
}