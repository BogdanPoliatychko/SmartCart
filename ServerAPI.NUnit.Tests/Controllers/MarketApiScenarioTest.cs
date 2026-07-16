using Newtonsoft.Json;
using ServerAPI.Models;
using System.Net;
using System.Net.Http.Json;

namespace ServerAPI.NUnit.Tests.Controllers
{
    public class MarketApiScenarioTest
    {
        private const string MarketsURL = "https://localhost:5001/api/markets";

        // test getting all markets
        [Test, Category("ApiScenario")]
        public async Task GetAllMarkets_ReturnMarketsList()
        {
            using HttpClient httpClient = new();

            // send GET request to markets endpoint
            using HttpResponseMessage response = await httpClient.GetAsync(MarketsURL);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize markets list from response
            List<MarketModel>? markets = JsonConvert.DeserializeObject<List<MarketModel>>(responseString);

            Assert.That(markets, Is.Not.Null);
            Assert.That(markets, Is.Not.Empty);

            TestContext.Out.WriteLine($"result: received {markets!.Count} markets");
        }

        // test getting market by existing ID
        [Test, Category("ApiScenario")]
        public async Task GetMarketByExistingId_ReturnMarket()
        {
            using HttpClient httpClient = new();

            MarketModel existingMarket = await GetFirstExistingMarketAsync(httpClient);

            // send GET request to market by ID endpoint
            using HttpResponseMessage response = await httpClient.GetAsync(
                $"{MarketsURL}/{existingMarket.ID}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize market from response
            MarketModel? market = JsonConvert.DeserializeObject<MarketModel>(responseString);

            Assert.That(market, Is.Not.Null);

            // check if returned market data is correct
            Assert.Multiple(() =>
            {
                Assert.That(market!.ID, Is.EqualTo(existingMarket.ID));
                Assert.That(market.Name, Is.EqualTo(existingMarket.Name));
                Assert.That(market.Address, Is.Not.Null);
            });

            TestContext.Out.WriteLine($"result: market {market!.Name} was found by ID {market.ID}");
        }

        // test getting market by not existing ID
        [Test, Category("ApiScenario")]
        public async Task GetMarketByNotExistingId_ReturnNotFound()
        {
            using HttpClient httpClient = new();

            string notExistingMarketID = $"NOT_EXISTING_{Guid.NewGuid():N}";

            // send GET request with not existing market ID
            using HttpResponseMessage response = await httpClient.GetAsync(
                $"{MarketsURL}/{notExistingMarketID}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            TestContext.Out.WriteLine(
                $"result: not existing market ID {notExistingMarketID} returned NotFound");
        }

        // test getting all markets with valid market data
        [Test, Category("ApiScenario")]
        public async Task GetAllMarkets_ReturnValidMarketData()
        {
            using HttpClient httpClient = new();

            List<MarketModel> markets = await GetAllMarketsAsync(httpClient);

            // normalize all markets after loading from response
            foreach (MarketModel market in markets)
                market.Normalize();

            MarketModel firstMarket = markets.First();

            // check if first market data is valid
            Assert.Multiple(() =>
            {
                Assert.That(firstMarket.ID, Is.Not.Null.And.Not.Empty);
                Assert.That(firstMarket.Name, Is.Not.Null.And.Not.Empty);
                Assert.That(firstMarket.Address, Is.Not.Null);
                Assert.That(firstMarket.Rating, Is.InRange(0, 5));
                Assert.That(firstMarket.CreatedAt, Is.Not.EqualTo(default(DateTime)));
                Assert.That(firstMarket.UpdatedAt, Is.Not.EqualTo(default(DateTime)));
            });

            TestContext.Out.WriteLine($"result: market data is valid for {firstMarket.Name}");
        }

        // get first existing market from ServerAPI
        private static async Task<MarketModel> GetFirstExistingMarketAsync(HttpClient httpClient)
        {
            List<MarketModel> markets = await GetAllMarketsAsync(httpClient);

            Assert.That(markets, Is.Not.Empty);

            // return first existing market
            return markets.First();
        }

        // get all markets from ServerAPI
        private static async Task<List<MarketModel>> GetAllMarketsAsync(HttpClient httpClient)
        {
            // send GET request to markets endpoint
            using HttpResponseMessage response = await httpClient.GetAsync(MarketsURL);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize markets list from response
            List<MarketModel>? markets = JsonConvert.DeserializeObject<List<MarketModel>>(responseString);

            Assert.That(markets, Is.Not.Null);

            return markets!;
        }

        // test creating new market
        [Test, Category("ApiScenario")]
        public async Task Post_CreateMarket_ReturnCreatedMarket()
        {
            using HttpClient httpClient = new();

            MarketModel newMarket = CreateTestMarket();

            MarketModel? createdMarket = null;

            try
            {
                // send POST request to create market
                using HttpResponseMessage response = await httpClient.PostAsJsonAsync(
                    MarketsURL, newMarket);

                string responseString = await response.Content.ReadAsStringAsync();

                // check if market was created successfully
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), responseString);

                // deserialize created market from response
                createdMarket = JsonConvert.DeserializeObject<MarketModel>(responseString);

                Assert.That(createdMarket, Is.Not.Null);

                Assert.Multiple(() =>
                {
                    Assert.That(createdMarket!.ID, Is.Not.Null.And.Not.Empty);
                    Assert.That(createdMarket.Name, Is.EqualTo(newMarket.Name));
                    Assert.That(createdMarket.Email, Is.EqualTo(newMarket.Email));
                    Assert.That(createdMarket.Address, Is.Not.Null);
                    Assert.That(createdMarket.CreatedAt, Is.Not.EqualTo(default(DateTime)));
                    Assert.That(createdMarket.UpdatedAt, Is.Not.EqualTo(default(DateTime)));
                });

                TestContext.Out.WriteLine(
                    $"result: created market {createdMarket!.Name} with ID {createdMarket.ID}");
            }
            finally
            {
                // cleanup created market
                if (createdMarket != null && !string.IsNullOrWhiteSpace(createdMarket.ID))
                    await DeleteMarketIfExistsAsync(httpClient, createdMarket.ID);
            }
        }

