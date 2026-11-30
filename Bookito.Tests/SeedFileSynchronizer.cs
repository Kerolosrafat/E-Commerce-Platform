using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;

namespace Bookito.Tests;

public static class SeedFileSynchronizer
{
    private const string ConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=BookitoDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

    public static async Task SyncSeedFilesAsync()
    {
        var basePath = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "Bookito.DAL", "Seed"
        ));

        var dbMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        using (var conn = new SqlConnection(ConnectionString))
        {
            await conn.OpenAsync();
            using var cmd = new SqlCommand("SELECT productName, imageURL FROM Product", conn);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                string name = reader.GetString(0).Trim();
                string url = reader.GetString(1).Trim();
                dbMap[name] = url;
            }
        }

        string[] files = [
            Path.Combine(basePath, "BookCatalogSeedData.cs"),
            Path.Combine(basePath, "BookCatalogSeedData.Part2.cs"),
            Path.Combine(basePath, "BookCatalogSeedData.Part3.cs")
        ];

        foreach (var file in files)
        {
            string content = await File.ReadAllTextAsync(file);
            foreach (var kvp in dbMap)
            {
                string title = kvp.Key;
                string newUrl = kvp.Value;

                // Match CreateBook("Title", ... "/images/books/...")
                // Replace the imageURL string in that CreateBook call
                string escTitle = Regex.Escape(title);
                string pattern = @"(CreateBook\s*\(\s*""" + escTitle + @"""[\s\S]*?)""/images/books/[^""]+""";
                if (Regex.IsMatch(content, pattern))
                {
                    content = Regex.Replace(content, pattern, $"$1\"{newUrl}\"");
                }
            }
            await File.WriteAllTextAsync(file, content);
        }
    }
}
