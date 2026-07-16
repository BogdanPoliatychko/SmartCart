using Microsoft.OpenApi.Models;
using QuestPDF.Infrastructure;
using ServerAPI.Data.MongoDB;
using ServerAPI.Models.Email;
using ServerAPI.Repositories;
using ServerAPI.Services.Email;
using ServerAPI.Services.Pdf;
using ServerAPI.Services.Telegram;
using ServerAPI.Settings;

namespace ServerAPI
{
    public class Startup(IConfiguration configuration)
    {
        public IConfiguration Configuration { get; } = configuration; // application configuration

        // add services to container
        public void ConfigureServices(IServiceCollection services)
        {
            // configure QuestPDF license
            QuestPDF.Settings.License = LicenseType.Community;

            services.AddControllers();

            // configure MongoDB services
            services.Configure<MongoDbSettings>(Configuration.GetSection("MongoDb"));
            services.AddSingleton<MongoDbContext>();
            services.AddScoped<IProductRepository, MongoProductRepository>();
            services.AddScoped<IMarketRepository, MongoMarketRepository>();
            services.AddScoped<IUserRepository, MongoUserRepository>();
            services.AddTransient<MongoDataSeeder>();

            // configure PDF services
            services.AddScoped<IShoppingListPdfService, ShoppingListPdfService>();

            // configure Email services
            services.Configure<EmailSettings>(Configuration.GetSection("EmailSettings"));
            services.AddScoped<IEmailService, SmtpEmailService>();

            // configure Telegram bot services
            services.Configure<TelegramBotSettings>(Configuration.GetSection("TelegramBotSettings"));
            services.AddHostedService<SmartCartTelegramBotService>();

            // configure Swagger
            services.AddSwaggerGen(c => 
                c.SwaggerDoc("v1.0", new OpenApiInfo { Title = "API SmartCart", Version = "v1.0" }));
        }

        // configure HTTP request pipeline
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1.0/swagger.json", "API v1.0"));
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            app.UseEndpoints(endpoints => endpoints.MapControllers());
        }
    }
}
