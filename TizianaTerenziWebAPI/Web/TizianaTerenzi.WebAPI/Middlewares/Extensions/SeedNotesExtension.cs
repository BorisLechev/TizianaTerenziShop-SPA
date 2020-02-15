namespace TizianaTerenzi.WebAPI.Middlewares.Extensions
{
    using Microsoft.AspNetCore.Builder;

    public static class SeedNotesExtension
    {
        public static IApplicationBuilder UseSeedNotesMiddleware(
           this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SeedNotesMiddleware>();
        }
    }
}
