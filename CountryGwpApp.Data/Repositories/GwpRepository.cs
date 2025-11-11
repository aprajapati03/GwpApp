using CountryGwpApp.Data.Abstractions;
using CountryGwpApp.Data.DTOs;
using CsvHelper;
using CsvHelper.Configuration;
using System.Collections.Concurrent;
using System.Globalization;

namespace CountryGwpApp.Data.Repositories
{
    public class GwpRepository: IGwpRepository
    {
        private readonly ConcurrentDictionary<string, List<GwpData>> _dataCache = new();

        public GwpRepository()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Data", "gwpByCountry.csv");
            LoadCsvData(path);
        }

        private void LoadCsvData(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"CSV file not found at {filePath}");

            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null,
                BadDataFound = null
            };

            using var reader = new StreamReader(filePath);
            using var csv = new CsvReader(reader, config);

            var records = csv.GetRecords<dynamic>().ToList();

            foreach (var record in records)
            {
                var country = record.country?.ToString()?.Trim().ToLower();
                var variableId = record.variableId?.ToString()?.Trim();
                var variableName = record.variableName?.ToString()?.Trim();
                var lob = record.lineOfBusiness?.ToString()?.Trim().ToLower();

                if (string.IsNullOrWhiteSpace(country) || string.IsNullOrWhiteSpace(lob))
                    continue;

                var yearWiseGwpData = new Dictionary<int, double?>();
                for (int year = 2000; year <= 2015; year++)
                {
                    var columnName = "Y" + year;
                    var value = ((IDictionary<string, object>)record).ContainsKey(columnName)
                        ? ((IDictionary<string, object>)record)[columnName]?.ToString()
                        : null;

                    if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
                        yearWiseGwpData[year] = parsed;
                    else
                        yearWiseGwpData[year] = null;
                }

                var gwpRecord = new GwpData(country, variableId, variableName, lob, yearWiseGwpData);

                _dataCache.AddOrUpdate(
                    country,
                    new List<GwpData> { gwpRecord },
                    (Func<string, List<GwpData>, List<GwpData>>)((key, existing) =>
                    {
                        existing.Add(gwpRecord);
                        return existing;
                    }));
            }
        }

        public Task<IEnumerable<GwpData>> GetByCountryAndLobsAsync(string country, IEnumerable<string> lobs)
        {
            country = country?.Trim().ToLower() ?? string.Empty;
            var lobSet = new HashSet<string>((lobs ?? []).Select(l => l.Trim().ToLower()));

            if (_dataCache.TryGetValue(country, out var records))
            {
                var filtered = lobSet.Count == 0
                    ? records
                    : records.Where(r => lobSet.Contains(r.LineOfBusiness.Trim().ToLower())).ToList();
                return Task.FromResult(filtered.AsEnumerable());
            }

            return Task.FromResult(Enumerable.Empty<GwpData>());
        }
    }
}
