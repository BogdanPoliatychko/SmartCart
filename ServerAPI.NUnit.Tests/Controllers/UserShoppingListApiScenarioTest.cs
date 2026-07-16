using Newtonsoft.Json;
using ServerAPI.Models;
using System.Net;
using System.Net.Http.Json;

namespace ServerAPI.NUnit.Tests.Controllers
{
    public class UserShoppingListApiScenarioTest
    {
        private const string UsersURL = "https://localhost:5001/api/users";
        private const string ProductsURL = "https://localhost:5001/api/products";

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

        // test adding product to user shopping list and clearing it
        [Test, Category("ApiScenario")]
        public async Task UserShoppingList_AddProductAndClearList_ReturnUpdatedUser()
        {
            using HttpClient httpClient = new();

            ProductModel product = await GetFirstExistingProductAsync(httpClient);

            UserModel createdUser = await CreateTestUserAsync(httpClient);

            createdUser.ShoppingListItems.Add(new ShoppingListItemModel(product.ID, 2));

            // update user with added shopping list item
            UserModel updatedUser = await UpdateUserAsync(
                httpClient, createdUser.ID, createdUser);

            // check if shopping list item was added correctly
            Assert.Multiple(() =>
            {
                Assert.That(updatedUser.ShoppingListItems, Is.Not.Null);
                Assert.That(updatedUser.ShoppingListItems, Has.Count.EqualTo(1));
                Assert.That(updatedUser.ShoppingListItems[0].ProductID, Is.EqualTo(product.ID));
                Assert.That(updatedUser.ShoppingListItems[0].Quantity, Is.EqualTo(2));
            });

            updatedUser.ClearShoppingList();

            // update user with cleared shopping list
            UserModel clearedUser = await UpdateUserAsync(
                httpClient, updatedUser.ID, updatedUser);

            Assert.That(clearedUser.ShoppingListItems, Is.Empty);

            TestContext.Out.WriteLine(
                $"result: shopping list item was added and cleared for user {createdUser.Email}");
        }

        // create test user through ServerAPI
        private async Task<UserModel> CreateTestUserAsync(HttpClient httpClient)
        {
            // generate unique email for test user
            string uniqueEmail = $"api_test_{Guid.NewGuid():N}@example.com";

            UserModel newUser = new(Roles.User, "ApiTest", "User", uniqueEmail, "Test12345#",
                new DateTime(1995, 1, 1), new AddressModel(), "48000000000", string.Empty, []);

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

            List<ProductModel>? products = JsonConvert.DeserializeObject<List<ProductModel>>(
                responseString);

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Is.Not.Empty);

            // return first existing product
            return products!.First();
        }
    }
}
