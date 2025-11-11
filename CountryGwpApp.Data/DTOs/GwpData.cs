namespace CountryGwpApp.Data.DTOs
{
    public record GwpData(string Country, string VariableId, string VariableName, string LineOfBusiness, Dictionary<int, double?> YearValues);
}
