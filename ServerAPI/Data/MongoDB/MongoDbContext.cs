using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ServerAPI.Models;
using ServerAPI.Settings;

namespace ServerAPI.Data.MongoDB
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase database; // MongoDB database instance

        // initialize MongoDB context
        public MongoDbContext(IOptions<MongoDbSettings> mongoDbSettings)
        {
            MongoDbSettings settings = mongoDbSettings.Value;

            MongoClient mongoClient = new(settings.ConnectionString);

            database = mongoClient.GetDatabase(settings.DatabaseName);
        }

        public IMongoCollection<ProductModel> Products =>
            database.GetCollection<ProductModel>("products"); // products collection

        public IMongoCollection<MarketModel> Markets =>
            database.GetCollection<MarketModel>("markets"); // markets collection

        public IMongoCollection<UserModel> Users =>
            database.GetCollection<UserModel>("users"); // users collection
    }
}
