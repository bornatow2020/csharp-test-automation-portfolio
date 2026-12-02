using RestSharp;

namespace PortfolioTests.Clients;

/// <summary>
/// Thin client for the restful-booker REST API.
/// API documentation: https://restful-booker.herokuapp.com/apidoc/index.html
/// The client only sends requests and returns the responses, so that the tests
/// themselves decide what to assert.
/// </summary>
public sealed class BookerClient : IDisposable
{
    private readonly RestClient _client;

    public BookerClient(string baseUrl, TimeSpan? timeout = null)
    {
        var options = new RestClientOptions(baseUrl.TrimEnd('/'))
        {
            Timeout = timeout ?? TimeSpan.FromSeconds(15),
        };
        _client = new RestClient(options);
        _client.AddDefaultHeader("Accept", "application/json");
    }

    public Task<RestResponse> PingAsync() =>
        _client.ExecuteAsync(new RestRequest("ping"));

    public Task<RestResponse<AuthToken>> CreateTokenAsync(string username, string password) =>
        _client.ExecuteAsync<AuthToken>(
            new RestRequest("auth", Method.Post).AddJsonBody(new { username, password }));

    public Task<RestResponse<CreatedBooking>> CreateBookingAsync(Booking booking) =>
        _client.ExecuteAsync<CreatedBooking>(
            new RestRequest("booking", Method.Post).AddJsonBody(booking));

    public Task<RestResponse<Booking>> GetBookingAsync(int bookingId) =>
        _client.ExecuteAsync<Booking>(new RestRequest($"booking/{bookingId}"));

    public Task<RestResponse> DeleteBookingAsync(int bookingId, string? token = null)
    {
        var request = new RestRequest($"booking/{bookingId}", Method.Delete);
        if (token is not null)
        {
            // restful-booker expects the token as a cookie.
            request.AddCookie("token", token);
        }

        return _client.ExecuteAsync(request);
    }

    public void Dispose() => _client.Dispose();
}
