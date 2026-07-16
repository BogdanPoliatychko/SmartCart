using Newtonsoft.Json;
using ServerAPI.Models;
using System.Net;

namespace ServerAPI.NUnit.Tests.Controllers
{
    public class ProductControllerTest
    {
        public string ProductsURL = "https://localhost:5001/api/products"; // products API endpoint
        public string MarketsURL = "https://localhost:5001/api/markets"; // markets API endpoint

        public List<ProductModel>? products; // products list from response

        [SetUp]
        public void Setup()
        {
            // initialize products list before each test
            products = [];
        }

        [TearDown]
        public void TearDown()
        {
            // clean resources
        }

        // test getting all products
        [Test, Category("ProductController")]
        public async Task Get_GetAllProductsToList_ReturnOK()
        {
            // arrange

            // act
            using (var httpClient = new HttpClient())
            {
                using var response = await httpClient.GetAsync(ProductsURL);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    var responseString = await response.Content.ReadAsStringAsync();

                    _ = JsonSerializer.Create();
                    products = JsonConvert.DeserializeObject<List<ProductModel>>(responseString) ?? [];
                }
            }

            // assert
            Assert.That(products, Is.Not.Empty);

            // log
            TestContext.Out.WriteLine($"result: {products?.Count} rows returned");
        }

        // test getting all products with valid product data
        [Test, Category("ProductController")]
        public async Task Get_GetAllProductsToList_ReturnData()
        {
            // arrange
            using var httpClient = new HttpClient();

            // act
            using var response = await httpClient.GetAsync(ProductsURL);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();
            products = JsonConvert.DeserializeObject<List<ProductModel>>(responseString) ?? [];

            // assert
            Assert.That(products, Is.Not.Null);
            Assert.That(products, Is.Not.Empty);

            ProductModel firstProduct = products!.First();

            Assert.Multiple(() =>
            {
                Assert.That(firstProduct.ID, Is.Not.Null.And.Not.Empty);
                Assert.That(firstProduct.Name, Is.Not.Null.And.Not.Empty);
                Assert.That(firstProduct.MarketID, Is.Not.Null.And.Not.Empty);
            });

            // log
            TestContext.Out.WriteLine(
                $"result: product '{firstProduct.Name}' returned from market '{firstProduct.MarketID}'");
        }

        // test getting products by existing category
        [Test, Category("ProductController")]
        public async Task GetByCategoryId_GetProductsCategoryToList_ReturnOK()
        {
            // arrange
            using var httpClient = new HttpClient();
            var (Market, Product) = await GetExistingProductWithMarketAsync(httpClient);
            int categoryID = (int)Product.Category;

            List<ProductModel> products = [];

            // act
            using var response = await httpClient.GetAsync(
                $"{ProductsURL}/category/{categoryID}");

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string responseString = await response.Content.ReadAsStringAsync();

                products = JsonConvert.DeserializeObject<List<ProductModel>>(responseString) ?? [];
            }

            Assert.Multiple(() =>
            {
                // assert
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(products, Is.Not.Empty);
            });

            Assert.That(products.All(product =>
                (int)product.Category == categoryID), Is.True);

