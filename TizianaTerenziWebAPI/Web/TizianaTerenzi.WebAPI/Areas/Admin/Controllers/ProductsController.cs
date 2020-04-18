namespace TizianaTerenzi.WebAPI.Areas.Admin.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.SignalR;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Services.Models;
    using TizianaTerenzi.Web.ViewModels;
    using TizianaTerenzi.Web.ViewModels.Products;
    using TizianaTerenzi.WebAPI.Areas.Admin.Models.BindingModels.Pictures;
    using TizianaTerenzi.WebAPI.Areas.Admin.Models.Products.BindingModels;
    using TizianaTerenzi.WebAPI.Controllers;
    using TizianaTerenzi.WebAPI.Hubs;

    [Route("api/admin/[controller]/[action]")]
    [ApiController]
    public class ProductsController : ApiController
    {
        private readonly IMapper mapper;

        private readonly IProductsService productsService;

        private readonly IProductTypesService productTypesService;

        private readonly IFragranceGroupsService fragranceGroupsService;

        private readonly INotesService notesService;

        private readonly IProductsNotesService productsNotesService;

        private readonly IReviewsService reviewsService;

        private readonly IOrdersService ordersService;

        private readonly IProductsNotesService productNotesService;

        private readonly IHubContext<ProductsHub, IProductsHub> productsHubContext;

        private readonly ICloudinaryService cloudinaryService;

        public ProductsController(
            IMapper mapper,
            IProductsService productsService,
            IFragranceGroupsService fragranceGroupsService,
            IProductTypesService productTypesService,
            INotesService notesService,
            IProductsNotesService productsNotesService,
            IReviewsService reviewsService,
            IOrdersService ordersService,
            IHubContext<ProductsHub, IProductsHub> productsHubContext,
            ICloudinaryService cloudinaryService)
        {
            this.mapper = mapper;
            this.productsService = productsService;
            this.productTypesService = productTypesService;
            this.fragranceGroupsService = fragranceGroupsService;
            this.notesService = notesService;
            this.productsNotesService = productsNotesService;
            this.reviewsService = reviewsService;
            this.ordersService = ordersService;
            this.productsHubContext = productsHubContext;
            this.cloudinaryService = cloudinaryService;
        }

        [HttpPost]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> Create([FromBody] ProductBindingModel productBindingModel)
        {
            if (this.User.IsInRole("Administrator"))
            {

                if (this.productsService.GetAllProducts().Any(p => p.Name == productBindingModel.Name))
                {
                    //    //return BadRequest(new BadRequestViewModel
                    //    //{
                    //    //    Message = "Product with the given name already exists."
                    //    //});
                }

                var productType = this.productTypesService.FindByNameAsync(productBindingModel.ProductType);
                var fragranceGroup = this.fragranceGroupsService.FindByNameAsync(productBindingModel.FragranceGroup);

                if (productType != null && fragranceGroup != null)
                {
                    var notes = new List<NoteServiceModel>();

                    foreach (var noteName in productBindingModel.Notes)
                    {
                        var note = this.notesService.FindByName(noteName);

                        if (note != null)
                        {
                            notes.Add(note);
                        }

                        else
                        {
                            //return BadRequest(new BadRequestViewModel
                            //{
                            //    Message = $"{noteName} note not found."
                            //});
                        }
                    }

                    //string pictureUrl = await this.cloudinaryService.UploadPictureAsync(productBindingModel.Picture,
                    //    productBindingModel.Name);

                    var productServiceModel = new ProductServiceModel
                    {
                        Name = productBindingModel.Name,
                        Description = productBindingModel.Description,
                        Price = productBindingModel.Price,
                        Picture = productBindingModel.Picture,
                        ProductTypeId = productType.Id,
                        FragranceGroupId = fragranceGroup.Id,
                        Notes = notes
                            .Select(n => new NoteServiceModel
                            {
                                Id = n.Id,
                                Name = n.Name
                            })
                            .ToList(),
                        //TopNotes = notes
                        //    .Select(n => new TopNoteServiceModel
                        //    {
                        //        Id = n.Id,
                        //        Name = n.Name
                        //    })
                        //    .ToList(),
                        //MiddleNotes = notes
                        //    .Select(n => new MiddleNoteServiceModel
                        //    {
                        //        Id = n.Id,
                        //        Name = n.Name
                        //    })
                        //    .ToList(),
                        //BaseNotes = notes
                        //    .Select(n => new BaseNoteServiceModel
                        //    {
                        //        Id = n.Id,
                        //        Name = n.Name
                        //    })
                        //    .ToList(),
                        YearOfManufacture = productBindingModel.YearOfManufacture
                    };

                    try
                    {
                        await this.productsService.CreateProductAsync(productServiceModel);
                        var createdProductServiceModel = this.productsService
                            .GetAllProducts()
                            .Single(product => product.Name == productServiceModel.Name);

                        var createdProductViewModel = this.mapper.Map<ProductViewModel>(createdProductServiceModel);

                        await this.productsHubContext.Clients.All.BroadcastProduct(createdProductViewModel);

                        return Ok(new
                        {
                            Message = "Product added successfully."
                        });
                    }
                    catch (Exception)
                    {
                        throw;
                        //return BadRequest(new BadRequestViewModel
                        //{
                        //    Message = "Something went wrong."
                        //});
                    }
                }
            }

            return Unauthorized();
        }

        [HttpPut("{productId}")]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<SuccessViewModel<ProductViewModel>>> Edit([FromRoute] string productId, [FromBody] ProductBindingModel productBindingModel)
        {
            if (this.User.IsInRole("Administrator"))
            {

                if (!this.productsService.Exists(productId))
                {
                    //    //return BadRequest(new BadRequestViewModel
                    //    //{
                    //    //    Message = "Product with the given name already exists."
                    //    //});
                }

                var productType = this.productTypesService.FindByNameAsync(productBindingModel.ProductType);
                var fragranceGroup = this.fragranceGroupsService.FindByNameAsync(productBindingModel.FragranceGroup);

                if (productType != null && fragranceGroup != null)
                {
                    var productServiceModel = this.productsService
                        .GetAllProducts()
                        .Single(product => product.Id == productId);

                    if (productServiceModel.Name != productBindingModel.Name && this.productsService.GetAllProducts().Any(product => product.Name == productBindingModel.Name))
                    {
                        //return BadRequest(new BadRequestViewModel
                        //{
                        //    Message = "Product with the given name already exists."
                        //});
                    }

                    var notes = new List<NoteServiceModel>();

                    foreach (var noteName in productBindingModel.Notes)
                    {
                        var note = this.notesService.FindByName(noteName);

                        if (note != null)
                        {
                            notes.Add(note);
                        }

                        else
                        {
                            //return BadRequest(new BadRequestViewModel
                            //{
                            //    Message = $"{noteName} note not found."
                            //});
                        }
                    }

                    await this.productsNotesService
                       .DeleteProductNotesAsync(productId);

                    productServiceModel.Name = productBindingModel.Name;
                    productServiceModel.Description = productBindingModel.Description;
                    productServiceModel.Price = productBindingModel.Price;
                    productServiceModel.Picture = productBindingModel.Picture;
                    productServiceModel.ProductTypeId = productType.Id;
                    productServiceModel.FragranceGroupId = fragranceGroup.Id;
                    productServiceModel.Notes = notes
                            .Select(n => new NoteServiceModel
                            {
                                Id = n.Id,
                                Name = n.Name
                            })
                            .ToList();
                    productServiceModel.YearOfManufacture = productBindingModel.YearOfManufacture;

                    try
                    {
                        await this.productsService.EditProductAsync(productServiceModel);
                        var editedProductServiceModel = this.productsService
                            .GetAllProducts()
                            .Single(product => product.Name == productServiceModel.Name);

                        var createdProductViewModel = this.mapper.Map<ProductViewModel>(editedProductServiceModel);

                        return new SuccessViewModel<ProductViewModel>
                        {
                            Data = createdProductViewModel,
                            Message = "Product edited successfully."
                        };
                    }
                    catch (Exception)
                    {
                        throw;
                        //return BadRequest(new BadRequestViewModel
                        //{
                        //    Message = "Something went wrong."
                        //});
                    }
                }

                //return BadRequest(new BadRequestViewModel
                //{
                //    Message = "Category not found."
                //});
            }

            return Unauthorized();
        }

        [HttpDelete("{productId}")]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> Delete(string productId)
        {
            if (this.User.IsInRole("Administrator"))
            {

                if (!this.productsService.Exists(productId))
                {
                    //    //return BadRequest(new BadRequestViewModel
                    //    //{
                    //    //    Message = "Product with the given id does not exist."
                    //    //});
                }

                try
                {
                    await this.reviewsService.DeleteProductReviewsAsync(productId);
                    await this.ordersService.DeleteProductOrdersAsync(productId);
                    await this.productsNotesService.DeleteProductNotesAsync(productId);
                    await this.productsService.DeleteProductAsync(productId);

                    return Ok(new
                    {
                        Message = "Product deleted successfully."
                    });
                }
                catch (Exception)
                {
                    throw;
                    //return BadRequest(new BadRequestViewModel
                    //{
                    //    Message = "Something went wrong."
                    //});
                }
            }

            return Unauthorized();
        }

        [HttpPost]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> Picture([FromForm] PicturesBindingModel pictureBindingModel)
        {
            if (this.User.IsInRole("Administrator"))
            {
                string pictureUrl = await this.cloudinaryService.UploadPictureAsync(pictureBindingModel.Picture,
                pictureBindingModel.Name);

                return Ok(new
                {
                    Message = $"Picture - {pictureUrl} added successfully."
                });
            }

            return this.Unauthorized();
        }
    }
}
