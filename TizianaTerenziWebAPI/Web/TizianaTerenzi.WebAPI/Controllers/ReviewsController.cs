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
    using TizianaTerenzi.Web.BindingModels;
    using TizianaTerenzi.Web.ViewModels;

    [Route("api/[controller]/[action]")]
    public class ReviewsController : ApiController
    {
        private readonly IMapper mapper;

        private readonly IReviewsService reviewsService;

        private readonly IProductsService productsService;

        private readonly UserManager<ApplicationUser> userManager;

        public ReviewsController(IMapper mapper, IReviewsService reviewsService, IProductsService productsService, UserManager<ApplicationUser> userManager)
        {
            this.mapper = mapper;
            this.reviewsService = reviewsService;
            this.productsService = productsService;
            this.userManager = userManager;
        }

        [HttpGet("{productId}")]
        [AllowAnonymous]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<ReviewViewModel>> All(string productId)
        {
            if (!this.productsService.Exists(productId))
            {
                return BadRequest(new BadRequestViewModel
                {
                    Message = "Product not found."
                });
            }

            return this.reviewsService
                .GetProductReviews(productId)
                .Select(r => this.mapper.Map<ReviewViewModel>(r))
                .ToList();
        }

        [HttpPost("{productId}")]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [AllowAnonymous]
        public async Task<ActionResult<SuccessViewModel<ReviewViewModel>>> Create([FromRoute] string productId, [FromBody] CreateReviewBindingModel model)
        {
            if (!this.productsService.Exists(productId))
            {
                return BadRequest(new BadRequestViewModel
                {
                    Message = "Product not found."
                });
            }

            var issuer = await this.userManager.FindByNameAsync(this.User.Identity.Name);
            var review = await this.reviewsService.CreateReviewAsync(model.Review, issuer.Id, productId);

            return new SuccessViewModel<ReviewViewModel>
            {
                Message = "Review added successfully.",
                Data = this.mapper.Map<ReviewViewModel>(review)
            };
        }

        [HttpDelete("{reviewId}")]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> Delete(string reviewId)
        {
            if (!this.reviewsService.Exists(reviewId))
            {
                return BadRequest(new BadRequestViewModel
                {
                    Message = "Review not found."
                });
            }

            var reviewIssuerName = this.reviewsService.FindReviewIssuerById(reviewId);

            if (!this.User.IsInRole("Administrator") && this.User.Identity.Name != reviewIssuerName)
            {
                return this.Unauthorized();
            }

            try
            {
                await this.reviewsService.DeleteReviewAsync(reviewId);

                return this.Ok(new
                {
                    Message = "Review deleted successfully."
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
    }
}