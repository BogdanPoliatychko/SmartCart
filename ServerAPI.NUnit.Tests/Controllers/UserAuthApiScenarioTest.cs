using Newtonsoft.Json;
using ServerAPI.Models;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace ServerAPI.NUnit.Tests.Controllers
{
    public class UserAuthApiScenarioTest
    {
        private const string UsersURL = "https://localhost:5001/api/users";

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

        // test login with correct password
        [Test, Category("ApiScenario")]
        public async Task Login_WithCorrectPassword_ReturnUser()
        {
            using HttpClient httpClient = new();

            string password = "Test12345#";

            UserModel createdUser = await CreateTestUserAsync(httpClient, password);

            // create auth token from user email and password
            string authToken = CreateAuthToken(createdUser.Email, password);

            // send GET request to login user
            using HttpResponseMessage response = await httpClient.GetAsync(
                $"{UsersURL}/login-by-token?authToken={Uri.EscapeDataString(authToken)}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();

            // deserialize logged user from response
            UserModel? loggedUser = JsonConvert.DeserializeObject<UserModel>(responseString);

            Assert.That(loggedUser, Is.Not.Null);

            // check if logged user data is correct
            Assert.Multiple(() =>
            {
                Assert.That(loggedUser!.ID, Is.EqualTo(createdUser.ID));
                Assert.That(loggedUser.Email, Is.EqualTo(createdUser.Email));
                Assert.That(loggedUser.FirstName, Is.EqualTo(createdUser.FirstName));
                Assert.That(loggedUser.LastName, Is.EqualTo(createdUser.LastName));
            });

            TestContext.Out.WriteLine($"result: user {loggedUser!.Email} logged in successfully");
        }

        // test login with wrong password
        [Test, Category("ApiScenario")]
        public async Task Login_WithWrongPassword_ReturnUnauthorized()
        {
            using HttpClient httpClient = new();

            string correctPassword = "Test12345#";
            string wrongPassword = "Wrong12345#";

            UserModel createdUser = await CreateTestUserAsync(httpClient, correctPassword);

            // create auth token with wrong password
            string authToken = CreateAuthToken(createdUser.Email, wrongPassword);

            // send GET request to login user
            using HttpResponseMessage response = await httpClient.GetAsync(
                $"{UsersURL}/login-by-token?authToken={Uri.EscapeDataString(authToken)}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));

            TestContext.Out.WriteLine(
                $"result: login with wrong password for {createdUser.Email} returned Unauthorized");
        }

        // test login with invalid auth token
        [Test, Category("ApiScenario")]
        public async Task Login_WithInvalidAuthToken_ReturnBadRequest()
        {
            using HttpClient httpClient = new();

            string invalidAuthToken = "invalid_token";

            // send GET request with invalid auth token
            using HttpResponseMessage response = await httpClient.GetAsync(
                $"{UsersURL}/login-by-token?authToken={Uri.EscapeDataString(invalidAuthToken)}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            TestContext.Out.WriteLine("result: invalid auth token returned BadRequest");
        }

        // test login with not existing email
        [Test, Category("ApiScenario")]
        public async Task Login_WithNotExistingEmail_ReturnBadRequest()
        {
            using HttpClient httpClient = new();

            string notExistingEmail = $"not_existing_{Guid.NewGuid():N}@example.com";
            string password = "Test12345#";

            // create auth token with not existing email
            string authToken = CreateAuthToken(notExistingEmail, password);

            // send GET request to login user
            using HttpResponseMessage response = await httpClient.GetAsync(
                $"{UsersURL}/login-by-token?authToken={Uri.EscapeDataString(authToken)}");

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            TestContext.Out.WriteLine(
                $"result: login with not existing email {notExistingEmail} returned BadRequest");
        }

        // create test user through ServerAPI
        private async Task<UserModel> CreateTestUserAsync(HttpClient httpClient, string password)
        {
            // generate unique email for test user
            string uniqueEmail = $"api_auth_test_{Guid.NewGuid():N}@example.com";

            UserModel newUser = new(Roles.User, "ApiTest", "User", uniqueEmail, password,
                new DateTime(1995, 1, 1), new AddressModel(), "48000000000", string.Empty, []);

            // send POST request to create user
            using HttpResponseMessage response = await httpClient.PostAsJsonAsync(UsersURL, newUser);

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

        // create base64 auth token from email and password
        private static string CreateAuthToken(string email, string password)
        {
            // create raw token value
            string rawToken = $"{email} {password}";

            // encode raw token to base64
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(rawToken));
        }
    }
}
