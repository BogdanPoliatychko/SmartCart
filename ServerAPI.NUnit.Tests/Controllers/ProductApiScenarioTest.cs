using Newtonsoft.Json;
using ServerAPI.Models;
using System.Net;
using System.Net.Http.Json;

namespace ServerAPI.NUnit.Tests.Controllers
{
    public class ProductApiScenarioTest
    {
        private const string ProductsURL = "https://localhost:5001/api/products";
        private const string MarketsURL = "https://localhost:5001/api/markets";

        // test getting all products
        [Test, Category("ApiScenario")]
        public async Task GetAllProducts_ReturnProductsList()
        {
            using HttpClient httpClient = new();

            // send GET request to products endpoint
            using HttpResponseMessage response = await httpClient.GetAsync(ProductsURL);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize products list from response
            List<ProductModel>? products = JsonConvert.DeserializeObject<List<ProductModel>>(
                responseString);

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Is.Not.Empty);

            TestContext.Out.WriteLine($"result: received {products!.Count} products");
        }

        // test getting product by existing ID
        [Test, Category("ApiScenario")]
        public async Task GetProductByExistingId_ReturnProduct()
        {
            using HttpClient httpClient = new();

            ProductModel existingProduct = await GetFirstExistingProductAsync(httpClient);

            // send GET request to product by ID endpoint
            using HttpResponseMessage response = await httpClient.GetAsync(
                $"{ProductsURL}/{existingProduct.ID}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize product from response
            ProductModel? product = JsonConvert.DeserializeObject<ProductModel>(responseString);

            Assert.That(product, Is.Not.Null);

            // check if returned product data is correct
            Assert.Multiple(() =>
            {
                Assert.That(product!.ID, Is.EqualTo(existingProduct.ID));
                Assert.That(product.Name, Is.EqualTo(existingProduct.Name));
                Assert.That(product.MarketID, Is.EqualTo(existingProduct.MarketID));
                Assert.That(product.Category, Is.EqualTo(existingProduct.Category));
            });

            TestContext.Out.WriteLine($"result: product {product!.Name} was found by ID {product.ID}");
        }

        // test getting product by not existing ID
        [Test, Category("ApiScenario")]
        public async Task GetProductByNotExistingId_ReturnNotFound()
        {
            using HttpClient httpClient = new();

            string notExistingProductID = $"NOT_EXISTING_{Guid.NewGuid():N}";

            // send GET request with not existing product ID
            using HttpResponseMessage response = await httpClient.GetAsync(
                $"{ProductsURL}/{notExistingProductID}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            TestContext.Out.WriteLine(
                $"result: not existing product ID {notExistingProductID} returned NotFound");
        }

        // test getting products by existing category
        [Test, Category("ApiScenario")]
        public async Task GetProductsByExistingCategory_ReturnProducts()
        {
            using HttpClient httpClient = new();

            ProductModel existingProduct = await GetFirstExistingProductAsync(httpClient);

            int categoryID = (int)existingProduct.Category;

            // create request URL with existing category ID
            string requestURL = $"{ProductsURL}/category/{categoryID}";

            // send GET request to products by category endpoint
            using HttpResponseMessage response = await httpClient.GetAsync(requestURL);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize products list from response
            List<ProductModel>? products = JsonConvert.DeserializeObject<List<ProductModel>>(
                responseString);

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Is.Not.Empty);

            // check if all returned products belong to selected category
            Assert.That(products!.All(product => product.Category == existingProduct.Category),
                Is.True);

            TestContext.Out.WriteLine(
                $"result: received {products.Count} products for category {existingProduct.Category}");
        }

        // test getting products by not existing category
        [Test, Category("ApiScenario")]
        public async Task GetProductsByNotExistingCategory_ReturnEmptyProductsList()
        {
            using HttpClient httpClient = new();

            int notExistingCategoryID = int.MaxValue;

            // create request URL with not existing category ID
            string requestURL = $"{ProductsURL}/category/{notExistingCategoryID}";

            // send GET request to products by category endpoint
            using HttpResponseMessage response = await httpClient.GetAsync(requestURL);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize products list from response
            List<ProductModel>? products = JsonConvert.DeserializeObject<List<ProductModel>>(responseString);

            // check if not existing category returned empty products list
            Assert.That(products, Is.Not.Null);
            Assert.That(products, Is.Empty);

            TestContext.Out.WriteLine(
                $"result: not existing category ID {notExistingCategoryID} returned empty products list");
        }

