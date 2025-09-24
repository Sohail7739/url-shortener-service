using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace UrlShortener.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
	public AppDbContext CreateDbContext(string[] args)
	{
		var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

		try
		{
			var baseDir = Directory.GetCurrentDirectory();
			var projectDirAppSettings = Path.Combine(baseDir, "appsettings.json");
			var solutionDirAppSettings = Path.Combine(baseDir, "UrlShortener", "appsettings.json");

			var configBuilder = new ConfigurationBuilder();
			if (File.Exists(projectDirAppSettings))
			{
				configBuilder.SetBasePath(baseDir).AddJsonFile("appsettings.json", optional: true);
			}
			else if (File.Exists(solutionDirAppSettings))
			{
				configBuilder.SetBasePath(Path.Combine(baseDir, "UrlShortener")).AddJsonFile("appsettings.json", optional: true);
			}
			configBuilder.AddEnvironmentVariables();

			var configuration = configBuilder.Build();
			var provider = configuration["DatabaseProvider"] ?? "Sqlite";
			if (string.Equals(provider, "Postgres", StringComparison.OrdinalIgnoreCase))
			{
				optionsBuilder.UseNpgsql(configuration.GetConnectionString("Postgres"));
			}
			else
			{
				optionsBuilder.UseSqlite(configuration.GetConnectionString("Sqlite") ?? "Data Source=shortener.db");
			}
		}
		catch
		{
			// Fallback for design-time: use local SQLite
			optionsBuilder.UseSqlite("Data Source=shortener.db");
		}

		return new AppDbContext(optionsBuilder.Options);
	}
}


