using Microsoft.EntityFrameworkCore;
using UrlShortener.Models;

namespace UrlShortener.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
	public DbSet<ShortUrl> ShortUrls => Set<ShortUrl>();
	public DbSet<Visit> Visits => Set<Visit>();
}


