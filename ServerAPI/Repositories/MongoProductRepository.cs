using MongoDB.Driver;
using ServerAPI.Data.MongoDB;
using ServerAPI.Models;

namespace ServerAPI.Repositories
{
    public class MongoProductRepository(MongoDbContext mongoDbContext) : IProductRepository
    {
        // products collection
        private readonly IMongoCollection<ProductModel> productsCollection = mongoDbContext.Products;

        // get all products
        public async Task<List<ProductModel>> GetAllAsync()
        {
            List<ProductModel> products = await productsCollection
                .Find(product => true).ToListAsync();

            foreach (ProductModel product in products)
                product.Normalize();

            return products;
        }

        // get product by ID
        public async Task<ProductModel?> GetByIdAsync(string productID)
        {
            ProductModel? product = await productsCollection
                .Find(product => product.ID == productID).FirstOrDefaultAsync();

            product?.Normalize();

            return product;
        }

        // get products by category ID
        public async Task<List<ProductModel>> GetByCategoryIdAsync(int categoryID)
        {
            List<ProductModel> products = await productsCollection
                .Find(product =>
                    (int)product.Category == categoryID &&
                    !product.IsDeleted &&
                    product.Status == ProductStatus.Active &&
                    product.IsAvailable)
                .ToListAsync();

            foreach (ProductModel product in products)
                product.Normalize();

            return products;
        }

        // get products by market ID and category ID
        public async Task<List<ProductModel>> GetByMarketIdAndCategoryIdAsync(string marketID, int categoryID)
        {
            List<ProductModel> products = await productsCollection
                .Find(product =>
                    product.MarketID == marketID &&
                    (int)product.Category == categoryID &&
                    !product.IsDeleted &&
                    product.Status == ProductStatus.Active &&
                    product.IsAvailable)
                .ToListAsync();

            foreach (ProductModel product in products)
                product.Normalize();

            return products;
        }

        // create new product
        public async Task<ProductModel> CreateAsync(ProductModel product)
        {
            product.Normalize();

            if (string.IsNullOrWhiteSpace(product.ID))
                product.ID = GenerateID();

            product.CreatedAt = DateTime.Now;
            product.UpdatedAt = DateTime.Now;
            product.IsDeleted = false;

            await productsCollection.InsertOneAsync(product);

            return product;
        }

        // update existing product by ID
        public async Task<ProductModel?> UpdateAsync(string productID, ProductModel updatedProduct)
        {
            ProductModel? existingProduct = await GetByIdAsync(productID);

            if (existingProduct == null)
                return null;

            updatedProduct.Normalize();

            updatedProduct.ID = productID;
            updatedProduct.CreatedAt = existingProduct.CreatedAt;
            updatedProduct.UpdatedAt = DateTime.Now;
            updatedProduct.IsDeleted = existingProduct.IsDeleted;

            ReplaceOneResult result = await productsCollection.ReplaceOneAsync(
                currentProduct => currentProduct.ID == productID, updatedProduct);

            if (result.MatchedCount == 0)
                return null;

            updatedProduct.Normalize();

            return updatedProduct;
        }

        // delete product by ID
        public async Task<bool> DeleteAsync(string productID)
        {
            DeleteResult result = await productsCollection.DeleteOneAsync(
                product => product.ID == productID);

            return result.DeletedCount > 0;
        }

        // generate unique product ID
        private static string GenerateID() => Guid.NewGuid().ToString("N")[..16].ToUpperInvariant();
    }
}
