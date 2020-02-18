namespace TizianaTerenzi.WebAPI.Middlewares
{
    using Microsoft.AspNetCore.Http;
    using System;
    using Microsoft.Extensions.DependencyInjection;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Services.Models;

    public class SeedProductTypesMiddleware
    {
        private readonly RequestDelegate _next;

        public SeedProductTypesMiddleware(RequestDelegate next)
        {
            this._next = next;
        }

        public async Task InvokeAsync(HttpContext context, IServiceProvider provider)
        {
            var typesService = provider.GetService<IProductTypesService>();

            if (!typesService.Any())
            {
                var productTypes = new List<ProductTypeServiceModel>();

                productTypes.Add(new ProductTypeServiceModel { Name = "Fragrance" });
                productTypes.Add(new ProductTypeServiceModel { Name = "Candle" });
                productTypes.Add(new ProductTypeServiceModel { Name = "Aroma Diffuser" });
                productTypes.Add(new ProductTypeServiceModel { Name = "Shampoo" });
                productTypes.Add(new ProductTypeServiceModel { Name = "Body Wash" });
                productTypes.Add(new ProductTypeServiceModel { Name = "Soap" });

                await typesService.CreateProductTypesRangeAsync(productTypes);
            }

            await this._next(context);
        }
    }
}