        // test getting products by existing market and category
        [Test, Category("ApiScenario")]
        public async Task GetProductsByExistingMarketAndCategory_ReturnProducts()
        {
            using HttpClient httpClient = new();

            ProductModel existingProduct = await GetFirstExistingProductAsync(httpClient);

            // create request URL with existing market ID and category ID
            string requestURL =
                $"{ProductsURL}" +
                $"/market/{Uri.EscapeDataString(existingProduct.MarketID)}" +
                $"/category/{(int)existingProduct.Category}";

            // send GET request to products by market and category endpoint
            using HttpResponseMessage response = await httpClient.GetAsync(requestURL);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize products list from response
            List<ProductModel>? products = JsonConvert.DeserializeObject<List<ProductModel>>(
                responseString);

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Is.Not.Empty);

            // check if all returned products belong to selected market and category
            Assert.That(
                products!.All(product =>
                    product.MarketID == existingProduct.MarketID &&
                    product.Category == existingProduct.Category),
                Is.True);

            TestContext.Out.WriteLine(
                $"result: received {products.Count} products for market " +
                $"{existingProduct.MarketID} and category {existingProduct.Category}");
        }

        // test getting products by not existing market
        [Test, Category("ApiScenario")]
        public async Task GetProductsByNotExistingMarket_ReturnEmptyProductsList()
        {
            using HttpClient httpClient = new();

            ProductModel existingProduct = await GetFirstExistingProductAsync(httpClient);

            string notExistingMarketID = $"NOT_EXISTING_{Guid.NewGuid():N}";

            // create request URL with not existing market ID
            string requestURL =
                $"{ProductsURL}" +
                $"/market/{Uri.EscapeDataString(notExistingMarketID)}" +
                $"/category/{(int)existingProduct.Category}";

            // send GET request to products by market and category endpoint
            using HttpResponseMessage response = await httpClient.GetAsync(requestURL);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize products list from response
            List<ProductModel>? products = JsonConvert.DeserializeObject<List<ProductModel>>(
                responseString);

            // check if not existing market returned empty products list
            Assert.That(products, Is.Not.Null);
            Assert.That(products, Is.Empty);

            TestContext.Out.WriteLine(
                $"result: not existing market ID {notExistingMarketID} returned empty products list");
        }

        // test getting all products with valid product data
        [Test, Category("ApiScenario")]
        public async Task GetAllProducts_ReturnValidProductData()
        {
            using HttpClient httpClient = new();

            List<ProductModel> products = await GetAllProductsAsync(httpClient);

            // normalize all products after loading from response
            foreach (ProductModel product in products)
                product.Normalize();

            ProductModel firstProduct = products.First();

            // check if first product data is valid
            Assert.Multiple(() =>
            {
                Assert.That(firstProduct.ID, Is.Not.Null.And.Not.Empty);
                Assert.That(firstProduct.MarketID, Is.Not.Null.And.Not.Empty);
                Assert.That(firstProduct.Name, Is.Not.Null.And.Not.Empty);

                Assert.That(firstProduct.Price, Is.GreaterThanOrEqualTo(0));
                Assert.That(firstProduct.GetActualPrice(), Is.GreaterThanOrEqualTo(0));

                Assert.That(firstProduct.PackageSize, Is.GreaterThan(0));

                Assert.That(firstProduct.CreatedAt, Is.Not.EqualTo(default(DateTime)));
                Assert.That(firstProduct.UpdatedAt, Is.Not.EqualTo(default(DateTime)));
            });

            TestContext.Out.WriteLine($"result: product data is valid for {firstProduct.Name}");
        }

        // test discounted products actual price calculation
        [Test, Category("ApiScenario")]
        public async Task GetAllProducts_DiscountedProductsHaveCorrectActualPrice()
        {
            using HttpClient httpClient = new();

            List<ProductModel> products = await GetAllProductsAsync(httpClient);

            // get products with active discount
            List<ProductModel> discountedProducts = [.. products.Where(product => product.IsDiscountActive())];

            // skip test if there are no discounted products
            if (discountedProducts.Count == 0)
            {
                Assert.Pass("No active discounted products found. Test skipped.");
                return;
            }

            ProductModel discountedProduct = discountedProducts.First();

            // calculate actual product price with discount
            decimal actualPrice = discountedProduct.GetActualPrice();

            // check if discounted product price is correct
            Assert.Multiple(() =>
            {
                Assert.That(discountedProduct.DiscountPercent, Is.GreaterThan(0));
                Assert.That(actualPrice, Is.GreaterThanOrEqualTo(0));
                Assert.That(actualPrice, Is.LessThan(discountedProduct.Price));
            });

            TestContext.Out.WriteLine(
                $"result: discounted product {discountedProduct.Name} has actual price {actualPrice}");
        }

        // get first existing product from ServerAPI
        private static async Task<ProductModel> GetFirstExistingProductAsync(HttpClient httpClient)
        {
            List<ProductModel> products = await GetAllProductsAsync(httpClient);

            Assert.That(products, Is.Not.Empty);

            // return first existing product
            return products.First();
        }

        // get all products from ServerAPI
        private static async Task<List<ProductModel>> GetAllProductsAsync(HttpClient httpClient)
        {
            // send GET request to products endpoint
            using HttpResponseMessage response = await httpClient.GetAsync(ProductsURL);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize products list from response
            List<ProductModel>? products = JsonConvert.DeserializeObject<List<ProductModel>>(
                responseString);

            Assert.That(products, Is.Not.Null);

            return products!;
        }

        // test creating new product
        [Test, Category("ApiScenario")]
        public async Task Post_CreateProduct_ReturnCreatedProduct()
        {
            using HttpClient httpClient = new();

            MarketModel existingMarket = await GetFirstExistingMarketAsync(httpClient);

            ProductModel newProduct = CreateTestProduct(existingMarket.ID);

            ProductModel? createdProduct = null;

            try
            {
                // send POST request to create product
                using HttpResponseMessage response = await httpClient.PostAsJsonAsync(
                    ProductsURL, newProduct);

                string responseString = await response.Content.ReadAsStringAsync();

                // check if product was created successfully
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), responseString);

                // deserialize created product from response
                createdProduct = JsonConvert.DeserializeObject<ProductModel>(responseString);

                Assert.That(createdProduct, Is.Not.Null);

                Assert.Multiple(() =>
                {
                    Assert.That(createdProduct!.ID, Is.Not.Null.And.Not.Empty);
                    Assert.That(createdProduct.MarketID, Is.EqualTo(existingMarket.ID));
                    Assert.That(createdProduct.Name, Is.EqualTo(newProduct.Name));
                    Assert.That(createdProduct.Description, Is.EqualTo(newProduct.Description));
                    Assert.That(createdProduct.Price, Is.EqualTo(newProduct.Price));
                    Assert.That(createdProduct.Category, Is.EqualTo(newProduct.Category));
                    Assert.That(createdProduct.Status, Is.EqualTo(ProductStatus.Active));
                    Assert.That(createdProduct.IsAvailable, Is.True);
                    Assert.That(createdProduct.CreatedAt, Is.Not.EqualTo(default(DateTime)));
                    Assert.That(createdProduct.UpdatedAt, Is.Not.EqualTo(default(DateTime)));
                });

                TestContext.Out.WriteLine(
                    $"result: created product {createdProduct!.Name} with ID {createdProduct.ID}");
            }
            finally
            {
                // cleanup created product
                if (createdProduct != null && !string.IsNullOrWhiteSpace(createdProduct.ID))
                    await DeleteProductIfExistsAsync(httpClient, createdProduct.ID);
            }
        }

        // test updating existing product
        [Test, Category("ApiScenario")]
        public async Task Put_UpdateExistingProduct_ReturnUpdatedProduct()
        {
            using HttpClient httpClient = new();

            MarketModel existingMarket = await GetFirstExistingMarketAsync(httpClient);

            ProductModel createdProduct = await CreateTestProductAsync(
                httpClient, existingMarket.ID);

            try
            {
                // update product data
                createdProduct.Name = "Updated Test Product";
                createdProduct.Description = "Updated product description";
                createdProduct.Price = 19.99m;
                createdProduct.Category = Categories.Drinks;
                createdProduct.Unit = ProductUnit.Liter;
                createdProduct.PackageSize = 1.5m;
                createdProduct.StockQuantity = 25;
                createdProduct.MinimumStockQuantity = 5;
                createdProduct.IsAvailable = true;
                createdProduct.Status = ProductStatus.Active;

                // send PUT request to update product
                using HttpResponseMessage response = await httpClient.PutAsJsonAsync(
                    $"{ProductsURL}/{createdProduct.ID}", createdProduct);

                string responseString = await response.Content.ReadAsStringAsync();

                // check if product was updated successfully
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), responseString);

                // deserialize updated product from response
                ProductModel? updatedProduct = JsonConvert.DeserializeObject<ProductModel>(
                    responseString);

                Assert.That(updatedProduct, Is.Not.Null);

                DateTime createdAtUtc = updatedProduct!.CreatedAt.ToUniversalTime();
                DateTime updatedAtUtc = updatedProduct.UpdatedAt.ToUniversalTime();

                Assert.Multiple(() =>
                {
                    Assert.That(updatedProduct.ID, Is.EqualTo(createdProduct.ID));
                    Assert.That(updatedProduct.MarketID, Is.EqualTo(existingMarket.ID));
                    Assert.That(updatedProduct.Name, Is.EqualTo("Updated Test Product"));
                    Assert.That(updatedProduct.Description, Is.EqualTo("Updated product description"));
                    Assert.That(updatedProduct.Price, Is.EqualTo(19.99m));
                    Assert.That(updatedProduct.Category, Is.EqualTo(Categories.Drinks));
                    Assert.That(updatedProduct.Unit, Is.EqualTo(ProductUnit.Liter));
                    Assert.That(updatedProduct.PackageSize, Is.EqualTo(1.5m));
                    Assert.That(updatedProduct.StockQuantity, Is.EqualTo(25));
                    Assert.That(updatedProduct.MinimumStockQuantity, Is.EqualTo(5));
                    Assert.That(updatedProduct.IsAvailable, Is.True);
                    Assert.That(updatedProduct.Status, Is.EqualTo(ProductStatus.Active));

                    Assert.That(updatedProduct.CreatedAt, Is.Not.EqualTo(default(DateTime)));
                    Assert.That(updatedProduct.UpdatedAt, Is.Not.EqualTo(default(DateTime)));
                    Assert.That(updatedAtUtc, Is.GreaterThanOrEqualTo(createdAtUtc));
                });

                TestContext.Out.WriteLine(
                    $"result: updated product {updatedProduct.Name} with ID {updatedProduct.ID}");
            }
            finally
            {
                // cleanup created product
                await DeleteProductIfExistsAsync(httpClient, createdProduct.ID);
            }
        }

        // test updating not existing product
        [Test, Category("ApiScenario")]
        public async Task Put_NotExistingProduct_ReturnNotFound()
        {
            using HttpClient httpClient = new();

            MarketModel existingMarket = await GetFirstExistingMarketAsync(httpClient);

            string notExistingProductID = $"NOT_EXISTING_{Guid.NewGuid():N}";

            ProductModel product = CreateTestProduct(existingMarket.ID);
            product.ID = notExistingProductID;

            // send PUT request with not existing product ID
            using HttpResponseMessage response = await httpClient.PutAsJsonAsync(
                $"{ProductsURL}/{notExistingProductID}", product);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            TestContext.Out.WriteLine(
                $"result: not existing product ID {notExistingProductID} returned NotFound on PUT");
        }

        // test deleting existing product
        [Test, Category("ApiScenario")]
        public async Task Delete_ExistingProduct_ReturnNoContent()
        {
            using HttpClient httpClient = new();

            MarketModel existingMarket = await GetFirstExistingMarketAsync(httpClient);

            ProductModel createdProduct = await CreateTestProductAsync(
                httpClient, existingMarket.ID);

            // send DELETE request to delete product
            using HttpResponseMessage deleteResponse = await httpClient.DeleteAsync(
                $"{ProductsURL}/{createdProduct.ID}");

            // check if product was deleted successfully
            Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));

            // check if deleted product is not available anymore
            using HttpResponseMessage getResponse = await httpClient.GetAsync(
                $"{ProductsURL}/{createdProduct.ID}");

            Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            TestContext.Out.WriteLine($"result: deleted product with ID {createdProduct.ID}");
        }

        // test deleting not existing product
        [Test, Category("ApiScenario")]
        public async Task Delete_NotExistingProduct_ReturnNotFound()
        {
            using HttpClient httpClient = new();

            string notExistingProductID = $"NOT_EXISTING_{Guid.NewGuid():N}";

            // send DELETE request with not existing product ID
            using HttpResponseMessage response = await httpClient.DeleteAsync(
                $"{ProductsURL}/{notExistingProductID}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            TestContext.Out.WriteLine(
                $"result: not existing product ID {notExistingProductID} returned NotFound on DELETE");
        }

        // create test product model
        private static ProductModel CreateTestProduct(string marketID)
        {
            return new ProductModel
            {
                ID = string.Empty,

                MarketID = marketID,

                Name = $"Test Product {Guid.NewGuid():N}",
                Description = "Test product description",

                Price = 9.99m,
                OldPrice = null,

                HasDiscount = false,
                DiscountPercent = 0,
                DiscountStartDate = null,
                DiscountEndDate = null,

                Image = string.Empty,
                Category = Categories.Produce,

                Unit = ProductUnit.Piece,
                PackageSize = 1,

                CaloriesPer100g = 100,
                ProteinsPer100g = 5,
                FatsPer100g = 2,
                CarbohydratesPer100g = 15,

                IsAvailable = true,
                StockQuantity = 10,
                MinimumStockQuantity = 2,

                Status = ProductStatus.Active,

                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,

                IsDeleted = false
            };
        }

        // create test product through ServerAPI
        private static async Task<ProductModel> CreateTestProductAsync(
            HttpClient httpClient, string marketID)
        {
            ProductModel newProduct = CreateTestProduct(marketID);

            using HttpResponseMessage response = await httpClient.PostAsJsonAsync(
                ProductsURL, newProduct);

            string responseString = await response.Content.ReadAsStringAsync();

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), responseString);

            ProductModel? createdProduct = JsonConvert.DeserializeObject<ProductModel>(
                responseString);

            Assert.That(createdProduct, Is.Not.Null);
            Assert.That(createdProduct!.ID, Is.Not.Null.And.Not.Empty);

            return createdProduct;
        }

        // delete product if it exists
        private static async Task DeleteProductIfExistsAsync(
            HttpClient httpClient, string productID)
        {
            if (string.IsNullOrWhiteSpace(productID))
                return;

            using HttpResponseMessage response = await httpClient.DeleteAsync(
                $"{ProductsURL}/{productID}");

            TestContext.Out.WriteLine(
                $"cleanup: delete product {productID} returned {response.StatusCode}");
        }

        // get first existing market from ServerAPI
        private static async Task<MarketModel> GetFirstExistingMarketAsync(HttpClient httpClient)
        {
            using HttpResponseMessage response = await httpClient.GetAsync(MarketsURL);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            List<MarketModel>? markets =
                JsonConvert.DeserializeObject<List<MarketModel>>(responseString);

            Assert.That(markets, Is.Not.Null);
            Assert.That(markets, Is.Not.Empty);

            return markets!.First();
        }
    }
}