            // log
            TestContext.Out.WriteLine(
                $"result: {products.Count} rows returned for category {Product.Category}");
        }

        // test getting products by existing category with valid product data
        [Test, Category("ProductController")]
        public async Task GetByCategoryId_GetProductsCategoryToList_ReturnData()
        {
            // arrange
            using var httpClient = new HttpClient();
            var (Market, Product) = await GetExistingProductWithMarketAsync(httpClient);
            int categoryID = (int)Product.Category;

            List<ProductModel> products = [];

            // act
            using var response = await httpClient.GetAsync($"{ProductsURL}/category/{categoryID}");

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string responseString = await response.Content.ReadAsStringAsync();

                products = JsonConvert.DeserializeObject<List<ProductModel>>(responseString) ?? [];
            }

            Assert.Multiple(() =>
            {
                // assert
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(products, Is.Not.Empty);
            });

            Assert.That(products.Any(product => product.ID == Product.ID), Is.True);

            ProductModel? returnedProduct = products.FirstOrDefault(product => product.ID == Product.ID);

            Assert.Multiple(() =>
            {
                // assert
                Assert.That(returnedProduct, Is.Not.Null);
                Assert.That(returnedProduct?.Name, Is.EqualTo(Product.Name));
                Assert.That(returnedProduct?.Category, Is.EqualTo(Product.Category));
            });

            // log
            TestContext.Out.WriteLine(
                $"result: product {returnedProduct?.Name} returned for category {returnedProduct?.Category}");
        }

        // test getting products by existing market and category
        [Test, Category("ProductController")]
        public async Task GetByMarketAndCategory_GetProductsMarketAndCategoryToList_ReturnOK()
        {
            // arrange
            using var httpClient = new HttpClient();
            var (Market, Product) = await GetExistingProductWithMarketAsync(httpClient);
            string marketID = Market.ID;
            int categoryID = (int)Product.Category;

            // act
            using var response = await httpClient.GetAsync(
                $"{ProductsURL}/market/{marketID}/category/{categoryID}");

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var responseString = await response.Content.ReadAsStringAsync();

                var json = JsonSerializer.Create();
                products = JsonConvert.DeserializeObject<List<ProductModel>>(responseString) ?? [];
            }

            Assert.Multiple(() =>
            {
                // assert
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(products, Is.Not.Empty);
            });
            Assert.That(products?.All(p =>
                p.MarketID == Market.ID &&
                (int)p.Category == categoryID), Is.True);

            // log
            TestContext.Out.WriteLine(
                $"result: {products?.Count} rows returned for market {Market.Name} and category {Product.Category}");
        }

        // test getting products by existing market and category with valid product data
        [Test, Category("ProductController")]
        public async Task GetByMarketAndCategory_GetProductsMarketAndCategoryToList_ReturnData()
        {
            // arrange
            using var httpClient = new HttpClient();
            var (Market, Product) = await GetExistingProductWithMarketAsync(httpClient);
            string marketID = Market.ID;
            int categoryID = (int)Product.Category;

            // act
            using var response = await httpClient.GetAsync(
                $"{ProductsURL}/market/{marketID}/category/{categoryID}");

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var responseString = await response.Content.ReadAsStringAsync();

                var json = JsonSerializer.Create();
                products = JsonConvert.DeserializeObject<List<ProductModel>>(responseString) ?? [];
            }

            Assert.Multiple(() =>
            {
                // assert
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(products, Is.Not.Empty);
            });
            Assert.That(products?.Any(p => p.ID == Product.ID), Is.True);

            ProductModel? returnedProduct = products?.First(p => p.ID == Product.ID);
            Assert.Multiple(() =>
            {
                Assert.That(returnedProduct?.Name, Is.EqualTo(Product.Name));
                Assert.That(returnedProduct?.MarketID, Is.EqualTo(Market.ID));
                Assert.That(returnedProduct?.Category, Is.EqualTo(Product.Category));
            });

            // log
            TestContext.Out.WriteLine(
                $"result: product {returnedProduct?.Name} returned for market {Market.Name} " +
                $"and category {returnedProduct?.Category}");
        }

        // get existing product and its related market from API
        private async Task<(MarketModel Market, ProductModel Product)> 
            GetExistingProductWithMarketAsync(HttpClient httpClient)
        {
            var allProducts = await GetAllProductsAsync(httpClient);
            var allMarkets = await GetAllMarketsAsync(httpClient);

            Assert.Multiple(() =>
            {
                Assert.That(allProducts, Is.Not.Empty);
                Assert.That(allMarkets, Is.Not.Empty);
            });

            ProductModel? foundProduct = allProducts.FirstOrDefault(p =>
                allMarkets.Any(m => m.ID == p.MarketID));

            Assert.That(foundProduct, Is.Not.Null,
                "result: there is no product with MarketName matching an existing market name");

            ProductModel product = foundProduct!;

            MarketModel market = allMarkets.First(m => m.ID == product.MarketID);

            return (market, product);
        }

        // get all products from products API
        private async Task<List<ProductModel>> GetAllProductsAsync(HttpClient httpClient)
        {
            using var response = await httpClient.GetAsync(ProductsURL);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();
            var allProducts = JsonConvert.DeserializeObject<List<ProductModel>>(responseString) ?? [];

            Assert.That(allProducts, Is.Not.Null);
            return allProducts;
        }

        // get all markets from markets API
        private async Task<List<MarketModel>> GetAllMarketsAsync(HttpClient httpClient)
        {
            using var response = await httpClient.GetAsync(MarketsURL);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();
            var allMarkets = JsonConvert.DeserializeObject<List<MarketModel>>(responseString) ?? [];

            Assert.That(allMarkets, Is.Not.Null);
            return allMarkets;
        }
    }
}
