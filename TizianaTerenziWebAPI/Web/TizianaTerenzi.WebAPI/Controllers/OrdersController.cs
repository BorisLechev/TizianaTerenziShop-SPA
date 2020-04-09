namespace TizianaTerenzi.WebAPI.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Services.Models;
    using TizianaTerenzi.Web.BindingModels;
    using TizianaTerenzi.Web.ViewModels;
    using TizianaTerenzi.Web.ViewModels.Orders;

    [Route("api/[controller]/[action]")]
    [ApiController]
    public class OrdersController : ApiController
    {
        private readonly IProductsService productsService;
        private readonly IOrdersService ordersService;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IMapper mapper;

        public OrdersController(
            IProductsService productsService,
            IOrdersService ordersService,
            UserManager<ApplicationUser> userManager,
            IMapper mapper)
        {
            this.productsService = productsService;
            this.ordersService = ordersService;
            this.userManager = userManager;
            this.mapper = mapper;
        }

        [HttpPost]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<SuccessViewModel<OrderViewModel>>> Create([FromBody] OrderBindingModel model)
        {
            foreach (var product in model.OrderProducts)
            {
                if (!this.productsService.Exists(product.Id))
                {
                    //return BadRequest(new BadRequestViewModel
                    //{
                    //    Message = $"Product with id {product.Id} not found."
                    //});
                }
            }

            try
            {
                var user = await this.userManager.FindByNameAsync(this.User.Identity.Name);
                var orderProducts = model.OrderProducts
                    .Select(op => this.mapper.Map<OrderProductServiceModel>(op))
                    .ToList();

                var orderDto = await this.ordersService.CreateOrderAsync(user.Id, orderProducts);

                return new SuccessViewModel<OrderViewModel>
                {
                    Data = this.mapper.Map<OrderViewModel>(orderDto),
                    Message = "Order created successfully."
                };
            }
            catch (Exception err)
            {
                //return BadRequest(new BadRequestViewModel
                //{
                //    Message = "Something went wrong."
                //});
                return BadRequest(new BadRequestViewModel
                {
                    Message = err
                });
            }
        }

        [HttpGet]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<IEnumerable<OrderViewModel>>> My()
        {
            try
            {
                var user = await this.userManager.FindByNameAsync(this.User.Identity.Name);
                return this.ordersService
                    .GetUserOrders(user.Id)
                    .Select(orderDto => this.mapper.Map<OrderViewModel>(orderDto))
                    .ToList();
            }
            catch (Exception err)
            {
                return BadRequest(new BadRequestViewModel
                {
                    //Message = "Something went wrong."
                    Message = err
                });
            }
        }
    }
}