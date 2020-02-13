namespace TizianaTerenzi.WebAPI.Middlewares.Extensions
{
    using Microsoft.AspNetCore.Builder;

    public static class SeedProductTypesExtension
    {
        public static IApplicationBuilder UseSeedProductTypesMiddleware(
            this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SeedProductTypesMiddleware>();
        }
    }
}
