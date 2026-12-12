using StorySpoiler2026.DTO;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;
using System.Text.Json;

namespace StorySpoiler
{
    public class Tests
    {
        private const string BaseUrl = "http://144.91.123.158:100";
        private const string Username = "vesela_story";
        private const string Password = "vesela_spoiler";

        private static RestClient? client = null;
        private static string? storySpoilerId = null;

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            using var authenticationClient = new RestClient(BaseUrl);
            var request = new RestRequest("/api/User/Authentication", Method.Post);
            request.AddJsonBody(new
            {
                username = Username,
                password = Password
            });
            RestResponse response = await authenticationClient.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Authentication failed");
            Assert.That(response.Content, Is.Not.Null.And.Not.Empty, "Authentication response data is null or empty");

            using JsonDocument document = JsonDocument.Parse(response.Content);
            string token = document.RootElement.GetProperty("accessToken").GetString();

            Assert.That(token, Is.Not.Null.And.Not.Empty, "Access token is null or empty");


            client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(token)
            });
        }
        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
        }


        [Test, Order(1)]
        public async Task CreateStorySpoiler_ShouldSucced()
        {
            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(new StorySpoilerDTO
            {
                Title = "Test story spoiler",
                Description = "Story spoiler created by an automated test.",
                ImageUrl = ""
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            //status code is Created (201)
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), response.Content);

            //StoryId is returned in the response
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data.StoryId, Is.Not.Null.And.Not.Empty);

            //response message indicates the story was "Successfully created!"
            Assert.That(response.Data.Msg, Is.EqualTo("Successfully created!"));

            storySpoilerId = response.Data.StoryId;
        }

        [Test, Order(2)]
        public async Task EditLastCreatedStorySpoiler_ShouldSucceed()
        {
            var request = new RestRequest($"/api/Story/Edit/{storySpoilerId}", Method.Put);
            //request.AddQueryParameter("storyId", storySpoilerId);
            request.AddJsonBody(new StorySpoilerDTO
            {
                Title = "Edited test story spoiler",
                Description = "Story spoiler edited by an automated test.",
                ImageUrl = ""
            });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            //status code is OK (200
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            //response message indicates the story spoiler was "Successfully edited!
            Assert.That(response.Data!.Msg, Is.EqualTo("Successfully edited"));
        }
        
        [Test, Order(3)]
        public async Task GetAllStorySpoilers_ShouldReturnNonEmptyArray()
        {
            var request = new RestRequest("/api/Story/All", Method.Get);

            RestResponse response = await client.ExecuteAsync(request);

            //response status code is OK (200)
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            //response is not empty
            Assert.That(response.Content, Is.Not.Null.And.Not.Empty);

            using JsonDocument document = JsonDocument.Parse(response.Content!);
            JsonElement storySpoilers = document.RootElement;

            //response is non-empty array
            Assert.That(storySpoilers.ValueKind, Is.EqualTo(JsonValueKind.Array));
            Assert.That(storySpoilers.GetArrayLength(), Is.GreaterThan(0));
        }
        
        [Test, Order(4)]
        public async Task DeleteEditedStorySpoiler_ShouldSucceed()
        {
            var request = new RestRequest($"/api/Story/Delete/{storySpoilerId}", Method.Delete);

            RestResponse response = await client.ExecuteAsync(request);

            //response status code is OK (200)
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            //response message is "Deleted successfully!"
            Assert.That(response.Content, Does.Contain("Deleted successfully!"));
        }

        [Test, Order(5)]
        public async Task CreateStorySpoiler_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(new StorySpoilerDTO
            {
                Title = "",
                Description = "",
                ImageUrl = ""
            });

            RestResponse response = await client.ExecuteAsync(request);
            //response status code is BadRequest (400)
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
        }

        [Test, Order(6)]
        public async Task EditNonExistingStorySpoiler_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Story/Edit/112233", Method.Put);

            request.AddJsonBody(new StorySpoilerDTO
            {
                Title = "Edited non-existing story spoiler",
                Description = "This story spoiler does not exist.",
                ImageUrl = ""
            });

            RestResponse response = await client.ExecuteAsync(request);

            //the response status code is NotFound (404)
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound), response.Content);
            //the response message indicates "No spoilers"
            Assert.That(response.Content, Does.Contain("No spoilers..."));
        }

        [Test, Order(7)]
        public async Task DeleteNonExistingStorySpoiler_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Story/Delete/112233", Method.Delete);

            RestResponse response = await client.ExecuteAsync(request);
            //the response status code is BadRequest (400)
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
            //the response message indicates "Unable to delete this story spoiler"
            Assert.That(response.Content, Does.Contain("Unable to delete this story spoiler"));
        }

    }
}
