using System.Text.Json.Serialization;

namespace PortfolioTests.Clients;

/// <summary>
/// Request and response body of a booking. Records compare by value, so a booking
/// read back from the API can be compared with the one that was sent.
/// </summary>
public sealed record Booking(
    [property: JsonPropertyName("firstname")] string FirstName,
    [property: JsonPropertyName("lastname")] string LastName,
    [property: JsonPropertyName("totalprice")] int TotalPrice,
    [property: JsonPropertyName("depositpaid")] bool DepositPaid,
    [property: JsonPropertyName("bookingdates")] BookingDates BookingDates,
    [property: JsonPropertyName("additionalneeds")] string AdditionalNeeds);

public sealed record BookingDates(
    [property: JsonPropertyName("checkin")] string CheckIn,
    [property: JsonPropertyName("checkout")] string CheckOut);

/// <summary>Response body of POST /booking.</summary>
public sealed record CreatedBooking(
    [property: JsonPropertyName("bookingid")] int BookingId,
    [property: JsonPropertyName("booking")] Booking Booking);

/// <summary>Response body of POST /auth; the token is missing when the credentials are wrong.</summary>
public sealed record AuthToken(
    [property: JsonPropertyName("token")] string? Token);

/// <summary>Builder for booking request bodies.</summary>
public static class BookingData
{
    /// <summary>A valid booking; change any field with a <c>with</c> expression.</summary>
    public static Booking Valid() => new(
        FirstName: "Jan",
        LastName: "Novak",
        TotalPrice: 150,
        DepositPaid: true,
        BookingDates: new BookingDates(CheckIn: "2027-01-10", CheckOut: "2027-01-12"),
        AdditionalNeeds: "Breakfast");
}
