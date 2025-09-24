using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Models;

public class ShortUrl
{
	public int Id { get; set; }

	[Required]
	[StringLength(2048)]
	public string OriginalUrl { get; set; } = string.Empty;

	[Required]
	[StringLength(32)]
	public string Code { get; set; } = string.Empty;

	public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

	public DateTime? ExpiresAtUtc { get; set; }

	public int VisitCount { get; set; }

	public List<Visit> Visits { get; set; } = new();
}


