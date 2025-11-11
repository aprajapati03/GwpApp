using CountryGwpApp.Services.Abstractions;
using CountryGwpApp.Data.Abstractions;
using Microsoft.Extensions.Caching.Memory;

namespace CountryGwpApp.Services.Services
{
    public class GwpService(IGwpRepository repository, IMemoryCache cache) : IGwpService
    {
        private const int startYear = 2008;
        private const int endYear = 2015;

        public async Task<IDictionary<string, double>> GetAverageGwpAsync(string country, 
            IEnumerable<string> lobs)
        {
            country = country.Trim().ToLower();
            var lobList = lobs.Select(l => l?.Trim().ToLower()).Where(l => !string.IsNullOrWhiteSpace(l)).Distinct();

            var cacheKey = $"avg:{country}:{string.Join(',', lobList)}:{startYear}-{endYear}";
            if (cache.TryGetValue(cacheKey, out IDictionary<string, double> cached))
                return cached;

            var data = await repository.GetByCountryAndLobsAsync(country, lobList);

            var yearRange = Enumerable.Range(startYear, endYear - startYear + 1).ToArray();
            var result = new Dictionary<string, double>();

            foreach (var lob in lobList)
            {
                var rows = data.Where(d => string.Equals(d.LineOfBusiness, lob, StringComparison.OrdinalIgnoreCase));
                var values = new List<double>();

                foreach (var row in rows)
                {
                    foreach (var y in yearRange)
                    {
                        if (row.YearValues.TryGetValue(y, out var v) && v.HasValue)
                            values.Add(v.Value);
                    }
                }

                if (values.Count > 0)
                    result[lob] = values.Average();
            }

            cache.Set(cacheKey, result, TimeSpan.FromMinutes(10));
            return result;
        }
    }
}
