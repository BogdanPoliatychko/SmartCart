using ServerAPI.Data.MongoDB;

namespace ServerAPI
{
    public class Program
    {
        // application entry point
        public static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            // seed MongoDB from JSON before server starts
            SeedMongoData(host);

            // force host to initialize and log lifetime messages
            var lifetime = host.Services.GetRequiredService<IHostApplicationLifetime>();
            lifetime.ApplicationStarted.Register(static () => Console.WriteLine());

            // run application host
            host.Run();
        }

        // seed MongoDB from JSON before server starts
        private static void SeedMongoData(IHost host)
        {
            using IServiceScope scope = host.Services.CreateScope();

            ILogger<Program> logger =
                scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            try
            {
                MongoDataSeeder mongoDataSeeder =
                    scope.ServiceProvider.GetRequiredService<MongoDataSeeder>();

                mongoDataSeeder.SeedAllFromJsonAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "MongoDB seeding failed. Server will continue running.\n");
            }
        }

        // create application host builder
        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder => webBuilder.UseStartup<Startup>());
    }
}
