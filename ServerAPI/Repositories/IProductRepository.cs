using ServerAPI.Models;

namespace ServerAPI.Repositories
{
    public interface IProductRepository
    {
        // get all products
        Task<List<ProductModel>> GetAllAsync();

        // get product by ID
        Task<ProductModel?> GetByIdAsync(string productID);

        // get products by category ID
        Task<List<ProductModel>> GetByCategoryIdAsync(int categoryID);

        // get products by market ID and category ID
        Task<List<ProductModel>> GetByMarketIdAndCategoryIdAsync(string marketID, int categoryID);

        // create new product
        Task<ProductModel> CreateAsync(ProductModel product);

        // update existing product by ID
        Task<ProductModel?> UpdateAsync(string productID, ProductModel product);

        // delete product by ID
        Task<bool> DeleteAsync(string productID);
    }
}
