using Newtonsoft.Json;
using ServerAPI.Models;
using System.Net;
using System.Net.Http.Json;

namespace ServerAPI.NUnit.Tests.Controllers
{
    public class UserProfileApiScenarioTest
    {
        private const string UsersURL = "https://localhost:5001/api/users";
        private const string ProductsURL = "https://localhost:5001/api/products";
        private const string MarketsURL = "https://localhost:5001/api/markets";

        private readonly List<string> createdUserIDs = [];

        // delete test users after each test
        [TearDown]
        public async Task TearDown()
        {
            using HttpClient httpClient = new();

            foreach (string userID in createdUserIDs)
                await httpClient.DeleteAsync($"{UsersURL}/{userID}");

            createdUserIDs.Clear();
        }

        // test updating user profile with valid data
        [Test, Category("ApiScenario")]
        public async Task UpdateUserProfile_WithValidData_ReturnUpdatedUser()
        {
            using HttpClient httpClient = new();

            UserModel createdUser = await CreateTestUserAsync(httpClient);
            ProductModel existingProduct = await GetFirstExistingProductAsync(httpClient);
            MarketModel existingMarket = await GetMarketByIdAsync(httpClient, existingProduct.MarketID);

            // update user profile data
            createdUser.FirstName = "UpdatedName";
            createdUser.LastName = "UpdatedSurname";
            createdUser.Phone = "38111222333";
            createdUser.ProfilePicture = "updated_profile.jpg";
            createdUser.IsEmailConfirmed = true;

            // update user address
            createdUser.Address = new AddressModel()
            {
                Country = "Ukraine", City = "Kharkiv", Street = "Test Street", Building = "10",
                PostalCode = "00-001", Apartment = "5", Latitude = 52.2297, Longitude = 21.0122
            };

            // update user favorite and managed IDs
            createdUser.FavoriteProductIDs = [existingProduct.ID];
            createdUser.FavoriteMarketIDs = [existingMarket.ID];
            createdUser.ManagedMarketIDs = [existingMarket.ID];

            // update user through ServerAPI
            UserModel updatedUser = await UpdateUserAsync(httpClient, createdUser.ID, createdUser);

            // check if user profile data was updated correctly
            Assert.Multiple(() =>
            {
                Assert.That(updatedUser.FirstName, Is.EqualTo("UpdatedName"));
                Assert.That(updatedUser.LastName, Is.EqualTo("UpdatedSurname"));
                Assert.That(updatedUser.Phone, Is.EqualTo("38111222333"));
                Assert.That(updatedUser.ProfilePicture, Is.EqualTo("updated_profile.jpg"));
                Assert.That(updatedUser.IsEmailConfirmed, Is.True);

                Assert.That(updatedUser.Address, Is.Not.Null);
                Assert.That(updatedUser.Address!.Country, Is.EqualTo("Ukraine"));
                Assert.That(updatedUser.Address.City, Is.EqualTo("Kharkiv"));
                Assert.That(updatedUser.Address.Street, Is.EqualTo("Test Street"));
                Assert.That(updatedUser.Address.Building, Is.EqualTo("10"));
                Assert.That(updatedUser.Address.PostalCode, Is.EqualTo("00-001"));

                Assert.That(updatedUser.FavoriteProductIDs, Contains.Item(existingProduct.ID));
                Assert.That(updatedUser.FavoriteMarketIDs, Contains.Item(existingMarket.ID));
                Assert.That(updatedUser.ManagedMarketIDs, Contains.Item(existingMarket.ID));

                Assert.That(updatedUser.CreatedAt, Is.Not.EqualTo(default(DateTime)));
                Assert.That(updatedUser.UpdatedAt, Is.Not.EqualTo(default(DateTime)));
            });

            TestContext.Out.WriteLine($"result: user profile was updated for {updatedUser.Email}");
        }

