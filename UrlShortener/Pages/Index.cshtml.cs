using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;
using UrlShortener.Models;
using UrlShortener.Services;

namespace UrlShortener.Pages;

public class IndexModel(AppDbContext db, IShortCodeGenerator codeGen, IConfiguration config) : PageModel
{
	[BindProperty]
	[Url]
	[Required]
	public string OriginalUrl { get; set; } = string.Empty;

	[BindProperty]
	public DateTime? ExpiresAtUtc { get; set; }

	public string? CreatedShortUrl { get; set; }

	public List<ShortUrl> Recent { get; set; } = new();

	public async Task OnGet()
	{
		Recent = await db.ShortUrls.OrderByDescending(s => s.Id).Take(10).ToListAsync();
	}

	public async Task<IActionResult> OnPost()
	{
		if (!ModelState.IsValid)
		{
			await OnGet();
			return Page();
		}

		int codeLength = config.GetValue<int>("Shortener:CodeLength", 7);
		string code;
		// Ensure uniqueness
		do
		{
			code = codeGen.Generate(codeLength);
		}
		while (await db.ShortUrls.AnyAsync(s => s.Code == code));

		var entity = new ShortUrl
		{
			OriginalUrl = OriginalUrl,
			Code = code,
			ExpiresAtUtc = ExpiresAtUtc
		};
		db.ShortUrls.Add(entity);
		await db.SaveChangesAsync();

		string baseUrl = config.GetValue<string>("Shortener:BaseUrl") ?? string.Empty;
		CreatedShortUrl = CombineUrl(baseUrl, code);

		await OnGet();
		return Page();
	}

	private static string CombineUrl(string baseUrl, string code)
	{
		if (string.IsNullOrWhiteSpace(baseUrl)) return "/" + code;
		return baseUrl.TrimEnd('/') + "/" + code;
	}
}


