namespace CountryGwpApp.Services.Abstractions
{
    public interface IGwpService
    {
        /// <summary>
        /// Returns average GWP per requested LOB for a country.
        /// </summary>
        Task<IDictionary<string, double>> GetAverageGwpAsync(string country, IEnumerable<string> lobs);
    }
}