        // test updating user shopping list with product item
        [Test, Category("ApiScenario")]
        public async Task UpdateUserShoppingList_WithProductItem_ReturnUpdatedUser()
        {
            using HttpClient httpClient = new();

            UserModel createdUser = await CreateTestUserAsync(httpClient);
            ProductModel existingProduct = await GetFirstExistingProductAsync(httpClient);

            // add product item to user shopping list
            createdUser.ShoppingListItems =
            [
                new ShoppingListItemModel(existingProduct.ID, 3)
                {
                    Note = "Test shopping list note",
                    IsChecked = false
                }
            ];

            // update user through ServerAPI
            UserModel updatedUser = await UpdateUserAsync(httpClient, createdUser.ID, createdUser);

            Assert.That(updatedUser.ShoppingListItems, Is.Not.Null);
            Assert.That(updatedUser.ShoppingListItems, Has.Count.EqualTo(1));

            // get saved shopping list item
            ShoppingListItemModel shoppingListItem = updatedUser.ShoppingListItems!.First();

            // check if shopping list item was saved correctly
            Assert.Multiple(() =>
            {
                Assert.That(shoppingListItem.ProductID, Is.EqualTo(existingProduct.ID));
                Assert.That(shoppingListItem.Quantity, Is.EqualTo(3));
                Assert.That(shoppingListItem.Note, Is.EqualTo("Test shopping list note"));
                Assert.That(shoppingListItem.IsChecked, Is.False);
                Assert.That(shoppingListItem.AddedAt, Is.Not.EqualTo(default(DateTime)));
                Assert.That(shoppingListItem.UpdatedAt, Is.Not.EqualTo(default(DateTime)));
            });

            TestContext.Out.WriteLine($"result: shopping list was updated for user {updatedUser.Email}");
        }

        // test saving user shopping list history from current shopping list item
        [Test, Category("ApiScenario")]
        public async Task SaveShoppingListHistoryFromShoppingList_WithShoppingListItem_ReturnUpdatedUser()
        {
            using HttpClient httpClient = new();

            UserModel createdUser = await CreateTestUserAsync(httpClient);
            ProductModel existingProduct = await GetFirstExistingProductAsync(httpClient);
            MarketModel existingMarket = await GetMarketByIdAsync(httpClient, existingProduct.MarketID);

            // add product item to current shopping list
            createdUser.ShoppingListItems =
            [
                new ShoppingListItemModel(existingProduct.ID, 2)
        {
            Note = "Test history shopping list item",
            IsChecked = false
        }
            ];

            // save current shopping list first
            UserModel shoppingListUpdatedUser = await UpdateUserAsync(
                httpClient, createdUser.ID, createdUser);

            Assert.That(shoppingListUpdatedUser.ShoppingListItems, Is.Not.Null);
            Assert.That(shoppingListUpdatedUser.ShoppingListItems, Has.Count.EqualTo(1));

            // save shopping list history through dedicated ServerAPI endpoint
            UserModel updatedUser = await SaveShoppingListHistoryAsync(
                httpClient, createdUser.ID);

            Assert.That(updatedUser.ShoppingListHistoryItems, Is.Not.Null);
            Assert.That(updatedUser.ShoppingListHistoryItems, Has.Count.EqualTo(1));

            // get saved shopping list history item
            ShoppingListHistoryItemModel savedHistoryItem =
                updatedUser.ShoppingListHistoryItems!.First();

            // check if shopping list history item was saved correctly
            Assert.Multiple(() =>
            {
                Assert.That(savedHistoryItem.UserID, Is.EqualTo(createdUser.ID));
                Assert.That(savedHistoryItem.ProductID, Is.EqualTo(existingProduct.ID));
                Assert.That(savedHistoryItem.ProductNameSnapshot, Is.EqualTo(existingProduct.Name));

                Assert.That(savedHistoryItem.MarketID, Is.EqualTo(existingProduct.MarketID));
                Assert.That(savedHistoryItem.MarketNameSnapshot, Is.EqualTo(existingMarket.Name));

                Assert.That(savedHistoryItem.Quantity, Is.EqualTo(2));
                Assert.That(savedHistoryItem.UnitPriceSnapshot, Is.EqualTo(existingProduct.GetActualPrice()));
                Assert.That(savedHistoryItem.TotalPriceSnapshot, Is.EqualTo(existingProduct.GetActualPrice() * 2));

                Assert.That(savedHistoryItem.SavedAt, Is.Not.EqualTo(default(DateTime)));
            });

            TestContext.Out.WriteLine(
                $"result: shopping list history was saved for user {updatedUser.Email}");
        }