        // test updating existing market
        [Test, Category("ApiScenario")]
        public async Task Put_UpdateExistingMarket_ReturnUpdatedMarket()
        {
            using HttpClient httpClient = new();

            MarketModel createdMarket = await CreateTestMarketAsync(httpClient);

            try
            {
                // update market data
                createdMarket.Name = "Updated Test Market";
                createdMarket.Description = "Updated market description";
                createdMarket.Phone = "38111111111";
                createdMarket.WebsiteUrl = "https://updated-test-market.example.com";

                // send PUT request to update market
                using HttpResponseMessage response = await httpClient.PutAsJsonAsync(
                    $"{MarketsURL}/{createdMarket.ID}", createdMarket);

                string responseString = await response.Content.ReadAsStringAsync();

                // check if market was updated successfully
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), responseString);

                // deserialize updated market from response
                MarketModel? updatedMarket = JsonConvert.DeserializeObject<MarketModel>(
                    responseString);

                Assert.That(updatedMarket, Is.Not.Null);

                DateTime createdAtUtc = updatedMarket.CreatedAt.ToUniversalTime();
                DateTime updatedAtUtc = updatedMarket.UpdatedAt.ToUniversalTime();

                Assert.Multiple(() =>
                {
                    Assert.That(updatedMarket!.ID, Is.EqualTo(createdMarket.ID));
                    Assert.That(updatedMarket.Name, Is.EqualTo("Updated Test Market"));
                    Assert.That(updatedMarket.Description, Is.EqualTo("Updated market description"));
                    Assert.That(updatedMarket.Phone, Is.EqualTo("38111111111"));
                    Assert.That(updatedMarket.WebsiteUrl, Is.EqualTo("https://updated-test-market.example.com"));

                    Assert.That(updatedMarket.CreatedAt, Is.Not.EqualTo(default(DateTime)));
                    Assert.That(updatedMarket.UpdatedAt, Is.Not.EqualTo(default(DateTime)));

                    Assert.That(updatedAtUtc, Is.GreaterThanOrEqualTo(createdAtUtc));
                });

