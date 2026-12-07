using System.Net.Http.Json;
using DriveNow.Models;

namespace DriveNow.Services;

public sealed class CarService(HttpClient httpClient) : ApiServiceBase(httpClient)
{
    public async Task<List<Car>> GetCarsAsync(CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "");
        return await SendAsync<List<Car>>(request, cancellationToken) ?? [];
    }

    public async Task<Car?> GetCarAsync(int id, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, id.ToString());
        return await SendAsync<Car>(request, cancellationToken);
    }

    public async Task<Car> AddCarAsync(Car car, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "")
        {
            Content = JsonContent.Create(car)
        };

        return await SendAsync<Car>(request, cancellationToken)
            ?? throw new ApiException("The car was saved but the API returned no record.");
    }

    public async Task<Car> UpdateCarAsync(Car car, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, car.Id.ToString())
        {
            Content = JsonContent.Create(car)
        };

        return await SendAsync<Car>(request, cancellationToken)
            ?? car;
    }

    public async Task DeleteCarAsync(int id, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, id.ToString());
        await SendAsync<object>(request, cancellationToken);
    }
}
