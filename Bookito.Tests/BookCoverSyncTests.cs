using System.Net.Http;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;
using Bookito.DAL.Seed;
using Bookito.Domain.Entities;
using Xunit;

namespace Bookito.Tests;

public class BookCoverSyncTests
{
    private const string ConnectionString =
        "Server=(localdb)\\mssqllocaldb;Database=BookitoDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

    [Fact]
    public async Task GenerateAndSyncAllBookCovers()
    {
        var wwwrootBooksDir = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "Bookito.Web", "wwwroot", "images", "books"
        ));

        Directory.CreateDirectory(wwwrootBooksDir);

        using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("BookitoArchivalStore/1.0 (contact@bookito.com)");

        // 1. Fetch all products from SQL Server
        var dbProducts = new List<DbProductInfo>();
        using (var conn = new SqlConnection(ConnectionString))
        {
            await conn.OpenAsync();
            using var cmd = new SqlCommand(@"
                SELECT p.productID, p.productName, p.Author, p.ISBN, p.category_id, c.category_name, p.PublicationYear, p.imageURL
                FROM Product p
                LEFT JOIN Categories c ON p.category_id = c.category_ID
                ORDER BY p.productID", conn);

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                dbProducts.Add(new DbProductInfo
                {
                    Id = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Author = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Isbn = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    CategoryId = reader.GetInt32(4),
                    CategoryName = reader.IsDBNull(5) ? "Fiction" : reader.GetString(5),
                    Year = reader.IsDBNull(6) ? 2000 : reader.GetInt32(6),
                    CurrentImageUrl = reader.IsDBNull(7) ? "" : reader.GetString(7)
                });
            }
        }

        Assert.True(dbProducts.Count >= 100, $"Expected >= 100 products in DB, found {dbProducts.Count}");

        // Predefined high-quality slugs to guarantee clean, readable file names
        var slugMap = GetPredefinedSlugs();

        var updatedMappings = new Dictionary<int, string>();
        int downloadedJpgs = 0;
        int generatedSvgs = 0;

        foreach (var p in dbProducts)
        {
            string slug;
            if (!slugMap.TryGetValue(p.Id, out slug!))
            {
                slug = GenerateSlug(p.Title, p.Author, p.Id);
            }

            string finalImageUrl;
            string cleanIsbn = Regex.Replace(p.Isbn ?? "", @"[^0-9X]", "").Trim();

            // First check if an existing verified individual file is already on disk (e.g. original 14 SVGs)
            string existingSvgPath = Path.Combine(wwwrootBooksDir, $"{slug}.svg");
            string existingJpgPath = Path.Combine(wwwrootBooksDir, $"{slug}.jpg");

            bool hasGoodJpg = File.Exists(existingJpgPath) && new FileInfo(existingJpgPath).Length > 2048;

            if (hasGoodJpg)
            {
                finalImageUrl = $"/images/books/{slug}.jpg";
            }
            else
            {
                // Try downloading high-res cover from Open Library
                bool downloaded = false;
                if (!string.IsNullOrEmpty(cleanIsbn) && cleanIsbn.Length >= 10)
                {
                    downloaded = await TryDownloadCoverAsync(httpClient, cleanIsbn, existingJpgPath);
                }

                if (downloaded && File.Exists(existingJpgPath) && new FileInfo(existingJpgPath).Length > 2048)
                {
                    finalImageUrl = $"/images/books/{slug}.jpg";
                    downloadedJpgs++;
                }
                else
                {
                    // Generate bespoke, 100% valid XML SVG cover
                    string svgContent = GenerateBespokeBookCoverSvg(p.Title, p.Author, p.CategoryName, p.Year);
                    // Validate XML
                    XDocument.Parse(svgContent);

                    await File.WriteAllTextAsync(existingSvgPath, svgContent, Encoding.UTF8);
                    finalImageUrl = $"/images/books/{slug}.svg";
                    generatedSvgs++;
                }
            }

            updatedMappings[p.Id] = finalImageUrl;
        }

        // 2. Update Database Product table
        using (var conn = new SqlConnection(ConnectionString))
        {
            await conn.OpenAsync();
            foreach (var kvp in updatedMappings)
            {
                using var cmd = new SqlCommand("UPDATE Product SET imageURL = @url WHERE productID = @id", conn);
                cmd.Parameters.AddWithValue("@url", kvp.Value);
                cmd.Parameters.AddWithValue("@id", kvp.Key);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        // 3. Verify all 112 files on disk
        foreach (var kvp in updatedMappings)
        {
            string rel = kvp.Value.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            string fullPath = Path.Combine(wwwrootBooksDir, Path.GetFileName(rel));
            Assert.True(File.Exists(fullPath), $"File must exist on disk: {fullPath}");
            var fi = new FileInfo(fullPath);
            Assert.True(fi.Length > 500, $"File must not be empty: {fullPath} (was {fi.Length} bytes)");

            if (fullPath.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
            {
                string text = File.ReadAllText(fullPath);
                Assert.DoesNotContain("&bull;", text);
                Assert.DoesNotContain("CURATED FOLIO", text);
                XDocument.Parse(text); // must parse cleanly
            }
        }

        // 4. Synchronize C# Seed Files
        await SeedFileSynchronizer.SyncSeedFilesAsync();
    }

    private static async Task<bool> TryDownloadCoverAsync(HttpClient client, string isbn, string targetPath)
    {
        string[] urls = [
            $"https://covers.openlibrary.org/b/isbn/{isbn}-L.jpg?default=false",
            $"https://covers.openlibrary.org/b/isbn/{isbn}-M.jpg?default=false"
        ];

        foreach (var url in urls)
        {
            try
            {
                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var bytes = await response.Content.ReadAsByteArrayAsync();
                    // OpenLibrary returns 1x1 GIF (approx 43 bytes) or small placeholder if default=false fails
                    if (bytes.Length > 2048)
                    {
                        await File.WriteAllBytesAsync(targetPath, bytes);
                        return true;
                    }
                }
            }
            catch
            {
                // Fallback to SVG generator on timeout / connection error
            }
        }
        return false;
    }

    private static string GenerateBespokeBookCoverSvg(string title, string author, string category, int year)
    {
        var (bgTop, bgBottom, accent, subColor, icon) = GetCategoryPalette(category);

        string escTitle = SecurityElement.Escape(title) ?? title;
        string escAuthor = SecurityElement.Escape(author) ?? author;
        string escCat = SecurityElement.Escape(category) ?? category;
        string yearStr = year > 0 ? $"EST. {year}" : "ARCHIVAL PRINT";

        // Generate title SVG lines with dynamic wrapping & sizing
        string titleSvg = FormatTitleSvg(escTitle, accent);

        return $@"<svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 400 600"" width=""100%"" height=""100%"">
  <defs>
    <linearGradient id=""bgCover"" x1=""0%"" y1=""0%"" x2=""100%"" y2=""100%"">
      <stop offset=""0%"" stop-color=""{bgTop}"" />
      <stop offset=""100%"" stop-color=""{bgBottom}"" />
    </linearGradient>
    <linearGradient id=""gold"" x1=""0%"" y1=""0%"" x2=""100%"" y2=""100%"">
      <stop offset=""0%"" stop-color=""#F7EDD7"" />
      <stop offset=""50%"" stop-color=""{accent}"" />
      <stop offset=""100%"" stop-color=""#9A7B39"" />
    </linearGradient>
    <filter id=""shadow"" x=""-10%"" y=""-10%"" width=""120%"" height=""120%"">
      <feDropShadow dx=""0"" dy=""3"" stdDeviation=""4"" flood-color=""#000000"" flood-opacity=""0.4"" />
    </filter>
  </defs>

  <!-- Book Base -->
  <rect width=""400"" height=""600"" fill=""url(#bgCover)"" rx=""8"" />

  <!-- Spine Crease -->
  <line x1=""28"" y1=""0"" x2=""28"" y2=""600"" stroke=""{accent}"" stroke-width=""1.5"" stroke-opacity=""0.45"" />
  <line x1=""32"" y1=""0"" x2=""32"" y2=""600"" stroke=""#000000"" stroke-width=""1"" stroke-opacity=""0.3"" />

  <!-- Double Filigree Border -->
  <rect x=""46"" y=""36"" width=""318"" height=""528"" fill=""none"" stroke=""url(#gold)"" stroke-width=""1.6"" rx=""4"" />
  <rect x=""54"" y=""44"" width=""302"" height=""512"" fill=""none"" stroke=""url(#gold)"" stroke-width=""0.8"" stroke-opacity=""0.6"" rx=""2"" />

  <!-- Corner Diamonds -->
  <polygon points=""46,54 54,46 62,54 54,62"" fill=""url(#gold)"" />
  <polygon points=""364,54 356,46 348,54 356,62"" fill=""url(#gold)"" />
  <polygon points=""46,546 54,538 62,546 54,554"" fill=""url(#gold)"" />
  <polygon points=""364,546 356,538 348,546 356,554"" fill=""url(#gold)"" />

  <!-- Medallion Crest -->
  <circle cx=""205"" cy=""95"" r=""24"" fill=""none"" stroke=""url(#gold)"" stroke-width=""1.4"" />
  <circle cx=""205"" cy=""95"" r=""18"" fill=""none"" stroke=""url(#gold)"" stroke-width=""0.8"" stroke-dasharray=""3,2"" />
  <text x=""205"" y=""101"" text-anchor=""middle"" fill=""url(#gold)"" font-family=""'Playfair Display', Georgia, serif"" font-size=""16"" font-weight=""bold"">B</text>

  <!-- Top Imprint Header -->
  <text x=""205"" y=""142"" text-anchor=""middle"" fill=""url(#gold)"" font-family=""'Inter', sans-serif"" font-size=""9"" font-weight=""600"" letter-spacing=""4"">BOOKITO ARCHIVAL FOLIO</text>
  <line x1=""110"" y1=""156"" x2=""300"" y2=""156"" stroke=""url(#gold)"" stroke-width=""0.8"" stroke-opacity=""0.6"" />

  <!-- Central Diamond Ornament -->
  <polygon points=""205,185 225,205 205,225 185,205"" fill=""none"" stroke=""url(#gold)"" stroke-width=""1.2"" stroke-opacity=""0.75"" />
  <circle cx=""205"" cy=""205"" r=""3.5"" fill=""url(#gold)"" />

  <!-- Book Title (Bespoke per Book) -->
  {titleSvg}

  <!-- Divider -->
  <line x1=""130"" y1=""355"" x2=""280"" y2=""355"" stroke=""url(#gold)"" stroke-width=""1"" stroke-opacity=""0.8"" />
  <circle cx=""205"" cy=""355"" r=""4"" fill=""url(#gold)"" />

  <!-- Category & Imprint Subtitle -->
  <text x=""205"" y=""385"" text-anchor=""middle"" fill=""{subColor}"" font-family=""'Playfair Display', Georgia, serif"" font-style=""italic"" font-size=""13"">{escCat} &#x2022; {yearStr}</text>

  <!-- Author Section -->
  <text x=""205"" y=""445"" text-anchor=""middle"" fill=""url(#gold)"" font-family=""'Inter', sans-serif"" font-size=""10"" font-weight=""600"" letter-spacing=""3"" fill-opacity=""0.8"">AUTHOR &#x2022; ARCHIVAL PRINT</text>
  <text x=""205"" y=""480"" text-anchor=""middle"" fill=""#FFFFFF"" font-family=""'Playfair Display', Georgia, serif"" font-size=""18"" font-weight=""bold"" letter-spacing=""1"">{escAuthor}</text>

  <!-- Bottom Coordinates -->
  <line x1=""110"" y1=""515"" x2=""300"" y2=""515"" stroke=""url(#gold)"" stroke-width=""0.8"" stroke-opacity=""0.4"" />
  <text x=""205"" y=""538"" text-anchor=""middle"" fill=""url(#gold)"" font-family=""'Inter', sans-serif"" font-size=""8.5"" letter-spacing=""3"" fill-opacity=""0.85"">EDINBURGH ARCHIVE &#x2022; FOLIO VAULT</text>
</svg>";
    }

    private static string FormatTitleSvg(string title, string accentColor)
    {
        // Split title into words and assemble lines
        var words = title.Split([' '], StringSplitOptions.RemoveEmptyEntries);
        var lines = new List<string>();

        if (words.Length <= 2)
        {
            lines.Add(string.Join(" ", words));
        }
        else
        {
            var cur = new StringBuilder();
            foreach (var w in words)
            {
                if (cur.Length + w.Length + 1 > 18 && cur.Length > 0)
                {
                    lines.Add(cur.ToString().Trim());
                    cur.Clear();
                }
                cur.Append(w).Append(' ');
            }
            if (cur.Length > 0) lines.Add(cur.ToString().Trim());
        }

        if (lines.Count > 3)
        {
            // Consolidate to 3 lines max
            lines = [lines[0], lines[1], string.Join(" ", lines.Skip(2))];
        }

        int fontSize = lines.Count switch
        {
            1 => title.Length <= 12 ? 26 : 22,
            2 => 20,
            _ => 17
        };

        int startY = lines.Count switch
        {
            1 => 275,
            2 => 260,
            _ => 250
        };

        int lineHeight = fontSize + 10;
        var sb = new StringBuilder();
        for (int i = 0; i < lines.Count; i++)
        {
            int y = startY + (i * lineHeight);
            sb.AppendLine($"  <text x=\"205\" y=\"{y}\" text-anchor=\"middle\" fill=\"#FFFFFF\" font-family=\"'Playfair Display', Georgia, serif\" font-size=\"{fontSize}\" font-weight=\"bold\" letter-spacing=\"1\">{lines[i]}</text>");
        }

        return sb.ToString().TrimEnd();
    }

    private static (string bgTop, string bgBottom, string accent, string subColor, string icon) GetCategoryPalette(string category)
    {
        return category.ToLowerInvariant() switch
        {
            var c when c.Contains("fiction") && !c.Contains("sci-fi") =>
                ("#121e2a", "#0a1118", "#d4af37", "#b8d4e9", "book"),
            var c when c.Contains("fantasy") || c.Contains("sci-fi") =>
                ("#1a102a", "#090510", "#7aaace", "#c5b8e9", "stars"),
            var c when c.Contains("mystery") || c.Contains("thriller") =>
                ("#220911", "#0d0306", "#c5a059", "#e9b8b8", "search"),
            var c when c.Contains("self-development") || c.Contains("development") =>
                ("#0a2216", "#040f09", "#c5a059", "#b8e9c8", "compass"),
            var c when c.Contains("history") || c.Contains("biography") =>
                ("#22160d", "#0f0904", "#e5c583", "#e9d5b8", "hourglass"),
            var c when c.Contains("arabic") =>
                ("#0f2138", "#07101c", "#dfb76c", "#b8d9e9", "feather"),
            var c when c.Contains("business") || c.Contains("finance") =>
                ("#141f28", "#0a1015", "#9cd5ff", "#b8ccd9", "graph"),
            var c when c.Contains("children") || c.Contains("young adult") =>
                ("#1b143a", "#0c091d", "#f4d06f", "#d5b8e9", "balloon"),
            _ => ("#15222e", "#0b1218", "#c5a059", "#b8ccd9", "book")
        };
    }

    private static string GenerateSlug(string title, string author, int id)
    {
        string clean = Regex.Replace(title.ToLowerInvariant(), @"[^a-z0-9\s-]", "");
        clean = Regex.Replace(clean, @"\s+", "-").Trim('-');
        if (string.IsNullOrWhiteSpace(clean))
        {
            clean = $"book-{id}";
        }
        return clean;
    }

    private static Dictionary<int, string> GetPredefinedSlugs()
    {
        return new Dictionary<int, string>
        {
            // Category 1: Arabic Literature (1-14)
            { 1, "ard-zikola" },
            { 2, "al-feel-al-azraq" },
            { 3, "qawaid-al-ishq" },
            { 4, "hepta" },
            { 5, "utopia" },
            { 6, "azazeel" },
            { 7, "thulathiyat-gharnata" },
            { 8, "al-ayyam" },
            { 9, "al-liss-wa-al-kilab" },
            { 10, "awlad-haretna" },
            { 11, "mawsim-al-hijra" },
            { 12, "fi-qalbi-ontha-ibriyya" },
            { 13, "imarat-yaqoubian" },
            { 14, "rijal-fi-al-shams" },

            // Category 2: Self-Development (15-28)
            { 15, "atomic-habits" },
            { 16, "al-adat-al-dharriya" },
            { 17, "deep-work" },
            { 18, "the-7-habits" },
            { 19, "al-adat-al-saba" },
            { 20, "the-mountain-is-you" },
            { 21, "jalsat-nafsiyya" },
            { 22, "subtle-art" },
            { 23, "fan-al-lamubalah" },
            { 24, "mojizat-al-sabah" },
            { 25, "oqaduk-al-nafsiyya" },
            { 26, "la-tahzan" },
            { 27, "cant-hurt-me" },
            { 28, "quwat-aqlak-al-batin" },

            // Category 3: Fiction (29-42)
            { 29, "the-alchemist" },
            { 30, "the-alchemist-ar" },
            { 31, "1984" },
            { 32, "1984-ar" },
            { 33, "the-shadow-of-the-wind" },
            { 34, "the-shadow-of-the-wind-ar" },
            { 35, "the-secret-history" },
            { 36, "the-kite-runner" },
            { 37, "the-kite-runner-ar" },
            { 38, "one-hundred-years-of-solitude" },
            { 39, "one-hundred-years-of-solitude-ar" },
            { 40, "the-great-gatsby" },
            { 41, "kafka-on-the-shore" },
            { 42, "crime-and-punishment" },

            // Category 4: Fantasy & Sci-Fi (43-56)
            { 43, "dune" },
            { 44, "dune-ar" },
            { 45, "a-game-of-thrones" },
            { 46, "a-game-of-thrones-ar" },
            { 47, "the-name-of-the-wind" },
            { 48, "the-hobbit" },
            { 49, "the-hobbit-ar" },
            { 50, "the-fellowship-of-the-ring" },
            { 51, "the-fellowship-of-the-ring-ar" },
            { 52, "neuromancer" },
            { 53, "foundation" },
            { 54, "frankenstein-in-baghdad" },
            { 55, "fahrenheit-451" },
            { 56, "stories-of-tomorrow" },

            // Category 5: Mystery & Thriller (57-70)
            { 57, "the-silent-patient" },
            { 58, "the-silent-patient-ar" },
            { 59, "and-then-there-were-none" },
            { 60, "and-then-there-were-none-ar" },
            { 61, "the-da-vinci-code" },
            { 62, "the-da-vinci-code-ar" },
            { 63, "gone-girl" },
            { 64, "gone-girl-ar" },
            { 65, "the-girl-with-the-dragon-tattoo" },
            { 66, "room-207" },
            { 67, "vertigo-ahmed-mourad" },
            { 68, "the-hound-of-the-baskervilles" },
            { 69, "sherlock-holmes-ar" },
            { 70, "shutter-island" },

            // Category 6: History & Biography (71-84)
            { 71, "sapiens" },
            { 72, "al-aaqil" },
            { 73, "the-diary-of-a-young-girl" },
            { 74, "abqariyat-muhammad" },
            { 75, "guns-germs-and-steel" },
            { 76, "my-journey-from-doubt-to-faith" },
            { 77, "a-brief-history-of-time" },
            { 78, "a-brief-history-of-time-ar" },
            { 79, "steve-jobs" },
            { 80, "steve-jobs-ar" },
            { 81, "a-life-in-administration" },
            { 82, "churchill-a-life" },
            { 83, "the-muqaddimah-ibn-khaldun" },
            { 84, "the-silk-roads" },

            // Category 7: Business & Finance (85-98)
            { 85, "the-psychology-of-money" },
            { 86, "the-psychology-of-money-ar" },
            { 87, "rich-dad-poor-dad" },
            { 88, "rich-dad-poor-dad-ar" },
            { 89, "zero-to-one" },
            { 90, "zero-to-one-ar" },
            { 91, "the-lean-startup" },
            { 92, "good-to-great" },
            { 93, "the-intelligent-investor" },
            { 94, "the-intelligent-investor-ar" },
            { 95, "principles-life-and-work" },
            { 96, "the-richest-man-in-babylon" },
            { 97, "the-richest-man-in-babylon-ar" },
            { 98, "thinking-fast-and-slow" },

            // Category 8: Children & Young Adult (99-112)
            { 99, "harry-potter-and-the-philosophers-stone" },
            { 100, "harry-potter-and-the-philosophers-stone-ar" },
            { 101, "harry-potter-and-the-chamber-of-secrets" },
            { 102, "the-little-prince" },
            { 103, "the-little-prince-ar" },
            { 104, "the-lightning-thief" },
            { 105, "the-hunger-games" },
            { 106, "the-hunger-games-ar" },
            { 107, "the-fault-in-our-stars" },
            { 108, "charlottes-web" },
            { 109, "matilda" },
            { 110, "the-giver" },
            { 111, "wonder" },
            { 112, "the-lion-the-witch-and-the-wardrobe" }
        };
    }

    private class DbProductInfo
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public string? Isbn { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public int Year { get; set; }
        public string CurrentImageUrl { get; set; } = "";
    }
}
