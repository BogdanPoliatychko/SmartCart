using Newtonsoft.Json;
using ServerAPI.Models;
using System.Net;
using System.Net.Http.Json;

namespace ServerAPI.NUnit.Tests.Controllers
{
    public class UserControllerTest
    {
        public string URL = "https://localhost:5001/api/users"; // users API endpoint

        public List<UserModel>? users; // users list from response

        [SetUp]
        public void Setup()
        {
            // initialize users list before each test
            users = [];
        }

        [TearDown]
        public void TearDown()
        {
            // clean resources
        }

        // test getting all users
        [Test, Category("UserController")]
        public async Task Get_GetAllUsersToList_ReturnOK()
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
                    users = JsonConvert.DeserializeObject<List<UserModel>>(responseString) ?? [];
                }
            }

            // assert
            Assert.That(users, Is.Not.Empty);

            // log
            TestContext.Out.WriteLine($"result: {users?.Count} rows returned");
        }

        // test getting all users with valid user email data
        [Test, Category("UsersController")]
        public async Task Get_GetAllUsersToList_ReturnData()
        {
            // arrange
            using var httpClient = new HttpClient();

            // act
            using var response = await httpClient.GetAsync(URL);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            string responseString = await response.Content.ReadAsStringAsync();
            users = JsonConvert.DeserializeObject<List<UserModel>>(responseString) ?? [];

            // assert
            Assert.That(users, Is.Not.Null);
            Assert.That(users, Is.Not.Empty);

            UserModel? returnedUser = users!.FirstOrDefault(user =>
                !string.IsNullOrWhiteSpace(user.Email));

            Assert.That(returnedUser, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(returnedUser!.Email, Is.Not.Null.And.Not.Empty);
                Assert.That(returnedUser.Email, Does.Contain("@"));
            });

            // log
            TestContext.Out.WriteLine($"result: {returnedUser.Email} email returned");
        }

        // test adding new user
        [Test, Category("UsersController")]
        public async Task Post_AddNewUserToList_ReturnCreatedUser()
        {
            // arrange
            string uniqueEmail = $"controller_test_{Guid.NewGuid():N}@example.com";

            UserModel newUser = new(Roles.User, "TestFirstName", "TestLastName", uniqueEmail, "Test12345#", 
                new DateTime(1995, 1, 1), new AddressModel(), "3849528213", string.Empty, null);

            UserModel? createdUser = null;

            using HttpClient httpClient = new();

            try
            {
                // act
                using HttpResponseMessage response = await httpClient.PostAsJsonAsync(URL, newUser);

                string responseString = await response.Content.ReadAsStringAsync();

                // assert status
                Assert.That( response.StatusCode == HttpStatusCode.Created ||
                    response.StatusCode == HttpStatusCode.OK, Is.True,
                    $"Unexpected status code: {response.StatusCode}. Response: {responseString}");

                createdUser = JsonConvert.DeserializeObject<UserModel>(responseString);

                // assert created user
                Assert.That(createdUser, Is.Not.Null);
                Assert.Multiple(() =>
                {
                    Assert.That(createdUser!.ID, Is.Not.Null.And.Not.Empty);
                    Assert.That(createdUser.Email, Is.EqualTo(newUser.Email));
                    Assert.That(createdUser.FirstName, Is.EqualTo(newUser.FirstName));
                    Assert.That(createdUser.LastName, Is.EqualTo(newUser.LastName));
                });

                // log
                TestContext.Out.WriteLine(
                    $"result: test user with email {createdUser.Email} and ID {createdUser.ID}");
            }
            finally
            {
                // cleanup test user from MongoDB through API
                if (createdUser != null && !string.IsNullOrWhiteSpace(createdUser.ID))
                {
                    using HttpResponseMessage deleteResponse =
                        await httpClient.DeleteAsync($"{URL}/{createdUser.ID}");

                    TestContext.Out.WriteLine(
                        $"cleanup: delete test user status {deleteResponse.StatusCode}");
                }
            }
        }
    }
}