        // save shopping list history through ServerAPI
        private static async Task<UserModel> SaveShoppingListHistoryAsync(HttpClient httpClient,
            string userID)
        {
            using HttpResponseMessage response = await httpClient.PostAsync(
                $"{UsersURL}/{userID}/save-shopping-list-history", null);

            string responseString = await response.Content.ReadAsStringAsync();

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), responseString);

            UserModel? updatedUser = JsonConvert.DeserializeObject<UserModel>(responseString);

            Assert.That(updatedUser, Is.Not.Null);
            Assert.That(updatedUser!.ID, Is.EqualTo(userID));

            return updatedUser;
        }

        // test updating user by not existing ID
        [Test, Category("ApiScenario")]
        public async Task UpdateUserByNotExistingId_ReturnNotFound()
        {
            using HttpClient httpClient = new();

            string notExistingUserID = $"NOT_EXISTING_{Guid.NewGuid():N}";

            // create user model for update request
            UserModel user = new(Roles.User, "NotExisting", "User", $"not_existing_{Guid.NewGuid():N}@example.com",
                "Test12345#", new DateTime(1995, 1, 1), new AddressModel(), "48000000000", string.Empty, []);

            // send PUT request with not existing user ID
            using HttpResponseMessage response = await httpClient.PutAsJsonAsync(
                $"{UsersURL}/{notExistingUserID}", user);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

            TestContext.Out.WriteLine(
                $"result: update not existing user ID {notExistingUserID} returned NotFound");
        }

        // create test user through ServerAPI
        private async Task<UserModel> CreateTestUserAsync(HttpClient httpClient)
        {
            // generate unique email for test user
            string uniqueEmail = $"api_profile_test_{Guid.NewGuid():N}@example.com";

            // create new test user model
            UserModel newUser = new(Roles.User, "ApiProfileTest", "User", uniqueEmail, "Test12345#",
                new DateTime(1995, 1, 1), new AddressModel(), "38000000000", string.Empty, []);

            // send POST request to create user
            using HttpResponseMessage response = await httpClient.PostAsJsonAsync(
                UsersURL, newUser);

            string responseString = await response.Content.ReadAsStringAsync();

            // check if user was created successfully
            Assert.That(
                response.StatusCode == HttpStatusCode.Created ||
                response.StatusCode == HttpStatusCode.OK,
                Is.True,
                $"Unexpected status code: {response.StatusCode}. Response: {responseString}");

            // deserialize created user from response
            UserModel? createdUser = JsonConvert.DeserializeObject<UserModel>(responseString);

            Assert.That(createdUser, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(createdUser!.ID, Is.Not.Null.And.Not.Empty);
                Assert.That(createdUser.Email, Is.EqualTo(uniqueEmail));
            });

            createdUserIDs.Add(createdUser.ID);

            return createdUser;
        }

        // update user through ServerAPI
        private static async Task<UserModel> UpdateUserAsync(HttpClient httpClient,
            string userID, UserModel user)
        {
            // send PUT request to update user
            using HttpResponseMessage response = await httpClient.PutAsJsonAsync(
                $"{UsersURL}/{userID}", user);

            string responseString = await response.Content.ReadAsStringAsync();

            // check if user was updated successfully
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), responseString);

            // deserialize updated user from response
            UserModel? updatedUser = JsonConvert.DeserializeObject<UserModel>(responseString);

            Assert.That(updatedUser, Is.Not.Null);
            Assert.That(updatedUser!.ID, Is.EqualTo(userID));

            return updatedUser;
        }

        // get first existing product from ServerAPI
        private static async Task<ProductModel> GetFirstExistingProductAsync(HttpClient httpClient)
        {
            // send GET request to products endpoint
            using HttpResponseMessage response = await httpClient.GetAsync(ProductsURL);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize products list from response
            List<ProductModel>? products = JsonConvert.DeserializeObject<List<ProductModel>>(
                responseString);

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Is.Not.Empty);

            // return first existing product
            return products!.First();
        }

        // get market by ID from ServerAPI
        private static async Task<MarketModel> GetMarketByIdAsync(HttpClient httpClient, string marketID)
        {
            // send GET request to market by ID endpoint
            using HttpResponseMessage response = await httpClient.GetAsync($"{MarketsURL}/{marketID}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize market from response
            MarketModel? market = JsonConvert.DeserializeObject<MarketModel>(responseString);

            Assert.That(market, Is.Not.Null);

            return market!;
        }
    }
}
