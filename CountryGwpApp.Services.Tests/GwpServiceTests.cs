using CountryGwpApp.Data.DTOs;
using CountryGwpApp.Data.Abstractions;
using CountryGwpApp.Services.Services;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using Xunit;

namespace CountryGwpApp.Services.Tests
{
    public class GwpServiceTests
    {
        private static MemoryCache CreateMemoryCache()
        {
            return new MemoryCache(new MemoryCacheOptions());
        }

        private static IEnumerable<GwpData> MakeData(string country, string lob, params (int year, double? value)[] points)
        {
            var dict = points.ToDictionary(p => p.year, p => p.value);
            yield return new GwpData(country.ToLower(), "gwp", "Direct Premiums", lob.ToLower(), dict);
        }

        [Fact]
        public async Task GetAverageGwpAsync_Computes_Average_Per_Lob()
        {
            // Arrange
            var country = "ae";
            var lobs = new[] { "property", "transport" };

            var data = MakeData(country, "property",
                (2008, 100), (2009, 200), (2010, 300));

            data = data.Concat(MakeData(country, "transport",
                (2008, 10), (2009, 20), (2010, 30)));

            var repo = new Mock<IGwpRepository>();
            repo.Setup(r => r.GetByCountryAndLobsAsync(country, It.IsAny<IEnumerable<string>>()))
                .ReturnsAsync(data);

            var cache = CreateMemoryCache();
            var svc = new GwpService(repo.Object, cache);

            // Act
            var result = await svc.GetAverageGwpAsync(country, lobs);

            // Assert
            Assert.Equal(200, result["property"], 5);
            Assert.Equal(20, result["transport"], 5);
        }

        [Fact]
        public async Task GetAverageGwpAsync_Uses_Cache_On_Subsequent_Calls()
        {
            // Arrange
            var country = "ae";
            var lobs = new[] { "property" };

            var data = MakeData(country, "property",
                (2008, 100), (2009, 200));

            var repo = new Mock<IGwpRepository>(MockBehavior.Strict);
            repo.Setup(r => r.GetByCountryAndLobsAsync(country, It.IsAny<IEnumerable<string>>()))
                .ReturnsAsync(data)
                .Verifiable();

            var cache = CreateMemoryCache();
            var svc = new GwpService(repo.Object, cache);

            // act
            var first = await svc.GetAverageGwpAsync(country, lobs);
            repo.Verify(r => r.GetByCountryAndLobsAsync(country, It.IsAny<IEnumerable<string>>()), Times.Once);

            var second = await svc.GetAverageGwpAsync(country, lobs);
            repo.Verify(r => r.GetByCountryAndLobsAsync(country, It.IsAny<IEnumerable<string>>()), Times.Once);

            Assert.Equal(first["property"], second["property"], 5);
        }
    }
}
