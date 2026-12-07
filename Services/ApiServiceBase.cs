using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace DriveNow.Services;

public abstract class ApiServiceBase(HttpClient httpClient)
{
    protected HttpClient HttpClient { get; } = httpClient;

    protected async Task<T?> SendAsync<T>(
        HttpRequestMessage request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await HttpClient.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return response.Content.Headers.ContentLength == 0
                    ? default
                    : await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
            }

            var detail = await ReadErrorAsync(response, cancellationToken);
            var message = response.StatusCode switch
            {
                HttpStatusCode.Conflict => detail ?? "That operation conflicts with existing rental data.",
                HttpStatusCode.BadRequest => detail ?? "Some of the submitted details are invalid.",
                HttpStatusCode.NotFound => "The requested record could not be found.",
                _ => $"The DriveNow API returned {(int)response.StatusCode} ({response.ReasonPhrase})."
            };

            throw new ApiException(message);
        }
        catch (HttpRequestException)
        {
            throw new ApiException(
                "The rental service is unavailable. Check your connection and try again.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ApiException("The rental service took too long to respond. Please try again.");
        }
    }

    private static async Task<string?> ReadErrorAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(content))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(content);
            if (document.RootElement.TryGetProperty("message", out var message))
            {
                return message.GetString();
            }

            if (document.RootElement.TryGetProperty("title", out var title))
            {
                var titleText = title.GetString();

                if (document.RootElement.TryGetProperty("errors", out var errors)
                    && errors.ValueKind == JsonValueKind.Object)
                {
                    var validationErrors = errors.EnumerateObject()
                        .SelectMany(error => error.Value.EnumerateArray()
                            .Select(detail => $"{error.Name}: {detail.GetString()}"))
                        .ToList();

                    if (validationErrors.Count > 0)
                    {
                        return string.Join("; ", validationErrors);
                    }
                }

                return titleText;
            }
        }
        catch (JsonException)
        {
        }

        return content.Length <= 200 ? content : null;
    }
}
