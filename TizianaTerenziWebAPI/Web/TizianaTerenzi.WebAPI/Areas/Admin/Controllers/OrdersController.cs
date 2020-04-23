namespace TizianaTerenzi.WebAPI.Areas.Admin.Controllers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Web.ViewModels;
    using TizianaTerenzi.Web.ViewModels.Orders;
    using TizianaTerenzi.WebAPI.Controllers;

    [Route("api/admin/[controller]/[action]")]
    public class OrdersController : ApiController
    {
        private readonly IMapper mapper;

        private readonly IOrdersService orderService;

        public OrdersController(IMapper mapper, IOrdersService orderService)
        {
            this.mapper = mapper;
            this.orderService = orderService;
        }

        [HttpPut("{orderId}")]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> Approve(string orderId)
        {
            if (this.User.IsInRole("Administrator"))
            {
                if (this.orderService.Exists(orderId))
                {
                    await this.orderService.ApproveOrderAsync(orderId);

                    return Ok(new
                    {
                        Message = "Order approved successfully."
                    });
                }

                return BadRequest(new BadRequestViewModel
                {
                    Message = "Order not found."
                });
            }

            return this.Unauthorized();
        }

        [HttpGet]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<IEnumerable<OrderViewModel>> Approved()
        {
            if (this.User.IsInRole("Administrator"))
            {
                return this.orderService
                    .GetApprovedOrders()
                    .Select(orderServiceModel => this.mapper.Map<OrderViewModel>(orderServiceModel))
                    .ToList();
            }

            return this.Unauthorized();
        }

        [HttpGet]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<IEnumerable<OrderViewModel>> Pending()
        {
            if (this.User.IsInRole("Administrator"))
            {
                return this.orderService
                    .GetPendingOrders()
                    .Select(orderServiceModel => this.mapper.Map<OrderViewModel>(orderServiceModel))
                    .ToList();
            }

            return this.Unauthorized();
        }
    }
}