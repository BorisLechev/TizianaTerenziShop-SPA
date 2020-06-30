namespace TizianaTerenzi.WebAPI
{
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.IdentityModel.Tokens;
    using System.Text;
    using TizianaTerenzi.Data;
    using TizianaTerenzi.Data.Models;
    using TizianaTerenzi.WebAPI.Helpers;
    using TizianaTerenzi.WebAPI.Middlewares.Extensions;
    using TizianaTerenzi.Data.Common;
    using Microsoft.Extensions.Logging;
    using TizianaTerenzi.WebAPI.Helpers.Logging;
    using AutoMapper;
    using TizianaTerenzi.Services;
    using CloudinaryDotNet;
    using TizianaTerenzi.WebAPI.Hubs;

    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            this.Configuration = configuration;
        }

        readonly string MyAllowSpecificOrigins = "TizianaTerenziCORSPolicy";

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<TizianaTerenziDbContext>(options =>
            {
                options.UseSqlServer(
                    this.Configuration.GetConnectionString("DefaultConnection"));
            });

            // Cloudinary documentation
            Account account = new Account(
                this.Configuration["Cloudinary:CloudName"],
                this.Configuration["Cloudinary:ApiKey"],
                this.Configuration["Cloudinary:ApiSecret"]);

            Cloudinary cloudinary = new Cloudinary(account);

            services.AddSingleton(cloudinary);

            services.AddAutoMapper(typeof(Startup));
            services.AddControllersWithViews();

            var jwtSettingsSection = this.Configuration.GetSection("JwtSettings");
            services.Configure<JwtSettings>(jwtSettingsSection);

            var facebookSettingsSection = this.Configuration.GetSection("FacebookSettings");
            services.Configure<FacebookSettings>(facebookSettingsSection);

            var googleSettingsSection = this.Configuration.GetSection("Google");
            services.Configure<GoogleSettings>(googleSettingsSection);

            var sendGridSettingsSection = this.Configuration.GetSection("SendGrid");
            services.Configure<SendGridSettings>(sendGridSettingsSection);

            // configure jwt authentication
            var jwtSettings = jwtSettingsSection.Get<JwtSettings>();
            var key = Encoding.ASCII.GetBytes(jwtSettings.Secret);

            services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 8;
                options.Password.RequiredUniqueChars = 0;

                options.User.AllowedUserNameCharacters =
                   "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<TizianaTerenziDbContext>()
            .AddDefaultTokenProviders();

            services.AddCors(options =>
            {
                options.AddPolicy(this.MyAllowSpecificOrigins,
                builder =>
                {
                    builder
                    .WithOrigins("http://localhost:4200", "https://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
                });
            });

            services.AddSignalR();

            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_3_0);

            services.AddTransient(typeof(IRepository<>), typeof(EfRepository<>));
            //services.AddSingleton<IConfiguration>(Configuration);
            services.AddTransient<IProductTypesService, ProductTypesService>();
            services.AddTransient<IFragranceGroupsService, FragranceGroupsService>();
            services.AddTransient<INotesService, NotesService>();
            services.AddTransient<IProductsService, ProductsService>();
            services.AddTransient<IReviewsService, ReviewsService>();
            services.AddTransient<IProductsNotesService, ProductsNotesService>();
            services.AddTransient<IOrdersService, OrdersService>();
            services.AddTransient<IOrderStatusesService, OrderStatusesService>();
            services.AddTransient<IDiscountCodesService, DiscountCodesService>();
            services.AddTransient<ISubscribeService, SubscribeService>();
            services.AddTransient<ISendGridService>(x => new SendGridService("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"));
            services.AddTransient<ICloudinaryService, CloudinaryService>();

            services
                .AddControllers()
                .AddNewtonsoftJson();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory)
        {
            using (var serviceScope = app.ApplicationServices.CreateScope())
            {
                using (var context = serviceScope.ServiceProvider.GetRequiredService<TizianaTerenziDbContext>())
                {
                    context.Database.EnsureCreated();
                    context.SaveChanges();
                }
            }

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            loggerFactory.AddContext(LogLevel.Error, app);

            app.Use(async (ctx, next) =>
            {
                await next();
                if (ctx.Response.StatusCode == 204)
                {
                    ctx.Response.ContentLength = 0;
                }
            });

            app.UseDefaultFiles();
            app.UseStaticFiles();

            app.UseSeedAdminMiddleware();
            app.UseSeedProductTypesMiddleware();
            app.UseSeedProductGroupsMiddleware();
            app.UseSeedNotesMiddleware();
            app.UseSeedProductsMiddleware();
            app.UseSeedOrderStatusesMiddleware();

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseCors(this.MyAllowSpecificOrigins);
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<ProductsHub>("/api/notify");
                endpoints.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
