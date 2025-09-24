namespace UrlShortener.Models;

public record UrlRequest(string Url, DateTime? ExpiresAtUtc);


