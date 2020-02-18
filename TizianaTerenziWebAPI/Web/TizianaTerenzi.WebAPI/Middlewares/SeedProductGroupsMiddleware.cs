namespace TizianaTerenzi.WebAPI.Middlewares
{
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.DependencyInjection;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Services.Models;

    public class SeedProductGroupsMiddleware
    {
        private readonly RequestDelegate _next;

        public SeedProductGroupsMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IServiceProvider provider)
        {
            var productGroupesService = provider.GetService<IProductGroupsService>();

            if (!productGroupesService.Any())
            {
                var productGroups = new List<ProductGroupServiceModel>();

                productGroups.Add(new ProductGroupServiceModel { Name = "Aromatic Aquatic" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Aromatic Fruity" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Aromatic Green" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Aromatic Spicy" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Chypre Floral" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Chypre Fruity" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Citrus Aromatic" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Citrus Gourmand" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Floral Aldehyde" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Floral Aquatic" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Floral Fruity" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Floral Fruity Gourmand" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Floral Green" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Floral Woody Musk" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Leather" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Oriental Floral" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Oriental Fougere" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Oriental Spicy" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Oriental Vanilla" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Oriental Woody" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Woody" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Woody Aquatic" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Woody Aromatic" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Woody Chypre" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Woody Floral Musk" });
                productGroups.Add(new ProductGroupServiceModel { Name = "Woody Spicy" });

                await productGroupesService.CreateProductGroupsRangeAsync(productGroups);
            }

            await this._next(context);
        }
    }
}
