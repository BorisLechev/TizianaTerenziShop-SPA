namespace TizianaTerenzi.WebAPI.Middlewares.Extensions
{
    using Microsoft.AspNetCore.Builder;

    public static class SeedProductGroupsExtension
    {
        public static IApplicationBuilder UseSeedProductGroupsMiddleware(
            this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SeedProductGroupsMiddleware>();
        }
    }
}