                TestContext.Out.WriteLine(
                    $"result: updated market {updatedMarket!.Name} with ID {updatedMarket.ID}");
            }
            finally
            {
                // cleanup created market
                await DeleteMarketIfExistsAsync(httpClient, createdMarket.ID);
            }
        }

        // test updating not existing market
        [Test, Category("ApiScenario")]
        public async Task Put_NotExistingMarket_ReturnNotFound()
        {
            using HttpClient httpClient = new();

            string notExistingMarketID = $"NOT_EXISTING_{Guid.NewGuid():N}";

            MarketModel market = CreateTestMarket();
            market.ID = notExistingMarketID;

            // send PUT request with not existing market ID
            using HttpResponseMessage response = await httpClient.PutAsJsonAsync(
                $"{MarketsURL}/{notExistingMarketID}", market);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            TestContext.Out.WriteLine(
                $"result: not existing market ID {notExistingMarketID} returned NotFound on PUT");
        }

        // test deleting existing market
        [Test, Category("ApiScenario")]
        public async Task Delete_ExistingMarket_ReturnNoContent()
        {
            using HttpClient httpClient = new();

            MarketModel createdMarket = await CreateTestMarketAsync(httpClient);

            // send DELETE request to delete market
            using HttpResponseMessage deleteResponse = await httpClient.DeleteAsync(
                $"{MarketsURL}/{createdMarket.ID}");

            // check if market was deleted successfully
            Assert.That(deleteResponse.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));

            // check if deleted market is not available anymore
            using HttpResponseMessage getResponse = await httpClient.GetAsync(
                $"{MarketsURL}/{createdMarket.ID}");

            Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            TestContext.Out.WriteLine($"result: deleted market with ID {createdMarket.ID}");
        }

        // test deleting not existing market
        [Test, Category("ApiScenario")]
        public async Task Delete_NotExistingMarket_ReturnNotFound()
        {
            using HttpClient httpClient = new();

            string notExistingMarketID = $"NOT_EXISTING_{Guid.NewGuid():N}";

            // send DELETE request with not existing market ID
            using HttpResponseMessage response = await httpClient.DeleteAsync(
                $"{MarketsURL}/{notExistingMarketID}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            TestContext.Out.WriteLine(
                $"result: not existing market ID {notExistingMarketID} returned NotFound on DELETE");
        }

        // create test market model
        private static MarketModel CreateTestMarket()
        {
            string uniqueMarketName = $"Test Market {Guid.NewGuid():N}";

            AddressModel address = new("Ukraine", "Kharkiv", "Test Street", "10", "00-001");

            return new MarketModel(string.Empty, uniqueMarketName, "Test market description", 4.5, 1,
                string.Empty, address, "38000000000", $"{Guid.NewGuid():N}@market.example.com",
                "https://test-market.example.com", MarketStatus.Active, string.Empty, [],
                DateTime.Now, DateTime.Now, false
            );
        }

        // create test market through ServerAPI
        private static async Task<MarketModel> CreateTestMarketAsync(HttpClient httpClient)
        {
            MarketModel newMarket = CreateTestMarket();

            using HttpResponseMessage response = await httpClient.PostAsJsonAsync(
                MarketsURL, newMarket);

            string responseString = await response.Content.ReadAsStringAsync();

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), responseString);

            MarketModel? createdMarket = JsonConvert.DeserializeObject<MarketModel>(
                responseString);

            Assert.That(createdMarket, Is.Not.Null);
            Assert.That(createdMarket!.ID, Is.Not.Null.And.Not.Empty);

            return createdMarket;
        }

        // delete market if it exists
        private static async Task DeleteMarketIfExistsAsync(HttpClient httpClient, string marketID)
        {
            if (string.IsNullOrWhiteSpace(marketID))
                return;

            using HttpResponseMessage response = await httpClient.DeleteAsync(
                $"{MarketsURL}/{marketID}");

            TestContext.Out.WriteLine(
                $"cleanup: delete market {marketID} returned {response.StatusCode}");
        }
    }
}
