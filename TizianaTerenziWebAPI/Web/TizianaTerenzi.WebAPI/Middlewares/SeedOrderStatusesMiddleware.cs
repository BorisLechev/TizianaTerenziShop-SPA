namespace TizianaTerenzi.WebAPI.Middlewares
{
    using Microsoft.AspNetCore.Http;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;
    using TizianaTerenzi.Services;
    using TizianaTerenzi.Services.Models;
    using Microsoft.Extensions.DependencyInjection;

    public class SeedOrderStatusesMiddleware
    {
        private readonly RequestDelegate _next;

        public SeedOrderStatusesMiddleware(RequestDelegate next)
        {
            this._next = next;
        }

        public async Task InvokeAsync(HttpContext context, IServiceProvider provider)
        {
            var statusesService = provider.GetService<IOrderStatusesService>();

            if (!statusesService.Any())
            {
                var orderStatuses = new List<OrderStatusServiceModel>();

                orderStatuses.Add(new OrderStatusServiceModel { Name = "Pending" });
                orderStatuses.Add(new OrderStatusServiceModel { Name = "Completed" });

                await statusesService.CreateOrderStatusesRangeAsync(orderStatuses);
            }

            await this._next(context);
        }
    }
}
