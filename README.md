# Country GWP API

Self-hosted Web API (ASP.NET Core, Kestrel) that computes average GWP for selected lines of business (LOBs) for a given country over 2008–2015.

## Get Started
1. Restore dependencies:
   - `dotnet restore`
2. Build solution:
   - `dotnet build -c Release`
3. Run the API:
   - From `CountryGwpApp` folder: `dotnet run`

The server listens on: `http://localhost:9091`

Swagger UI:
- http://localhost:9091/swagger/index.html

## Endpoint
POST `/server/api/gwp/avg`

Request body:
```json
{
  "country": "ae",
  "lob": ["property", "transport"]
}
```

Response body:
```json
{
  "transport": 446001906.1,
  "liability": 634545022.9
}
```
