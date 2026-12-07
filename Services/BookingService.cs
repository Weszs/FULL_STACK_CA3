using System.Net.Http.Json;
using DriveNow.Models;

namespace DriveNow.Services;

public sealed class BookingService(HttpClient httpClient) : ApiServiceBase(httpClient)
{
    public async Task<List<Booking>> GetBookingsAsync(
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "");
        var dtos = await SendAsync<List<BookingApiDto>>(request, cancellationToken) ?? [];
        return dtos.Select(dto => new Booking
        {
            Id = dto.Id,
            CarId = dto.CarId,
            LocationId = dto.LocationId,
            CustomerName = dto.CustomerName,
            StartDate = dto.PickupDate,
            EndDate = dto.ReturnDate
        }).ToList();
    }

    public async Task<Booking?> GetBookingAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, id.ToString());
        var dto = await SendAsync<BookingApiDto>(request, cancellationToken);
        return dto is null
            ? null
            : new Booking
            {
                Id = dto.Id,
                CarId = dto.CarId,
                LocationId = dto.LocationId,
                CustomerName = dto.CustomerName,
                StartDate = dto.PickupDate,
                EndDate = dto.ReturnDate
            };
    }

    public async Task<Booking> AddBookingAsync(
        Booking booking,
        CancellationToken cancellationToken = default)
    {
        var dto = new BookingApiDto
        {
            CarId = booking.CarId,
            LocationId = booking.LocationId,
            CustomerName = booking.CustomerName,
            PickupDate = booking.StartDate,
            ReturnDate = booking.EndDate
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "")
        {
            Content = JsonContent.Create(dto)
        };

        var created = await SendAsync<BookingApiDto>(request, cancellationToken)
            ?? throw new ApiException("The booking was saved but the API returned no record.");

        return new Booking
        {
            Id = created.Id,
            CarId = created.CarId,
            LocationId = created.LocationId,
            CustomerName = created.CustomerName,
            StartDate = created.PickupDate,
            EndDate = created.ReturnDate
        };
    }

    public async Task DeleteBookingAsync(int id, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, id.ToString());
        await SendAsync<object>(request, cancellationToken);
    }

    private sealed class BookingApiDto
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public int LocationId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public DateTime PickupDate { get; set; }
        public DateTime ReturnDate { get; set; }
    }
}
