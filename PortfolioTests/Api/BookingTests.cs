using System.Net;
using PortfolioTests.Clients;

namespace PortfolioTests.Api;

/// <summary>API tests for the restful-booker /booking endpoints.</summary>
[Category("api")]
public class BookingTests
{
    private readonly List<int> _createdBookings = [];
    private BookerClient _booker = null!;
    private string _token = null!;

    [OneTimeSetUp]
    public async Task CreateClientAndTokenAsync()
    {
        _booker = new BookerClient(TestSettings.ApiBaseUrl);
        var response = await _booker.CreateTokenAsync(TestSettings.BookerUsername, TestSettings.BookerPassword);
        _token = response.Data?.Token
            ?? throw new InvalidOperationException(
                $"Could not get an auth token: {(int)response.StatusCode} {response.Content}");
    }

    /// <summary>Deletes the bookings the test created, so the shared demo API stays clean.</summary>
    [TearDown]
    public async Task DeleteCreatedBookingsAsync()
    {
        foreach (var bookingId in _createdBookings)
        {
            await _booker.DeleteBookingAsync(bookingId, _token);
        }

        _createdBookings.Clear();
    }

    [OneTimeTearDown]
    public void DisposeClient() => _booker.Dispose();

    [Test]
    public async Task HealthCheck()
    {
        var response = await _booker.PingAsync();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
    }

    [TestCaseSource(nameof(Bookings))]
    public async Task CreatedBookingCanBeReadBack(Booking booking)
    {
        var createResponse = await _booker.CreateBookingAsync(booking);
        Assert.That(createResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(createResponse.Data, Is.Not.Null);
        var created = createResponse.Data!;
        _createdBookings.Add(created.BookingId);
        Assert.That(created.Booking, Is.EqualTo(booking));

        var getResponse = await _booker.GetBookingAsync(created.BookingId);
        Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(getResponse.Data, Is.EqualTo(booking));
    }

    [Test]
    public async Task DeleteWithoutTokenIsRejected()
    {
        var createResponse = await _booker.CreateBookingAsync(BookingData.Valid());
        Assert.That(createResponse.Data, Is.Not.Null);
        var bookingId = createResponse.Data!.BookingId;
        _createdBookings.Add(bookingId);

        var response = await _booker.DeleteBookingAsync(bookingId);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
    }

    private static IEnumerable<TestCaseData> Bookings()
    {
        var valid = BookingData.Valid();
        yield return new TestCaseData(valid)
            .SetArgDisplayNames("default-booking");
        yield return new TestCaseData(valid with { TotalPrice = 0, DepositPaid = false })
            .SetArgDisplayNames("zero-price-no-deposit");
        yield return new TestCaseData(valid with { AdditionalNeeds = "Late checkout" })
            .SetArgDisplayNames("other-needs");
    }
}
