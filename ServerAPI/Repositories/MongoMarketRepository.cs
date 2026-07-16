using MongoDB.Driver;
using ServerAPI.Data.MongoDB;
using ServerAPI.Models;

namespace ServerAPI.Repositories
{
    public class MongoMarketRepository(MongoDbContext mongoDbContext) : IMarketRepository
    {
        // markets collection
        private readonly IMongoCollection<MarketModel> marketsCollection = mongoDbContext.Markets;

        // get all markets
        public async Task<List<MarketModel>> GetAllAsync()
        {
            List<MarketModel> markets = await marketsCollection.Find(market => true).ToListAsync();

            foreach (MarketModel market in markets)
                market.Normalize();

            return markets;
        }

        // get market by ID
        public async Task<MarketModel?> GetByIdAsync(string marketID)
        {
            MarketModel? market = await marketsCollection
                .Find(market => market.ID == marketID).FirstOrDefaultAsync();

            market?.Normalize();

            return market;
        }

        // create new market
        public async Task<MarketModel> CreateAsync(MarketModel market)
        {
            market.Normalize();

            if (string.IsNullOrWhiteSpace(market.ID))
                market.ID = GenerateID();

            market.CreatedAt = DateTime.Now;
            market.UpdatedAt = DateTime.Now;
            market.IsDeleted = false;

            await marketsCollection.InsertOneAsync(market);

            return market;
        }

        // update existing market by ID
        public async Task<MarketModel?> UpdateAsync(string marketID, MarketModel updatedMarket)
        {
            MarketModel? existingMarket = await GetByIdAsync(marketID);

            if (existingMarket == null)
                return null;

            updatedMarket.Normalize();

            updatedMarket.ID = marketID;
            updatedMarket.CreatedAt = existingMarket.CreatedAt;
            updatedMarket.UpdatedAt = DateTime.Now;
            updatedMarket.IsDeleted = existingMarket.IsDeleted;

            ReplaceOneResult result = await marketsCollection.ReplaceOneAsync(
                currentMarket => currentMarket.ID == marketID, updatedMarket);

            if (result.MatchedCount == 0)
                return null;

            updatedMarket.Normalize();

            return updatedMarket;
        }

        // delete market by ID
        public async Task<bool> DeleteAsync(string marketID)
        {
            DeleteResult result = await marketsCollection.DeleteOneAsync(
                market => market.ID == marketID);

            return result.DeletedCount > 0;
        }

        // generate unique market ID
        private static string GenerateID() => Guid.NewGuid().ToString("N")[..16].ToUpperInvariant();
    }
}
