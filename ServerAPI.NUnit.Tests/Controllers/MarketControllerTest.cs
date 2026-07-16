using Newtonsoft.Json;
using ServerAPI.Models;
using System.Net;

namespace ServerAPI.NUnit.Tests.Controllers
{
    public class MarketControllerTest
    {
        public string URL = "https://localhost:5001/api/markets"; // markets API endpoint

        public List<MarketModel>? markets; // markets list from response

        [SetUp]
        public void Setup()
        {
            // initialize markets list before each test
            markets = [];
        }

        [TearDown]
        public void TearDown()
        {
            // clean resources
        }

        // test getting all markets
        [Test, Category("MarketController")]
        public async Task Get_GetAllMarketsToList_ReturnOK()
        {
            // arrange

            // act
            using (var httpClient = new HttpClient())
            {
                using var response = await httpClient.GetAsync(URL);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    var responseString = await response.Content.ReadAsStringAsync();

                    _ = JsonSerializer.Create();
                    markets = JsonConvert.DeserializeObject<List<MarketModel>>(responseString) ?? [];
                }
            }

            // assert
            Assert.That(markets, Is.Not.Empty);

            // log
            TestContext.Out.WriteLine($"result: {markets?.Count} rows returned");
        }

        // test getting all markets with valid market data
        [Test, Category("MarketController")]
        public async Task Get_GetAllMarketsToList_ReturnData()
        {
            // arrange
            using var httpClient = new HttpClient();

            // act
            using var response = await httpClient.GetAsync(URL);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                string responseString = await response.Content.ReadAsStringAsync();

                markets = JsonConvert.DeserializeObject<List<MarketModel>>(responseString) ?? [];
            }

            MarketModel? returnedMarket = markets?.FirstOrDefault();

            Assert.Multiple(() =>
            {
                // assert
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(markets, Is.Not.Null);
                Assert.That(markets, Is.Not.Empty);

                Assert.That(returnedMarket, Is.Not.Null);
                Assert.That(returnedMarket!.ID, Is.Not.Null.And.Not.Empty);
                Assert.That(returnedMarket.Name, Is.Not.Null.And.Not.Empty);
            });

            // log
            TestContext.Out.WriteLine(
                $"result: market {returnedMarket?.Name} with ID {returnedMarket?.ID} returned");
        }
    }
}
