namespace TizianaTerenzi.WebAPI.Areas.Admin.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Threading.Tasks;
    using AutoMapper;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Services.Models;
    using TizianaTerenzi.Web.ViewModels.Products;
    using TizianaTerenzi.WebAPI.Areas.Admin.Models.Products.BindingModels;
    using TizianaTerenzi.WebAPI.Controllers;

    [Route("api/admin/[controller]")]
    [ApiController]
    public class ProductsController : ApiController
    {
        private readonly IMapper mapper;

        private readonly IProductsService productsService;

        private readonly IProductTypesService productTypesService;

        private readonly IProductGroupsService productGroupsService;

        private readonly INotesService notesService;

        private readonly ICloudinaryService cloudinaryService;

        public ProductsController(IMapper mapper, IProductsService productsService, IProductGroupsService productGroupsService, IProductTypesService productTypesService, INotesService notesService, ICloudinaryService cloudinaryService)
        {
            this.mapper = mapper;
            this.productsService = productsService;
            this.productTypesService = productTypesService;
            this.productGroupsService = productGroupsService;
            this.notesService = notesService;
            this.cloudinaryService = cloudinaryService;
        }

        [HttpPost]
        [ProducesDefaultResponseType]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult> Post([FromBody] ProductBindingModel productBindingModel)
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
                var productGroup = this.productGroupsService.FindByNameAsync(productBindingModel.ProductGroup);

                if (productType != null && productGroup != null)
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

                    string pictureUrl = await this.cloudinaryService.UploadPictureAsync(productBindingModel.Picture,
                        productBindingModel.Name);

                    var productServiceModel = new ProductServiceModel
                    {
                        Name = productBindingModel.Name,
                        Description = productBindingModel.Description,
                        Price = productBindingModel.Price,
                        Picture = pictureUrl,
                        ProductTypeId = productType.Id,
                        ProductGroupId = productGroup.Id,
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
                            .First(product => product.Name == productServiceModel.Name);

                        var createdProductViewModel = this.mapper.Map<ProductViewModel>(createdProductServiceModel);

                        return Ok(new
                        {
                            Message = "Product added successfully."
                        });
                    }
                    catch (Exception)
                    {

                        throw;
                    }
                }
            }

            return Unauthorized();
        }
    }
}
