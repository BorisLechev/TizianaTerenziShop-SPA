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
            var productGroupesService = provider.GetService<IFragranceGroupsService>();

            if (!productGroupesService.Any())
            {
                var productGroups = new List<FragranceGroupServiceModel>();

                productGroups.Add(new FragranceGroupServiceModel { Name = "Aromatic Aquatic" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Aromatic Fruity" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Aromatic Green" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Aromatic Spicy" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Chypre Floral" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Chypre Fruity" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Citrus Aromatic" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Citrus Gourmand" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Floral Aldehyde" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Floral Aquatic" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Floral Fruity" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Floral Fruity Gourmand" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Floral Green" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Floral Woody Musk" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Leather" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Oriental Floral" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Oriental Fougere" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Oriental Spicy" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Oriental Vanilla" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Oriental Woody" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Woody" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Woody Aquatic" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Woody Aromatic" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Woody Chypre" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Woody Floral Musk" });
                productGroups.Add(new FragranceGroupServiceModel { Name = "Woody Spicy" });

                await productGroupesService.CreateFragranceGroupsRangeAsync(productGroups);
            }

            await this._next(context);
        }
    }
}
