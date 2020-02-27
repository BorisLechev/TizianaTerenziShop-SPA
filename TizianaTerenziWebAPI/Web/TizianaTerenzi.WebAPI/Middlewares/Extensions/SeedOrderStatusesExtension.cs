namespace TizianaTerenzi.WebAPI.Middlewares.Extensions
{
    using Microsoft.AspNetCore.Builder;

    public static class SeedOrderStatusesExtension
    {
        public static IApplicationBuilder UseSeedOrderStatusesMiddleware(
           this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SeedOrderStatusesMiddleware>();
        }
    }
}
