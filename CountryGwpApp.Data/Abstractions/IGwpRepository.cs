using CountryGwpApp.Data.DTOs;

namespace CountryGwpApp.Data.Abstractions
{
    public interface IGwpRepository
    {
        Task<IEnumerable<GwpData>> GetByCountryAndLobsAsync(string country, IEnumerable<string> lobs);
    }
}
