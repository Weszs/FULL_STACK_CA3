using DriveNow.Models;

namespace DriveNow.Services;

public sealed class LocationService(HttpClient httpClient) : ApiServiceBase(httpClient)
{
    public async Task<List<Location>> GetLocationsAsync(
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "");
        var locations = await SendAsync<List<LocationApiDto>>(request, cancellationToken) ?? [];

        return locations.Select(item => new Location
        {
            Id = item.Id,
            Name = item.BranchName,
            Address = string.Join(", ", new[] { item.City, item.County }
                .Where(value => !string.IsNullOrWhiteSpace(value))),
            Phone = item.Phone
        }).ToList();
    }

    public async Task<Location?> GetLocationAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, id.ToString());
        var item = await SendAsync<LocationApiDto>(request, cancellationToken);
        return item is null
            ? null
            : new Location
            {
                Id = item.Id,
                Name = item.BranchName,
                Address = string.Join(", ", new[] { item.City, item.County }
                    .Where(value => !string.IsNullOrWhiteSpace(value))),
                Phone = item.Phone
            };
    }

    private sealed class LocationApiDto
    {
        public int Id { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string County { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}
