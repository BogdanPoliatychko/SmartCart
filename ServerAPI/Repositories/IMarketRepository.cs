using ServerAPI.Models;

namespace ServerAPI.Repositories
{
    public interface IMarketRepository
    {
        // get all markets
        Task<List<MarketModel>> GetAllAsync();

        // get market by ID
        Task<MarketModel?> GetByIdAsync(string marketID);

        // create new market
        Task<MarketModel> CreateAsync(MarketModel market);

        // update existing market by ID
        Task<MarketModel?> UpdateAsync(string marketID, MarketModel market);

        // delete market by ID
        Task<bool> DeleteAsync(string marketID);
    }
}
