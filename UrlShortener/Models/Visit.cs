namespace UrlShortener.Models;

public class Visit
{
	public int Id { get; set; }
	public int ShortUrlId { get; set; }
	public ShortUrl? ShortUrl { get; set; }
	public DateTime VisitedAtUtc { get; set; } = DateTime.UtcNow;
	public string? UserAgent { get; set; }
	public string? Referer { get; set; }
	public string? IpAddress { get; set; }
}


