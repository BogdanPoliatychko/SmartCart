using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Newtonsoft.Json;
using ServerAPI.Models;
using ServerAPI.Settings;

namespace ServerAPI.Data.MongoDB
{
    public class MongoDataSeeder(IWebHostEnvironment webHostEnvironment, ILogger<MongoDataSeeder> logger,
        MongoDbContext mongoDbContext, IOptions<MongoDbSettings> mongoDbSettings)
    {
        private readonly MongoDbContext mongoDbContext = mongoDbContext; // MongoDB database context
        private readonly MongoDbSettings mongoDbSettings = mongoDbSettings.Value; // MongoDB settings

        private readonly IWebHostEnvironment webHostEnvironment = webHostEnvironment; // web host environment
        private readonly ILogger<MongoDataSeeder> logger = logger; // data seeder logger

        // seed all MongoDB collections from JSON files
        public async Task SeedAllFromJsonAsync()
        {
            // stop if JSON seeding is disabled
            if (!mongoDbSettings.SeedFromJson)
                return;

            logger.LogInformation("Seeding markets into MongoDB...\n");
            logger.LogInformation("Seeding products into MongoDB...\n");
            logger.LogInformation("Seeding users into MongoDB...\n");

            await SeedMarketsFromJsonAsync();
            await SeedProductsFromJsonAsync();
            await SeedUsersFromJsonAsync();
        }

        // seed markets from JSON
        private async Task SeedMarketsFromJsonAsync()
        {
            if (mongoDbSettings.SeedOnlyWhenEmpty &&
                await mongoDbContext.Markets.CountDocumentsAsync(market => true) > 0)
                return;

            // get markets JSON file path
            string marketsJsonPath = Path.Combine(webHostEnvironment.ContentRootPath,
                "Data", "Seed", "markets.json");

            if (!File.Exists(marketsJsonPath))
            {
                logger.LogWarning("Markets JSON file was not found: {MarketsJsonPath}\n", marketsJsonPath);
                return;
            }

            // read markets JSON file
            string json = await File.ReadAllTextAsync(marketsJsonPath);

            // deserialize markets list from JSON
            List<MarketModel> markets =
                JsonConvert.DeserializeObject<List<MarketModel>>(json) ?? [];

            foreach (MarketModel market in markets)
            {
                market.Normalize();

                // insert new market or replace existing market by ID in MongoDB
                await mongoDbContext.Markets.ReplaceOneAsync(currentMarket => currentMarket.ID == market.ID,
                    market, new ReplaceOptions { IsUpsert = true });
            }

            logger.LogInformation("Seeded {MarketsCount} markets into MongoDB.\n", markets.Count);
        }

        // seed products from JSON
        private async Task SeedProductsFromJsonAsync()
        {
            if (mongoDbSettings.SeedOnlyWhenEmpty &&
                await mongoDbContext.Products.CountDocumentsAsync(product => true) > 0)
                return;

            // get products JSON file path
            string productsJsonPath = Path.Combine(webHostEnvironment.ContentRootPath,
                "Data", "Seed", "products.json");

            if (!File.Exists(productsJsonPath))
            {
                logger.LogWarning("Products JSON file was not found: {ProductsJsonPath}\n", productsJsonPath);
                return;
            }

            // read products JSON file
            string json = await File.ReadAllTextAsync(productsJsonPath);

            // deserialize products list from JSON
            List<ProductModel> products =
                JsonConvert.DeserializeObject<List<ProductModel>>(json) ?? [];

            foreach (ProductModel product in products)
            {
                product.Normalize();

                // insert new product or replace existing product by ID in MongoDB
                await mongoDbContext.Products.ReplaceOneAsync(currentProduct => currentProduct.ID == product.ID,
                    product, new ReplaceOptions { IsUpsert = true });
            }

            logger.LogInformation("Seeded {ProductsCount} products into MongoDB.\n", products.Count);
        }

        // seed users from JSON
        private async Task SeedUsersFromJsonAsync()
        {
            if (mongoDbSettings.SeedOnlyWhenEmpty &&
                await mongoDbContext.Users.CountDocumentsAsync(user => true) > 0)
                return;

            // get users JSON file path
            string usersJsonPath = Path.Combine(webHostEnvironment.ContentRootPath,
                "Data", "Seed", "users.json");

            if (!File.Exists(usersJsonPath))
            {
                logger.LogWarning("Users JSON file was not found: {UsersJsonPath}\n", usersJsonPath);
                return;
            }

            // read users JSON file
            string json = await File.ReadAllTextAsync(usersJsonPath);

            // deserialize users list from JSON
            List<UserModel> users =
                JsonConvert.DeserializeObject<List<UserModel>>(json) ?? [];

            foreach (UserModel user in users)
            {
                user.Normalize();

                // insert new user or replace existing user by ID in MongoDB
                await mongoDbContext.Users.ReplaceOneAsync(currentUser => currentUser.ID == user.ID,
                    user, new ReplaceOptions { IsUpsert = true });
            }

            logger.LogInformation("Seeded {UsersCount} users into MongoDB.\n", users.Count);
        }
    }
}
