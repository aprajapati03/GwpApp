using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Xunit;

namespace CountryGwpApp.Api.Tests
{
    public class CountryGwpControllerTests : IClassFixture<ApiFactory>
    {
        private readonly HttpClient _client;

        public CountryGwpControllerTests(ApiFactory factory)
        {
            _client = factory.Client;
        }

        [Fact]
        public async Task Avg_Returns_200_With_Averages()
        {
            var payload = new
            {
                country = "ae",
                lob = new[] { "property", "transport" }
            };

            var resp = await _client.PostAsJsonAsync("/server/api/gwp/avg", payload);
            resp.StatusCode.Should().Be(HttpStatusCode.OK);

            var json = await resp.Content.ReadAsStringAsync();
            var dict = JsonSerializer.Deserialize<Dictionary<string, double>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            dict.Should().NotBeNull();
            dict.Should().ContainKey("property");
            dict.Should().ContainKey("transport");
        }

        [Fact]
        public async Task Avg_Returns_400_On_Invalid_Model()
        {
            var payload = new { country = "", lob = Array.Empty<string>() };

            var resp = await _client.PostAsJsonAsync("/server/api/gwp/avg", payload);
            resp.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
