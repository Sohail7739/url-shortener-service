using Microsoft.EntityFrameworkCore;
using UrlShortener.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddRazorPages();
builder.Services.AddScoped<UrlShortener.Services.IShortCodeGenerator, UrlShortener.Services.ShortCodeGenerator>();

// EF Core DbContext
builder.Services.AddDbContext<UrlShortener.Data.AppDbContext>(options =>
{
	var config = builder.Configuration;
	var provider = config.GetValue<string>("DatabaseProvider") ?? "Sqlite";
	if (string.Equals(provider, "Postgres", StringComparison.OrdinalIgnoreCase))
	{
		options.UseNpgsql(config.GetConnectionString("Postgres"));
	}
	else
	{
		options.UseSqlite(config.GetConnectionString("Sqlite"));
	}
});

// DbContext registration will be added after model and context exist

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// API endpoints
app.MapPost("/api/shorten", async (UrlShortener.Data.AppDbContext db, UrlShortener.Services.IShortCodeGenerator codeGen, IConfiguration cfg, UrlRequest req) =>
{
	if (string.IsNullOrWhiteSpace(req.Url)) return Results.BadRequest("Url is required");
	int len = cfg.GetValue<int>("Shortener:CodeLength", 7);
	string code;
	do { code = codeGen.Generate(len); } while (await db.ShortUrls.AnyAsync(s => s.Code == code));
	var entity = new UrlShortener.Models.ShortUrl
	{
		OriginalUrl = req.Url,
		Code = code,
		ExpiresAtUtc = req.ExpiresAtUtc
	};
	db.ShortUrls.Add(entity);
	await db.SaveChangesAsync();
	string baseUrl = cfg.GetValue<string>("Shortener:BaseUrl") ?? string.Empty;
	var full = string.IsNullOrWhiteSpace(baseUrl) ? "/" + code : baseUrl.TrimEnd('/') + "/" + code;
	return Results.Ok(new { code, shortUrl = full });
})
.WithName("ShortenUrl");

app.MapGet("/api/urls", async (UrlShortener.Data.AppDbContext db) =>
{
	var items = await db.ShortUrls.OrderByDescending(s => s.Id).Take(100).ToListAsync();
	return Results.Ok(items);
})
.WithName("ListUrls");

// Redirect endpoint
app.MapGet("/{{code:regex(^[[a-zA-Z0-9]]{{5,32}}$)}}", async (string code, UrlShortener.Data.AppDbContext db, HttpContext http) =>
{
	var entity = await db.ShortUrls.Include(s => s.Visits).FirstOrDefaultAsync(s => s.Code == code);
	if (entity is null) return Results.NotFound();
	if (entity.ExpiresAtUtc.HasValue && entity.ExpiresAtUtc.Value <= DateTime.UtcNow) return Results.NotFound();
	entity.VisitCount += 1;
	db.Visits.Add(new UrlShortener.Models.Visit
	{
		ShortUrlId = entity.Id,
		UserAgent = http.Request.Headers.UserAgent.ToString(),
		Referer = http.Request.Headers.Referer.ToString(),
		IpAddress = http.Connection.RemoteIpAddress?.ToString()
	});
	await db.SaveChangesAsync();
	return Results.Redirect(entity.OriginalUrl);
});

app.MapRazorPages();

app.Run();

app.Run();
