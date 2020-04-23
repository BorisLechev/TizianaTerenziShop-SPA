namespace TizianaTerenzi.WebAPI.Areas.Admin.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Services.Models;
    using TizianaTerenzi.Web.ViewModels;
    using TizianaTerenzi.Web.ViewModels.DiscountCodes;
    using TizianaTerenzi.WebAPI.Areas.Admin.Models.BindingModels.DiscountCodes;
    using TizianaTerenzi.WebAPI.Controllers;

    [Route("api/admin/[controller]/[action]")]
    public class DiscountCodesController : ApiController
    {
        private readonly IDiscountCodesService discountCodesService;

        private readonly IMapper mapper;

        public DiscountCodesController(IDiscountCodesService discountCodesService, IMapper mapper)
        {
            this.discountCodesService = discountCodesService;
            this.mapper = mapper;
        }

        [HttpPost]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<SuccessViewModel<DiscountCodesViewModel>>> Create([FromBody] DiscountCodesBindingModel model)
        {
            if (this.User.IsInRole("Administrator"))
            {
                try
                {
                    var discountCodeUpperCase = model.Name.ToUpper();

                    if (this.discountCodesService
                        .GetAllDiscountCodes()
                        .Any(code => code.Name == discountCodeUpperCase))
                    {
                        return BadRequest(new BadRequestViewModel
                        {
                            Message = "Discount code with the given name already exists."
                        });
                    }

                    var discountCodeServiceModel = new DiscountCodeServiceModel
                    {
                        Name = discountCodeUpperCase,
                        Discount = model.Discount
                    };

                    await this.discountCodesService.CreateDiscountCodeAsync(discountCodeServiceModel);

                    var discountCode = this.discountCodesService.FindByNameAsync(discountCodeUpperCase);

                    return new SuccessViewModel<DiscountCodesViewModel>
                    {
                        Data = this.mapper.Map<DiscountCodesViewModel>(discountCode),
                        Message = "Discount code added successfully."
                    };
                }
                catch (Exception)
                {
                    return BadRequest(new BadRequestViewModel
                    {
                        Message = "Something went wrong."
                    });
                }
            }

            return Unauthorized();
        }

        [HttpGet]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<IEnumerable<DiscountCodesViewModel>> All()
        {
            if (this.User.IsInRole("Administrator"))
            {
                return this.discountCodesService
                .GetAllDiscountCodes()
                .Select(discountCodes => this.mapper.Map<DiscountCodesViewModel>(discountCodes))
                .ToList();
            }

            return Unauthorized();
        }

        [HttpDelete("{discountCodeId}")]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> Delete([FromRoute] string discountCodeId)
        {
            if (this.User.IsInRole("Administrator"))
            {
                if (!this.discountCodesService.Exists(discountCodeId))
                {
                    return BadRequest(new BadRequestViewModel
                    {
                        Message = "Discount code not found."
                    });
                }

                try
                {
                    await this.discountCodesService.DeleteDiscountCodeAsync(discountCodeId);

                    return this.Ok(new
                    {
                        Message = "Discount code deleted successfully."
                    });
                }
                catch (Exception)
                {
                    return BadRequest(new BadRequestViewModel
                    {
                        Message = "Something went wrong."
                    });
                }
            }

            return this.Unauthorized();
        }
    }
}