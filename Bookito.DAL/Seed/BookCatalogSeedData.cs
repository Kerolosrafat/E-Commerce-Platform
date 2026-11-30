using Bookito.Domain.Entities;

namespace Bookito.DAL.Seed;

public static partial class BookCatalogSeedData
{
    public static List<Category> GetCategories() => new()
    {
        new() { CategoryName = "Fiction", Slug = "fiction", IconClass = "bi bi-book", Description = "Literary fiction, contemporary masterworks, character studies, and world classics." },
        new() { CategoryName = "Fantasy & Sci-Fi", Slug = "fantasy-sci-fi", IconClass = "bi bi-stars", Description = "Speculative realms, epic fantasy lore, cosmic mythologies, and sci-fi futures." },
        new() { CategoryName = "Mystery & Thriller", Slug = "mystery-thriller", IconClass = "bi bi-search", Description = "Psychological suspense, dark inquiries, forensic riddles, and gothic labyrinths." },
        new() { CategoryName = "Self-Development", Slug = "self-development", IconClass = "bi bi-compass", Description = "Personal growth, habit mastery, mindfulness, focus, and psychology." },
        new() { CategoryName = "History & Biography", Slug = "history-biography", IconClass = "bi bi-hourglass-split", Description = "Historical chronicles, world memoirs, civilizational inquiries, and biographical narratives." },
        new() { CategoryName = "Arabic Literature", Slug = "arabic-literature", IconClass = "bi bi-feather", Description = "Celebrated Arabic novels, timeless masterpieces, philosophical prose, and modern literary treasures." },
        new() { CategoryName = "Business & Finance", Slug = "business-finance", IconClass = "bi bi-graph-up-arrow", Description = "Economics, leadership, entrepreneurial strategy, finance, and wealth wisdom." },
        new() { CategoryName = "Children & Young Adult", Slug = "children-young-adult", IconClass = "bi bi-balloon", Description = "Beloved young adult fiction, fantasy adventures, coming-of-age tales, and illustrated wonder." }
    };

    public static List<Product> GetAllBooks(Dictionary<string, int> catMap)
    {
        var books = new List<Product>();
        books.AddRange(GetArabicLiteratureBooks(catMap["arabic-literature"]));
        books.AddRange(GetSelfDevelopmentBooks(catMap["self-development"]));
        books.AddRange(GetFictionBooks(catMap["fiction"]));
        books.AddRange(GetFantasySciFiBooks(catMap["fantasy-sci-fi"]));
        books.AddRange(GetMysteryThrillerBooks(catMap["mystery-thriller"]));
        books.AddRange(GetHistoryBiographyBooks(catMap["history-biography"]));
        books.AddRange(GetBusinessFinanceBooks(catMap["business-finance"]));
        books.AddRange(GetChildrenYoungAdultBooks(catMap["children-young-adult"]));
        return books;
    }

    private static Product CreateBook(
        string title, string author, string? translator, string publisher, string binding,
        string isbn, int pages, double rating, int reviews, string badge, string desc,
        string editorialQuote, string readerQuote, bool signed, bool featured, decimal price,
        int qty, string image, int catId, string lang, int year)
    {
        return new Product
        {
            ProductName = title,
            Author = author,
            Translator = translator,
            Publisher = publisher,
            BindingFormat = binding,
            ISBN = isbn,
            Pages = pages,
            Rating = rating,
            ReviewCount = reviews,
            Badge = badge,
            Description = desc,
            EditorialQuote = editorialQuote,
            ReaderReviewQuote = readerQuote,
            IsSignedCopy = signed,
            IsFeatured = featured,
            Price = price,
            Quantity = qty,
            ImageURL = image,
            CategoryId = catId,
            Language = lang,
            PublicationYear = year
        };
    }

    // 1. ARABIC LITERATURE (14 books)
    private static List<Product> GetArabicLiteratureBooks(int cId) => new()
    {
        CreateBook("Ø£Ø±Ø¶ Ø²ÙŠÙƒÙˆÙ„Ø§", "Ø¹Ù…Ø±Ùˆ Ø¹Ø¨Ø¯ Ø§Ù„Ø­Ù…ÙŠØ¯", null, "Ø¹ØµÙŠØ± Ø§Ù„ÙƒØªØ¨ Ù„Ù„Ù†Ø´Ø± ÙˆØ§Ù„ØªÙˆØ²ÙŠØ¹", "Paperback",
            "978-9776464018", 288, 4.88, 6800, "Ø§Ù„Ø£ÙƒØ«Ø± Ù…Ø¨ÙŠØ¹Ø§Ù‹",
            "Ù…ØºØ§Ù…Ø±Ø© Ø¯Ø±Ø§Ù…ÙŠØ© Ø®ÙŠØ§Ù„ÙŠØ© ØªØ£Ø®Ø° Ø§Ù„Ø´Ø§Ø¨ Ø®Ø§Ù„Ø¯ Ø­Ø³Ù†ÙŠ Ø¥Ù„Ù‰ Ø£Ø±Ø¶ Ø²ÙŠÙƒÙˆÙ„Ø§ Ø§Ù„Ø¹Ø¬ÙŠØ¨Ø© Ø­ÙŠØ« ÙˆØ­Ø¯Ø§Øª Ø§Ù„Ø°ÙƒØ§Ø¡ Ù‡ÙŠ Ø§Ù„Ø¹Ù…Ù„Ø© Ø§Ù„ÙˆØ­ÙŠØ¯Ø© Ù„Ù„ØªØ¹Ø§Ù…Ù„ ÙˆØ§Ù„Ø¨Ù‚Ø§Ø¡.",
            "ÙÙƒØ±Ø© Ù…Ø¨ØªÙƒØ±Ø© ÙÙŠ Ø¹Ø§Ù„Ù… Ø§Ù„Ø£Ø¯Ø¨ Ø§Ù„Ø¹Ø±Ø¨ÙŠ Ø§Ù„Ù…Ø¹Ø§ØµØ± ØªØ¬Ù…Ø¹ Ø¨ÙŠÙ† Ø§Ù„ØªØ´ÙˆÙŠÙ‚ ÙˆØ§Ù„ÙÙ„Ø³ÙØ© Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ©.",
            "Ø±ÙˆØ§ÙŠØ© ØªØ£Ø³Ø± Ø§Ù„Ø£Ù„Ø¨Ø§Ø¨ Ø¨Ø­Ø¨ÙƒØªÙ‡Ø§ Ø§Ù„Ù…Ø´ÙˆÙ‚Ø© ÙˆØ±Ø³Ø§Ù„ØªÙ‡Ø§ Ø§Ù„Ø¹Ù…ÙŠÙ‚Ø© Ø¹Ù† Ù‚ÙŠÙ…Ø© Ø§Ù„ÙÙƒØ± ÙˆØ§Ù„Ù…Ø´Ø§Ø¹Ø±.",
            false, true, 18.00m, 60, "/images/books/ard-zikola.svg", cId, "Arabic", 2010),

        CreateBook("Ø§Ù„ÙÙŠÙ„ Ø§Ù„Ø£Ø²Ø±Ù‚", "Ø£Ø­Ù…Ø¯ Ù…Ø±Ø§Ø¯", null, "Ø¯Ø§Ø± Ø§Ù„Ø´Ø±ÙˆÙ‚", "Hardcover",
            "978-9770931080", 520, 4.85, 7500, "Ø¥Ø«Ø§Ø±Ø© Ù†ÙØ³ÙŠØ© ÙˆØ³ÙŠÙƒÙˆØ¯Ø±Ø§Ù…Ø§",
            "Ø±Ø­Ù„Ø© Ø§Ø³ØªÙ‚ØµØ§Ø¦ÙŠØ© ØºØ§Ù…Ø¶Ø© ÙŠØ®ÙˆØ¶Ù‡Ø§ Ø§Ù„Ø¯ÙƒØªÙˆØ± ÙŠØ­ÙŠÙ‰ Ø±Ø§Ø´Ø¯ ÙÙŠ Ø§Ù„Ù‚Ø³Ù… Ø§Ù„Ø«Ø§Ù…Ù† ØºØ±Ø¨ Ø¨Ù…Ø³ØªØ´ÙÙ‰ Ø§Ù„Ø¹Ø¨Ø§Ø³ÙŠØ© Ù„Ù„ØµØ­Ø© Ø§Ù„Ù†ÙØ³ÙŠØ© Ù„Ø§Ø³ØªÙƒØ´Ø§Ù Ù…Ø§ ÙˆØ±Ø§Ø¡ Ø§Ù„ÙˆØ¹ÙŠ.",
            "Ù…Ø²ÙŠØ¬ Ø³ÙŠÙ†Ù…Ø§Ø¦ÙŠ Ù…Ø°Ù‡Ù„ ÙŠØ±Ø¨Ø· Ø¨ÙŠÙ† Ø§Ù„ØªØ§Ø±ÙŠØ® Ø§Ù„Ø£Ù†Ø¯Ù„Ø³ÙŠ ÙˆØ§Ù„Ù‡Ù„Ø§ÙˆØ³ Ø§Ù„Ù†ÙØ³ÙŠØ© ÙˆØ§Ù„Ø¬Ø±ÙŠÙ…Ø© Ø§Ù„Ù…Ø¹Ù‚Ø¯Ø©.",
            "Ø­Ø¨ÙƒØ© Ø¨ÙˆÙ„ÙŠØ³ÙŠØ© ÙˆØ³ÙŠÙƒÙˆÙ„ÙˆØ¬ÙŠØ© ØªØ­Ø¨Ø³ Ø§Ù„Ø£Ù†ÙØ§Ø³ ÙˆÙ„Ø§ ØªØªØ±ÙƒÙƒ Ø­ØªÙ‰ Ø§Ù„Ø³Ø·Ø± Ø§Ù„Ø£Ø®ÙŠØ±.",
            false, true, 22.50m, 50, "/images/books/al-feel-al-azraq.svg", cId, "Arabic", 2012),

        CreateBook("Ù‚ÙˆØ§Ø¹Ø¯ Ø§Ù„Ø¹Ø´Ù‚ Ø§Ù„Ø£Ø±Ø¨Ø¹ÙˆÙ†", "Ø¥Ù„ÙŠÙ Ø´Ø§ÙØ§Ùƒ", "Ø®Ø§Ù„Ø¯ Ø§Ù„Ø¬Ø¨ÙŠÙ„ÙŠ", "Ø·ÙˆÙ‰ Ù„Ù„Ù†Ø´Ø± ÙˆØ§Ù„Ø¥Ø¹Ù„Ø§Ù…", "Hardcover (Clothbound)",
            "978-6144181041", 500, 4.90, 8200, "Ø±ÙˆØ§ÙŠØ© ØµÙˆÙÙŠØ© Ø¹Ø§Ù„Ù…ÙŠØ©",
            "Ø³Ø±Ø¯ ÙˆØ¬Ø¯Ø§Ù†ÙŠ Ù…ØªÙˆØ§Ø²ÙŠ ÙŠØ±Ø¨Ø· Ø¨ÙŠÙ† Ø¨Ø­Ø« Ø³ÙŠØ¯Ø© Ù…Ø¹Ø§ØµØ±Ø© Ø¹Ù† Ø§Ù„Ù…Ø¹Ù†Ù‰ ÙˆØ§Ù„Ù„Ù‚Ø§Ø¡ Ø§Ù„ØªØ§Ø±ÙŠØ®ÙŠ Ø¨ÙŠÙ† Ø¬Ù„Ø§Ù„ Ø§Ù„Ø¯ÙŠÙ† Ø§Ù„Ø±ÙˆÙ…ÙŠ ÙˆØ´Ù…Ø³ Ø§Ù„ØªØ¨Ø±ÙŠØ²ÙŠ.",
            "Ø¹Ù…Ù„ Ø£Ø¯Ø¨ÙŠ Ø¹Ø§Ù„Ù…ÙŠ ÙŠØ­ØªÙÙŠ Ø¨Ø§Ù„Ù…Ø­Ø¨Ø© Ø§Ù„ÙƒÙˆÙ†ÙŠØ© ÙˆØ§Ù„ØªØ³Ø§Ù…Ø­ Ø§Ù„Ø±ÙˆØ­ÙŠ Ø¨ÙŠÙ† Ø§Ù„Ø¨Ø´Ø±.",
            "Ø³ÙŠØ§Ø­Ø© Ø±ÙˆØ­ÙŠØ© ØªÙ‡Ø°Ø¨ Ø§Ù„Ù†ÙØ³ ÙˆØªÙƒØ´Ù Ø£Ø¨Ø¹Ø§Ø¯ Ø§Ù„Ø¹Ø´Ù‚ Ø§Ù„ØµÙˆÙÙŠ Ø§Ù„Ø£ØµÙŠÙ„.",
            false, true, 24.00m, 45, "/images/books/qawaid-al-ishq.svg", cId, "Arabic", 2012),

        CreateBook("Ù‡ÙŠØ¨ØªØ§", "Ù…Ø­Ù…Ø¯ ØµØ§Ø¯Ù‚", null, "Ø¯Ø§Ø± Ø§Ù„Ø±ÙˆØ§Ù‚ Ù„Ù„Ù†Ø´Ø± ÙˆØ§Ù„ØªÙˆØ²ÙŠØ¹", "Paperback",
            "978-9775153364", 228, 4.75, 5400, "Ø§Ù„Ù…Ø±Ø§Ø­Ù„ Ø§Ù„Ø³Ø¨Ø¹",
            "Ù…Ø­Ø§Ø¶Ø±Ø© ØªÙÙƒÙŠÙƒÙŠØ© ØªØ·ÙˆÙ Ø¨Ø¹ÙˆØ§Ù„Ù… Ø§Ù„Ø¹Ù„Ø§Ù‚Ø§Øª Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ© Ø¹Ø¨Ø± Ù…Ø±Ø§Ø­Ù„ Ø§Ù„Ø­Ø¨ Ø§Ù„Ø³Ø¨Ø¹ ÙˆØªØ­ÙˆÙ„Ø§Øª Ø§Ù„Ù‚Ù„Ø¨ Ø§Ù„Ø¨Ø´Ø±ÙŠ ÙÙŠ Ù…ÙˆØ§Ø¬Ù‡Ø© Ø§Ù„ØµØ¯Ù…Ø§Øª.",
            "Ø·Ø±Ø­ Ù…Ø¹Ø§ØµØ± ÙˆØ¬Ø±ÙŠØ¡ ÙŠØ¹ÙŠØ¯ Ù‚Ø±Ø§Ø¡Ø© Ø§Ù„Ø±ÙˆØ§Ø¨Ø· Ø§Ù„Ø¹Ø§Ø·ÙÙŠØ© Ø¨Ø£Ø³Ù„ÙˆØ¨ Ø³Ø±Ø¯ÙŠ Ù„Ø§ÙØª.",
            "Ù…ÙƒØ§Ø´ÙØ© Ù†ÙØ³ÙŠØ© ØµØ§Ø¯Ù‚Ø© ØªØªØ·Ø±Ù‚ Ø¥Ù„Ù‰ Ø§Ù„Ù‡Ø´Ø§Ø´Ø© ÙˆØ§Ù„ØªØ¹Ø§ÙÙŠ ÙÙŠ Ù…Ø³Ø§Ø± Ø§Ù„Ø¹Ù„Ø§Ù‚Ø§Øª.",
            false, true, 16.50m, 40, "/images/books/hepta.svg", cId, "Arabic", 2014),

        CreateBook("ÙŠÙˆØªÙˆØ¨ÙŠØ§", "Ø£Ø­Ù…Ø¯ Ø®Ø§Ù„Ø¯ ØªÙˆÙÙŠÙ‚", null, "Ø¯Ø§Ø± Ù…ÙŠØ±ÙŠØª Ù„Ù„Ù†Ø´Ø±", "Paperback",
            "978-9773514167", 192, 4.80, 6200, "Ø¯ÙŠØ³ØªÙˆØ¨ÙŠØ§ Ø§Ù„Ù…Ø³ØªÙ‚Ø¨Ù„",
            "Ø±Ø¤ÙŠØ© ØªØ­Ø°ÙŠØ±ÙŠØ© Ù…Ø³ØªÙ‚Ø¨Ù„ÙŠØ© ØªØ±ØµØ¯ Ø§Ù„ÙÙˆØ§Ø±Ù‚ Ø§Ù„Ø·Ø¨Ù‚ÙŠØ© Ø§Ù„Ø­Ø§Ø¯Ø© ÙˆØ§Ù†Ø¹Ø²Ø§Ù„ Ø§Ù„Ù…Ø¬ØªÙ…Ø¹Ø§Øª Ø§Ù„Ù…Ø³ÙˆØ±Ø© ÙÙŠ Ø¸Ù„ ØªØ±Ø§Ø¬Ø¹ Ø§Ù„Ø¹Ø¯Ø§Ù„Ø© Ø§Ù„Ø§Ø¬ØªÙ…Ø§Ø¹ÙŠØ©.",
            "Ù†Øµ Ø¯ÙŠØ³ØªÙˆØ¨ÙŠ Ø«Ø§Ù‚Ø¨ Ø§Ù„Ø¨ØµÙŠØ±Ø© Ø¨Ù‚Ù„Ù… Ø¹Ø±Ø§Ø¨ Ø£Ø¯Ø¨ Ø§Ù„Ø´Ø¨Ø§Ø¨ Ø£Ø­Ù…Ø¯ Ø®Ø§Ù„Ø¯ ØªÙˆÙÙŠÙ‚.",
            "ØªØ­Ø°ÙŠØ± Ø§Ø¬ØªÙ…Ø§Ø¹ÙŠ ÙˆØ§Ø³ØªØ´Ø±Ø§Ù Ù…Ø³ØªÙ‚Ø¨Ù„ÙŠ Ø¹Ù…ÙŠÙ‚ ÙŠØ³ØªÙØ² Ø§Ù„ØªÙÙƒÙŠØ± Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠ.",
            false, true, 15.00m, 45, "/images/books/utopia.svg", cId, "Arabic", 2008),

        CreateBook("Ø¹Ø²Ø§Ø²ÙŠÙ„", "ÙŠÙˆØ³Ù Ø²ÙŠØ¯Ø§Ù†", null, "Ø¯Ø§Ø± Ø§Ù„Ø´Ø±ÙˆÙ‚", "Hardcover (Clothbound)",
            "978-9770923054", 384, 4.82, 4600, "Ø¬Ø§Ø¦Ø²Ø© Ø§Ù„Ø¨ÙˆÙƒØ± Ø§Ù„Ø¹Ø±Ø¨ÙŠØ©",
            "Ø³ÙØ± ØªØ§Ø±ÙŠØ®ÙŠ Ø±ÙˆØ­ÙŠ ÙŠÙ†Ù‚Ù„Ù†Ø§ Ø¥Ù„Ù‰ Ø§Ù„Ù‚Ø±Ù† Ø§Ù„Ø®Ø§Ù…Ø³ Ø§Ù„Ù…ÙŠÙ„Ø§Ø¯ÙŠ Ø¹Ø¨Ø± Ù…Ø°ÙƒØ±Ø§Øª Ø§Ù„Ø±Ø§Ù‡Ø¨ Ù‡ÙŠØ¨Ø§ ÙˆØªØ³Ø§Ø¤Ù„Ø§ØªÙ‡ Ø¹Ù† Ø§Ù„Ø¥ÙŠÙ…Ø§Ù† ÙˆØ§Ù„Ø­Ø±ÙŠØ© ÙˆØ§Ù„Ù‡ÙˆÙ‰.",
            "Ù„ØºØ© Ø¹Ø±Ø¨ÙŠØ© Ø¨Ø¯ÙŠØ¹Ø© ØµØ§ØºØª ØµØ±Ø§Ø¹ Ø§Ù„Ù‡ÙˆØ§Ø¬Ø³ Ø§Ù„Ø¯Ø§Ø®Ù„ÙŠØ© Ø¨Ø£Ø³Ù„ÙˆØ¨ ÙÙƒØ±ÙŠ Ø±ÙÙŠØ¹.",
            "ØºÙˆØµ ØªØ§Ø±ÙŠØ®ÙŠ ÙˆÙÙ„Ø³ÙÙŠ ÙŠØ¹Ø§Ù„Ø¬ Ø¥Ø´ÙƒØ§Ù„ÙŠØ§Øª Ø§Ù„ØªØ¹ØµØ¨ Ø§Ù„ÙˆØ¬Ø¯Ø§Ù†ÙŠ ÙˆØ§Ù„ÙÙƒØ±ÙŠ.",
            false, true, 21.00m, 35, "/images/books/azazeel.svg", cId, "Arabic", 2008),

        CreateBook("Ø«Ù„Ø§Ø«ÙŠØ© ØºØ±Ù†Ø§Ø·Ø©", "Ø±Ø¶ÙˆÙ‰ Ø¹Ø§Ø´ÙˆØ±", null, "Ø¯Ø§Ø± Ø§Ù„Ø´Ø±ÙˆÙ‚", "Hardcover Archival",
            "978-9770908860", 502, 4.95, 6100, "Ù…Ù„Ø­Ù…Ø© Ø§Ù„Ø£Ù†Ø¯Ù„Ø³ Ø§Ù„Ø®Ø§Ù„Ø¯Ø©",
            "Ù…Ù„Ø­Ù…Ø© Ø±ÙˆØ§Ø¦ÙŠØ© ØªØ³Ø±Ø¯ ØªØ­ÙˆÙ„Ø§Øª ØºØ±Ù†Ø§Ø·Ø© ÙˆØ³Ù‚ÙˆØ·Ù‡Ø§ Ù…Ù† Ø®Ù„Ø§Ù„ Ø­ÙƒØ§ÙŠØ© Ø¹Ø§Ø¦Ù„Ø© Ø£Ø¨ÙŠ Ø¬Ø¹ÙØ± Ø§Ù„ÙˆØ±Ø§Ù‚ ÙˆØªØ´Ø¨Ø«Ù‡Ø§ Ø¨Ø§Ù„Ù‡ÙˆÙŠØ© ÙˆØ§Ù„Ø°Ø§ÙƒØ±Ø©.",
            "Ø£Ø­Ø¯ Ø£Ø¹Ø¸Ù… Ø§Ù„Ø£Ø¹Ù…Ø§Ù„ Ø§Ù„Ø±ÙˆØ§Ø¦ÙŠØ© Ø§Ù„ØªØ§Ø±ÙŠØ®ÙŠØ© Ø§Ù„ØªÙŠ Ø±ØµØ¯Øª Ø§Ù„ØªØ´Ø¨Ø« Ø¨Ø§Ù„Ø£Ù…Ù„ ÙˆØ§Ù„ØªØ±Ø§Ø«.",
            "Ø¹Ù…Ù„ Ø£Ø¯Ø¨ÙŠ Ù…Ù„Ø­Ù…ÙŠ ÙŠÙ†Ø¨Ø¶ Ø¨Ø§Ù„Ø­Ù†ÙŠÙ† ÙˆØ¹Ø²Ø© Ø§Ù„ÙƒÙ„Ù…Ø© ÙÙŠ Ù…ÙˆØ§Ø¬Ù‡Ø© ØªÙ‚Ù„Ø¨Ø§Øª Ø§Ù„Ø¯Ù‡Ø±.",
            false, true, 26.00m, 38, "/images/books/thulathiyat-gharnata.svg", cId, "Arabic", 1994),

        CreateBook("Ø§Ù„Ø£ÙŠØ§Ù…", "Ø·Ù‡ Ø­Ø³ÙŠÙ†", null, "Ø¯Ø§Ø± Ø§Ù„Ù…Ø¹Ø§Ø±Ù", "Hardcover (Clothbound)",
            "978-9770267233", 320, 4.87, 5200, "Ø³ÙŠØ±Ø© Ø¹Ù…ÙŠØ¯ Ø§Ù„Ø£Ø¯Ø¨ Ø§Ù„Ø¹Ø±Ø¨ÙŠ",
            "Ø³ÙŠØ±Ø© Ø°Ø§ØªÙŠØ© Ù…Ù„Ù‡Ù…Ø© ØªØ³Ø±Ø¯ Ø§Ù†ØªØµØ§Ø± Ø§Ù„Ø¥Ø±Ø§Ø¯Ø© Ø¹Ù„Ù‰ Ø§Ù„Ø¸Ù„Ø§Ù… ÙˆØ§Ù„ÙÙ‚Ø±ØŒ Ø¨Ø¯Ø¡Ø§Ù‹ Ù…Ù† Ø§Ù„Ù‚Ø±ÙŠØ© Ø¨Ø§Ù„ØµØ¹ÙŠØ¯ Ø¥Ù„Ù‰ Ø§Ù„Ø£Ø²Ù‡Ø± ÙˆØ§Ù„Ø¬Ø§Ù…Ø¹Ø§Øª Ø§Ù„Ø¹Ø§Ù„Ù…ÙŠØ©.",
            "Ù†Ù…ÙˆØ°Ø¬ ÙØ° ÙÙŠ Ø§Ù„Ù†Ø«Ø± Ø§Ù„Ø¹Ø±Ø¨ÙŠ ÙŠØ¬Ù…Ø¹ Ø¨ÙŠÙ† Ø§Ù„ØµØ¯Ù‚ Ø§Ù„ÙÙ†ÙŠ ÙˆØ§Ù„Ù…ÙˆØ³ÙŠÙ‚Ù‰ Ø§Ù„Ø³Ø±Ø¯ÙŠØ© Ø§Ù„Ø¹Ø°Ø¨Ø©.",
            "Ø±Ø­Ù„Ø© Ø¥Ù†Ø³Ø§Ù†ÙŠØ© Ø¨Ø§Ù‡Ø±Ø© ØªØ¤ÙƒØ¯ Ø£Ù† Ø§Ù„Ø¨ØµÙŠØ±Ø© Ø£Ø¹Ù…Ù‚ ÙˆØ£Ø´Ù…Ù„ Ù…Ù† Ø§Ù„Ø¨ØµØ±.",
            false, true, 17.50m, 40, "/images/books/al-ayyam.svg", cId, "Arabic", 1929),

        CreateBook("Ø§Ù„Ù„Øµ ÙˆØ§Ù„ÙƒÙ„Ø§Ø¨", "Ù†Ø¬ÙŠØ¨ Ù…Ø­ÙÙˆØ¸", null, "Ø¯Ø§Ø± Ø§Ù„Ø´Ø±ÙˆÙ‚", "Paperback",
            "978-9770914618", 160, 4.80, 3800, "Ù†ÙˆØ¨Ù„ Ù„Ù„Ø¢Ø¯Ø§Ø¨",
            "ØªØ±Ø§Ø¬ÙŠØ¯ÙŠØ§ Ù†ÙØ³ÙŠØ© ØªØªÙ†Ø§ÙˆÙ„ Ø®Ø±ÙˆØ¬ Ø³Ø¹ÙŠØ¯ Ù…Ù‡Ø±Ø§Ù† Ù…Ù† Ø§Ù„Ø³Ø¬Ù† ÙˆØ³Ø¹ÙŠÙ‡ Ù„Ù„Ø§Ù†ØªÙ‚Ø§Ù… ÙˆØ³Ø· Ø¹ÙˆØ§Ù„Ù… Ø§Ù„Ø¹Ø²Ù„Ø© ÙˆØ§Ù„Ø¶ÙŠØ§Ø¹ ÙÙŠ Ø§Ù„Ù…Ø¯ÙŠÙ†Ø© Ø§Ù„ÙƒØ¨Ø±Ù‰.",
            "ØªÙƒØ«ÙŠÙ Ø³Ø±Ø¯ÙŠ Ù…ØªÙ‚Ù† Ù…Ù† Ù…Ø­ÙÙˆØ¸ ÙŠØ³ØªÙƒØ´Ù Ø§Ù„ØµØ±Ø§Ø¹ Ø¨ÙŠÙ† Ø§Ù„ÙØ±Ø¯ ÙˆØ§Ù„Ù…ØµÙŠØ± Ø§Ù„Ø­ØªÙ…ÙŠ.",
            "ØªØ­ÙØ© Ø£Ø¯Ø¨ÙŠØ© ØªØ¨Ø±Ø² Ø¹Ø¨Ù‚Ø±ÙŠØ© Ø§Ù„Ø±Ù…Ø²ÙŠØ© ÙˆØ§Ù„ØªØ­Ù„ÙŠÙ„ Ø§Ù„Ù†ÙØ³ÙŠ Ù„Ø¯Ù‰ Ø£Ø¯ÙŠØ¨ Ù†ÙˆØ¨Ù„.",
            false, false, 14.00m, 50, "/images/books/al-liss-wa-al-kilab.svg", cId, "Arabic", 1961),

        CreateBook("Ø£ÙˆÙ„Ø§Ø¯ Ø­Ø§Ø±ØªÙ†Ø§", "Ù†Ø¬ÙŠØ¨ Ù…Ø­ÙÙˆØ¸", null, "Ø¯Ø§Ø± Ø§Ù„Ø¢Ø¯Ø§Ø¨", "Hardcover",
            "978-9953890258", 590, 4.92, 4900, "Ø§Ù„Ù…Ù„Ø­Ù…Ø© Ø§Ù„Ø±Ù…Ø²ÙŠØ© Ø§Ù„ÙƒØ¨Ø±Ù‰",
            "Ù…Ù„Ø­Ù…Ø© Ø±ÙˆØ§Ø¦ÙŠØ© Ø±Ù…Ø²ÙŠØ© ØªØ³ØªØ¹Ø±Ø¶ Ø±Ø­Ù„Ø© Ø§Ù„Ø¨Ø­Ø« Ø¹Ù† Ø§Ù„Ø¹Ø¯Ù„ ÙˆØ§Ù„Ù‚ÙŠÙ… Ø¹Ø¨Ø± Ø£Ø¬ÙŠØ§Ù„ Ù…ØªØªØ§Ø¨Ø¹Ø© ÙÙŠ ÙØ¶Ø§Ø¡ Ø§Ù„Ø­Ø§Ø±Ø© Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ© Ø§Ù„ÙƒØ¨Ø±Ù‰.",
            "Ø±Ø¤ÙŠØ© ÙÙ„Ø³ÙÙŠØ© ÙˆØ§Ø³Ø¹Ø© Ø§Ù„Ø£ÙÙ‚ ØªØ±ØµØ¯ Ù…Ø³ÙŠØ±Ø© Ø§Ù„ÙˆØ¹ÙŠ ÙˆÙ…ÙˆØ§Ø¬Ù‡Ø© Ù‚ÙˆÙ‰ Ø§Ù„Ø·ØºÙŠØ§Ù†.",
            "Ø£Ø­Ø¯ Ø£Ø¬Ø±Ø£ ÙˆØ£Ø¹Ù…Ù‚ Ø§Ù„Ù†ØµÙˆØµ Ø§Ù„Ø³Ø±Ø¯ÙŠØ© ÙÙŠ Ø§Ù„ØªØ±Ø§Ø« Ø§Ù„Ø±ÙˆØ§Ø¦ÙŠ Ø§Ù„Ø¹Ø±Ø¨ÙŠ Ø§Ù„Ù…Ø¹Ø§ØµØ±.",
            false, true, 28.00m, 30, "/images/books/awlad-haretna.svg", cId, "Arabic", 1959),

        CreateBook("Ù…ÙˆØ³Ù… Ø§Ù„Ù‡Ø¬Ø±Ø© Ø¥Ù„Ù‰ Ø§Ù„Ø´Ù…Ø§Ù„", "Ø§Ù„Ø·ÙŠØ¨ ØµØ§Ù„Ø­", null, "Ø¯Ø§Ø± Ø§Ù„Ø¹ÙŠÙ† Ù„Ù„Ù†Ø´Ø±", "Paperback",
            "978-9774902185", 170, 4.86, 3900, "Ø£ÙŠÙ‚ÙˆÙ†Ø© Ø§Ù„Ø£Ø¯Ø¨ Ø§Ù„Ø¥ÙØ±ÙŠÙ‚ÙŠ",
            "ØªØ£Ù…Ù„ Ø³Ø±Ø¯ÙŠ Ø±Ø§Ø¦Ø¯ ÙÙŠ ØµØ¯Ø§Ù… Ø§Ù„Ø­Ø¶Ø§Ø±Ø§Øª ÙˆØ£Ø²Ù…Ø© Ø§Ù„Ù‡ÙˆÙŠØ© Ù…Ù† Ø®Ù„Ø§Ù„ Ø´Ø®ØµÙŠØ© Ù…ØµØ·ÙÙ‰ Ø³Ø¹ÙŠØ¯ Ø§Ù„Ø¹Ø§Ø¦Ø¯ Ø¥Ù„Ù‰ Ù‚Ø±ÙŠØªÙ‡ Ø¹Ù„Ù‰ Ø¶ÙØ§Ù Ø§Ù„Ù†ÙŠÙ„.",
            "Ù†Øµ Ù†Ø«Ø±ÙŠ Ø¨Ø§Ù„Øº Ø§Ù„Ø±ØµØ§Ù†Ø© ØµÙÙ†Ù Ø¶Ù…Ù† Ø£ÙØ¶Ù„ Ù…Ø¦Ø© Ø¹Ù…Ù„ Ø¥Ø¨Ø¯Ø§Ø¹ÙŠ ÙÙŠ ØªØ§Ø±ÙŠØ® Ø§Ù„Ø£Ø¯Ø¨ Ø§Ù„Ø¹Ø§Ù„Ù…ÙŠ.",
            "Ø­ÙˆØ§Ø± Ø´Ø§Ø¹Ø±ÙŠ Ù…Ø¤Ø«Ø± Ø¨ÙŠÙ† ÙØ¶Ø§Ø¡Ø§Øª Ø§Ù„Ø¬Ù†ÙˆØ¨ ÙˆØºÙ…ÙˆØ¶ Ø§Ù„Ø´Ù…Ø§Ù„ ÙŠØ·Ø±Ø­ Ø£Ø³Ø¦Ù„Ø© ÙˆØ¬ÙˆØ¯ÙŠØ©.",
            false, false, 16.00m, 35, "/images/books/mawsim-al-hijra.svg", cId, "Arabic", 1966),

        CreateBook("ÙÙŠ Ù‚Ù„Ø¨ÙŠ Ø£Ù†Ø«Ù‰ Ø¹Ø¨Ø±ÙŠØ©", "Ø®ÙˆÙ„Ø© Ø­Ù…Ø¯ÙŠ", null, "ÙƒÙŠØ§Ù† Ù„Ù„Ù†Ø´Ø± ÙˆØ§Ù„ØªÙˆØ²ÙŠØ¹", "Paperback",
            "978-9776407138", 388, 4.78, 6500, "Ø±ÙˆØ§ÙŠØ© ÙˆØ§Ù‚Ø¹ÙŠØ© Ù…Ø¤Ø«Ø±Ø©",
            "Ø¯Ø±Ø§Ù…Ø§ Ø¥Ù†Ø³Ø§Ù†ÙŠØ© ØªØªÙ†Ø§ÙˆÙ„ ØªØ¯Ø§Ø®Ù„ Ø§Ù„Ø£Ù‚Ø¯Ø§Ø± ÙˆØ§Ù„Ø­ÙˆØ§Ø± Ø¨ÙŠÙ† Ø§Ù„Ø«Ù‚Ø§ÙØ§Øª Ù…Ù† Ø¬Ø²ÙŠØ±Ø© Ø¬Ø±Ø¨Ø© Ø§Ù„ØªÙˆÙ†Ø³ÙŠØ© Ø¥Ù„Ù‰ Ø±Ø¨ÙˆØ¹ Ø§Ù„Ø¬Ù†ÙˆØ¨ Ø§Ù„Ù„Ø¨Ù†Ø§Ù†ÙŠ.",
            "Ø³Ø±Ø¯ Ù…Ø´ÙˆÙ‚ ÙŠØ¨Ø±Ø² Ù…Ø¹Ø§Ù†ÙŠ Ø§Ù„ØªØ³Ø§Ù…Ø­ Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠ ÙˆØ§Ù„ØªØ¹Ø§ÙŠØ´ Ø§Ù„Ø£Ø®ÙˆÙŠ ÙÙˆÙ‚ ÙƒÙ„ Ø®Ù„Ø§Ù.",
            "Ù‚ØµØ© Ø¯Ø§ÙØ¦Ø© Ù„Ø§Ù…Ø³Øª Ù‚Ù„ÙˆØ¨ Ù…Ù„Ø§ÙŠÙŠÙ† Ø§Ù„Ù‚Ø±Ø§Ø¡ Ø¨ØµØ¯Ù‚Ù‡Ø§ ÙˆØ­Ø³Ø§Ø³ÙŠØªÙ‡Ø§ Ø§Ù„ÙØ§Ø¦Ù‚Ø©.",
            false, false, 19.50m, 42, "/images/books/fi-qalbi-ontha-ibriyya.svg", cId, "Arabic", 2012),

        CreateBook("Ø¹Ù…Ø§Ø±Ø© ÙŠØ¹Ù‚ÙˆØ¨ÙŠØ§Ù†", "Ø¹Ù„Ø§Ø¡ Ø§Ù„Ø£Ø³ÙˆØ§Ù†ÙŠ", null, "Ø¯Ø§Ø± Ù…ÙŠØ±ÙŠØª", "Paperback",
            "978-9773510619", 344, 4.70, 4200, "Ø¨Ø§Ù†ÙˆØ±Ø§Ù…Ø§ Ø§Ù„Ù…Ø¬ØªÙ…Ø¹",
            "Ù„ÙˆØ­Ø© Ù…Ø¬ØªÙ…Ø¹ÙŠØ© Ù†Ø§Ø¨Ø¶Ø© ØªØ±ØµØ¯ ØªÙ‚Ø§Ø·Ø¹ Ù…ØµØ§Ø¦Ø± Ø³ÙƒØ§Ù† Ø¹Ù…Ø§Ø±Ø© Ø´Ù‡ÙŠØ±Ø© Ø¨ÙˆØ³Ø· Ø§Ù„Ù‚Ø§Ù‡Ø±Ø© ÙˆØªØ·Ù„Ø¹Ø§ØªÙ‡Ù… Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ© Ø§Ù„Ù…ØªØ¨Ø§ÙŠÙ†Ø©.",
            "ÙˆØ§Ù‚Ø¹ÙŠØ© Ø³Ø±Ø¯ÙŠØ© Ø¬Ø³ÙˆØ±Ø© Ù‚Ø¯Ù…Øª ØªØ´Ø±ÙŠØ­Ø§Ù‹ Ø­ÙŠÙˆÙŠØ§Ù‹ Ù„ØªØ­ÙˆÙ„Ø§Øª Ø§Ù„Ù…Ø¬ØªÙ…Ø¹ Ø§Ù„Ø­Ø§Ø¶Ø±.",
            "Ø±ÙˆØ§ÙŠØ© Ø¬Ø°Ø§Ø¨Ø© ØªØ­Ø¨Ø³ Ø§Ù„Ø£Ù†ÙØ§Ø³ Ø¨ØªØ¹Ø¯Ø¯ Ø´Ø®ØµÙŠØ§ØªÙ‡Ø§ ÙˆØºÙ†Ù‰ Ù†Ø³ÙŠØ¬Ù‡Ø§ Ø§Ù„Ø¯Ø±Ø§Ù…ÙŠ.",
            false, false, 18.00m, 32, "/images/books/imarat-yaqoubian.svg", cId, "Arabic", 2002),

        CreateBook("Ø±Ø¬Ø§Ù„ ÙÙŠ Ø§Ù„Ø´Ù…Ø³", "ØºØ³Ø§Ù† ÙƒÙ†ÙØ§Ù†ÙŠ", null, "Ø¯Ø§Ø± Ø§Ù„Ø±Ù…Ø§Ù„", "Paperback",
            "978-9953890227", 110, 4.91, 3900, "Ø±Ù…Ø²ÙŠØ© Ø§Ù„ØµØ±Ø®Ø© Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ©",
            "ØªØ±Ø§Ø¬ÙŠØ¯ÙŠØ§ Ù…ÙƒØ«ÙØ© ØªØ³Ø¬Ù„ Ù…Ø­Ø§ÙˆÙ„Ø© Ø«Ù„Ø§Ø«Ø© Ø±Ø¬Ø§Ù„ Ø§Ù„Ø¹Ø¨ÙˆØ± Ø¹Ø¨Ø± Ø§Ù„ØµØ­Ø±Ø§Ø¡ Ø§Ù„Ù‚Ø§Ø­Ù„Ø© Ø¨Ø­Ø«Ø§Ù‹ Ø¹Ù† Ù„Ù‚Ù…Ø© Ø§Ù„Ø¹ÙŠØ´ ÙˆØ§Ù„Ø£Ù…Ù„ Ø§Ù„Ù…ÙÙ‚ÙˆØ¯.",
            "Ù†Øµ Ø±Ù…Ø²ÙŠ Ø®Ø§Ù„Ø¯ ÙŠÙ…Ø«Ù„ ØµØ±Ø®Ø© ÙŠÙ‚Ø¸Ø© ÙÙŠ ÙˆØ¬Ù‡ Ø§Ù„ØµÙ…Øª ÙˆØ§Ù„Ø¸Ù„Ù… ÙˆØ§Ù„Ø´ØªØ§Øª.",
            "Ø¥ÙŠØ¬Ø§Ø² Ø£Ø¯Ø¨ÙŠ Ù…Ø¯Ù‡Ø´ ÙŠØ­Ù…Ù„ Ø´Ø­Ù†Ø© Ø§Ù†ÙØ¹Ø§Ù„ÙŠØ© ÙˆÙÙƒØ±ÙŠØ© ØªÙ‡Ø² Ø§Ù„Ø£Ø¹Ù…Ø§Ù‚.",
            false, false, 13.50m, 40, "/images/books/rijal-fi-al-shams.svg", cId, "Arabic", 1963)
    };

    // 2. SELF-DEVELOPMENT (14 books)
    private static List<Product> GetSelfDevelopmentBooks(int cId) => new()
    {
        CreateBook("Atomic Habits", "James Clear", null, "Avery / Penguin", "Hardcover",
            "978-0735211292", 320, 4.95, 8900, "Global Nonfiction Leader",
            "A comprehensive framework for incremental behavioral improvement, demonstrating how tiny 1% daily adjustments compound into remarkable life outcomes.",
            "The definitive manual on habit engineering and systematic personal growth for the modern era.",
            "Practical, evidence-backed methodologies that make continuous self-mastery intuitive and achievable.",
            false, true, 22.00m, 65, "/images/books/atomic-habits.jpg", cId, "English", 2018),

        CreateBook("Ø§Ù„Ø¹Ø§Ø¯Ø§Øª Ø§Ù„Ø°Ø±ÙŠØ©", "Ø¬ÙŠÙ…Ø³ ÙƒÙ„ÙŠØ±", "Ø¯Ø§Ø± Ø§Ù„ØªÙ†ÙˆÙŠØ±", "Ø¯Ø§Ø± Ø§Ù„ØªÙ†ÙˆÙŠØ±", "Paperback",
            "978-6144721476", 340, 4.93, 6400, "Ù…Ù†Ù‡Ø¬ Ø¹Ù…Ù„ÙŠ Ù„ØªØºÙŠÙŠØ± Ø§Ù„Ø³Ù„ÙˆÙƒ",
            "Ø¯Ù„ÙŠÙ„ Ù…Ù†Ù‡Ø¬ÙŠ ØªØ·Ø¨ÙŠÙ‚ÙŠ ÙŠØ³ØªÙ†Ø¯ Ø¥Ù„Ù‰ Ø¹Ù„Ù… Ø§Ù„Ù†ÙØ³ Ø§Ù„Ø³Ù„ÙˆÙƒÙŠ Ù„Ø§ÙƒØªØ³Ø§Ø¨ Ø§Ù„Ø¹Ø§Ø¯Ø§Øª Ø§Ù„Ø¥ÙŠØ¬Ø§Ø¨ÙŠØ© ÙˆØ§Ù„ØªØ®Ù„Øµ Ù…Ù† Ø§Ù„Ø³Ù„ÙˆÙƒÙŠØ§Øª Ø§Ù„Ù…Ø¹Ø·Ù„Ø© Ø¨Ù†Ø¬Ø§Ø­.",
            "Ø§Ù„ØªØ±Ø¬Ù…Ø© Ø§Ù„Ù…Ø¹ØªÙ…Ø¯Ø© Ù„Ø£Ø­Ø¯ Ø£ÙƒØ«Ø± Ø§Ù„ÙƒØªØ¨ ØªØ£Ø«ÙŠØ±Ø§Ù‹ ÙÙŠ ØµÙŠØ§ØºØ© Ø§Ù„Ø¹Ø§Ø¯Ø§Øª Ø§Ù„ÙŠÙˆÙ…ÙŠØ© Ø§Ù„Ù…Ù†ØªØ¬Ø©.",
            "ÙŠÙ‚Ø¯Ù… Ø§Ø³ØªØ±Ø§ØªÙŠØ¬ÙŠØ§Øª ÙˆØ§Ø¶Ø­Ø© Ø§Ù„Ù…Ø¹Ø§Ù„Ù… ØªÙ„Ø§Ø¦Ù… Ù…ØªØ·Ù„Ø¨Ø§Øª Ø§Ù„Ø­ÙŠØ§Ø© Ø§Ù„Ù…Ø¹Ø§ØµØ±Ø© Ø¨Ù…Ø±ÙˆÙ†Ø©.",
            false, true, 21.00m, 50, "/images/books/atomic-habits.svg", cId, "Arabic", 2020),

        CreateBook("Deep Work: Rules for Focused Success", "Cal Newport", null, "Grand Central Publishing", "Hardcover",
            "978-1455586691", 304, 4.82, 4800, "Productivity Standard",
            "An incisive analysis of distraction-free concentration, establishing why uninterrupted cognitive focus is the superpower of our knowledge economy.",
            "A masterwork of disciplined thought and actionable professional efficiency in a noisy world.",
            "Essential reading for creators and professionals seeking substantial, meaningful intellectual impact.",
            false, false, 20.00m, 40, "/images/books/deep-work.jpg", cId, "English", 2016),

        CreateBook("The 7 Habits of Highly Effective People", "Stephen R. Covey", null, "Simon & Schuster", "Hardcover (Clothbound)",
            "978-0743269512", 432, 4.89, 7200, "Enduring Leadership Classic",
            "A principle-centered architecture for personal maturity, guiding leaders from dependence to independence and enduring interdependence.",
            "Timeless character ethics that cultivate genuine personal integrity and collaborative leadership.",
            "A masterclass in value-based decision making that withstands the tests of time and market changes.",
            false, true, 24.50m, 45, "/images/books/the-7-habits.svg", cId, "English", 1989),

        CreateBook("Ø§Ù„Ø¹Ø§Ø¯Ø§Øª Ø§Ù„Ø³Ø¨Ø¹ Ù„Ù„Ù†Ø§Ø³ Ø§Ù„Ø£ÙƒØ«Ø± ÙØ§Ø¹Ù„ÙŠØ©", "Ø³ØªÙŠÙÙ† Ø±. ÙƒÙˆÙÙŠ", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Hardcover",
            "978-9960761275", 480, 4.88, 5100, "Ø£ØµÙˆÙ„ Ø§Ù„Ù‚ÙŠØ§Ø¯Ø© Ø§Ù„Ø°Ø§ØªÙŠØ©",
            "Ù…Ù†Ù‡Ø¬ Ù‚ÙŠØ§Ø¯ÙŠ Ø´Ø§Ù…Ù„ ÙŠØ±ØªÙƒØ² Ø¹Ù„Ù‰ Ù…Ø¨Ø§Ø¯Ø¦ Ø§Ù„Ø¹Ø¯Ø§Ù„Ø© ÙˆØ§Ù„Ù†Ø²Ø§Ù‡Ø© ÙˆØ¨Ù†Ø§Ø¡ Ø§Ù„ÙØ§Ø¹Ù„ÙŠØ© Ø§Ù„Ø´Ø®ØµÙŠØ© ÙˆØ§Ù„Ù…Ù‡Ù†ÙŠØ© Ø¹Ù„Ù‰ Ø§Ù„Ù…Ø¯Ù‰ Ø§Ù„Ø·ÙˆÙŠÙ„.",
            "Ø§Ù„Ù…Ø±Ø¬Ø¹ Ø§Ù„Ø¹Ø±Ø¨ÙŠ Ø§Ù„Ù…Ø¹ØªÙ…Ø¯ Ù„ØªØ·ÙˆÙŠØ± Ø§Ù„Ù‚Ø¯Ø±Ø§Øª Ø§Ù„Ù‚ÙŠØ§Ø¯ÙŠØ© ÙˆØ§Ù„Ø§Ø±ØªÙ‚Ø§Ø¡ Ø¨Ø§Ù„Ø£Ø¯Ø§Ø¡ Ø§Ù„ÙØ±Ø¯ÙŠ ÙˆØ§Ù„Ù…Ø¤Ø³Ø³ÙŠ.",
            "ÙƒØªØ§Ø¨ Ø¹Ù…ÙŠÙ‚ ÙŠØºØ±Ø³ Ø§Ù„ØªÙÙƒÙŠØ± Ø§Ù„Ø§Ø³ØªØ±Ø§ØªÙŠØ¬ÙŠ ÙˆØ§Ù„ÙˆØ¶ÙˆØ­ ÙÙŠ ØªØ­Ø¯ÙŠØ¯ Ø§Ù„Ø£ÙˆÙ„ÙˆÙŠØ§Øª Ø§Ù„Ø­ÙŠØ§ØªÙŠØ©.",
            false, false, 23.00m, 38, "/images/books/atomic-habits.svg", cId, "Arabic", 2004),

        CreateBook("The Mountain Is You", "Brianna Wiest", null, "Thought Catalog Books", "Paperback",
            "978-1949759228", 248, 4.79, 3800, "Overcoming Self-Sabotage",
            "A compassionate exploration of psychological self-sabotage, explaining how internal conflicting needs hold us back from our highest potential.",
            "An empathetic guide to unlocking emotional resilience and overcoming conditioned hesitation.",
            "Illuminating insights on letting go of past patterns to embrace conscious personal evolution.",
            false, false, 18.50m, 35, "/images/books/the-mountain-is-you.jpg", cId, "English", 2020),

        CreateBook("Ø¬Ù„Ø³Ø§Øª Ù†ÙØ³ÙŠØ©", "Ø¯. Ù…Ø­Ù…Ø¯ Ø¥Ø¨Ø±Ø§Ù‡ÙŠÙ…", null, "Ø¹ØµÙŠØ± Ø§Ù„ÙƒØªØ¨", "Paperback",
            "978-9779920153", 270, 4.84, 4900, "Ø¯Ù„ÙŠÙ„Ùƒ Ù„Ù„ØªÙˆØ§Ø²Ù† Ø§Ù„Ù†ÙØ³ÙŠ",
            "Ø¥Ø±Ø´Ø§Ø¯Ø§Øª Ø¥ÙƒÙ„ÙŠÙ†ÙŠÙƒÙŠØ© Ù…Ø¨Ø³Ø·Ø© ØªØ³Ø§Ø¹Ø¯ Ø§Ù„Ù‚Ø§Ø±Ø¦ Ø¹Ù„Ù‰ Ø§Ù„ØªØ¹Ø§Ù…Ù„ Ø§Ù„ÙˆØ§Ø¹ÙŠ Ù…Ø¹ Ù…Ø´Ø§Ø¹Ø± Ø§Ù„Ù‚Ù„Ù‚ ÙˆØªØ¬Ø§ÙˆØ² Ø§Ø­ØªØ±Ø§Ù‚ Ø§Ù„Ø°Ø§Øª ÙˆØ¨Ù†Ø§Ø¡ Ø§Ù„ØµÙ„Ø§Ø¨Ø© Ø§Ù„Ù†ÙØ³ÙŠØ©.",
            "Ø£Ø³Ù„ÙˆØ¨ Ø§Ø³ØªØ´Ø§Ø±ÙŠ Ø¯Ø§ÙØ¦ ÙŠÙ‚Ø±Ø¨ Ø§Ù„Ù…ÙØ§Ù‡ÙŠÙ… Ø§Ù„Ù†ÙØ³ÙŠØ© Ø§Ù„Ù…Ø¹Ù‚Ø¯Ø© Ø¥Ù„Ù‰ Ø§Ù„ØªØ·Ø¨ÙŠÙ‚ Ø§Ù„ÙŠÙˆÙ…ÙŠ Ø§Ù„Ù…Ø±ÙŠØ­.",
            "Ù…Ø±Ø´Ø¯ Ø¹Ù…Ù„ÙŠ ÙŠÙ…Ù†Ø­Ùƒ Ø£Ø¯ÙˆØ§Øª ÙˆØ§Ø¶Ø­Ø© Ù„Ù„ØªØµØ§Ù„Ø­ Ù…Ø¹ Ø§Ù„Ø°Ø§Øª ÙˆØ§ÙƒØªØ³Ø§Ø¨ Ø§Ù„Ù‡Ø¯ÙˆØ¡ Ø§Ù„Ø¯Ø§Ø®Ù„ÙŠ.",
            false, false, 16.00m, 40, "/images/books/atomic-habits.svg", cId, "Arabic", 2021),

        CreateBook("The Subtle Art of Not Giving a F*ck", "Mark Manson", null, "HarperOne", "Paperback",
            "978-0062457714", 224, 4.65, 6700, "A Counterintuitive Approach",
            "A refreshingly candid manifesto advocating realistic self-awareness, personal responsibility, and choosing meaningful challenges over toxic positivity.",
            "A sharply written critique of superficial optimism that champions grounded grit and authenticity.",
            "Humorous, blunt, and surprisingly philosophical about human values and mortality.",
            false, false, 17.50m, 42, "/images/books/subtle-art.jpg", cId, "English", 2016),

        CreateBook("ÙÙ† Ø§Ù„Ù„Ø§Ù…Ø¨Ø§Ù„Ø§Ø©", "Ù…Ø§Ø±Ùƒ Ù…Ø§Ù†Ø³ÙˆÙ†", "Ø§Ù„Ø­Ø§Ø±Ø« Ø§Ù„Ù†Ø¨Ù‡Ø§Ù†", "Ø¯Ø§Ø± Ø§Ù„ØªÙ†ÙˆÙŠØ±", "Paperback",
            "978-6144720189", 272, 4.70, 5800, "Ù„Ø¹ÙŠØ´ Ø­ÙŠØ§Ø© ØªØ®Ø§Ù„Ù Ø§Ù„Ù…Ø£Ù„ÙˆÙ",
            "Ø·Ø±Ø­ ÙÙ„Ø³ÙÙŠ Ø³Ø§Ø®Ø± ÙŠØ¯Ø¹Ùˆ Ù„ØªÙ‚Ø¨Ù„ Ø§Ù„Ù…Ø´Ø§Ù‚ Ø§Ù„Ø·Ø¨ÙŠØ¹ÙŠØ© ÙˆØ§Ù„ØªØ±ÙƒÙŠØ² Ø¹Ù„Ù‰ Ù…Ø§ ÙŠÙ…Ù†Ø­ Ø§Ù„Ø­ÙŠØ§Ø© Ø§Ù„Ù…Ø¹Ù†Ù‰ Ø§Ù„Ø­Ù‚ÙŠÙ‚ÙŠ Ø¨Ø¹ÙŠØ¯Ø§Ù‹ Ø¹Ù† Ø§Ù„Ø³Ø¹ÙŠ Ø§Ù„Ù…Ø±Ù‡Ù‚ ÙˆØ±Ø§Ø¡ Ø§Ù„ÙƒÙ…Ø§Ù„.",
            "ØªØ±Ø¬Ù…Ø© Ø³Ù„Ø³Ù„Ø© ØµØ§ØºØª Ø§Ù„Ø£ÙÙƒØ§Ø± ØºÙŠØ± Ø§Ù„ØªÙ‚Ù„ÙŠØ¯ÙŠØ© Ø¨Ø¯Ù‚Ø© Ù…Ù…ØªØ¹Ø© ÙˆØ¬Ø§Ø°Ø¨ÙŠØ© Ù„Ø§ÙØªØ©.",
            "ÙƒØªØ§Ø¨ Ø¬Ø±ÙŠØ¡ ÙŠØ­Ø±Ø± Ø§Ù„ÙÙƒØ± Ù…Ù† Ø§Ù„Ø¶ØºÙˆØ· Ø§Ù„Ø§Ø¬ØªÙ…Ø§Ø¹ÙŠØ© Ø§Ù„Ø²Ø§Ø¦ÙØ© ÙˆÙŠØ­Ø« Ø¹Ù„Ù‰ Ø§Ù„ØµØ¯Ù‚ Ù…Ø¹ Ø§Ù„Ù†ÙØ³.",
            false, false, 17.00m, 45, "/images/books/atomic-habits.svg", cId, "Arabic", 2018),

        CreateBook("Ù…Ø¹Ø¬Ø²Ø© Ø§Ù„ØµØ¨Ø§Ø­", "Ù‡Ø§Ù„ Ø¥Ù„Ø±ÙˆØ¯", "Ø§Ù„Ù…Ø±ÙƒØ² Ø§Ù„Ø«Ù‚Ø§ÙÙŠ Ø§Ù„Ø¹Ø±Ø¨ÙŠ", "Ø§Ù„Ù…Ø±ÙƒØ² Ø§Ù„Ø«Ù‚Ø§ÙÙŠ Ø§Ù„Ø¹Ø±Ø¨ÙŠ", "Paperback",
            "978-9953688640", 230, 4.72, 3900, "Ù‚ÙˆØ© Ø§Ù„Ø±ÙˆØªÙŠÙ† Ø§Ù„ØµØ¨Ø§Ø­ÙŠ",
            "Ù†Ø¸Ø§Ù… ØµØ¨Ø§Ø­ÙŠ Ù…Ø¨Ø±Ù…Ø¬ ÙŠÙ‚ÙˆÙ… Ø¹Ù„Ù‰ Ø³Øª Ù…Ù…Ø§Ø±Ø³Ø§Øª Ø¬ÙˆÙ‡Ø±ÙŠØ© ØªÙ†Ø´Ø· Ø§Ù„Ø·Ø§Ù‚Ø© Ø§Ù„Ø¥ÙŠØ¬Ø§Ø¨ÙŠØ© ÙˆØ§Ù„ØªØ±ÙƒÙŠØ² Ø§Ù„Ø°Ù‡Ù†ÙŠ Ù„ØªØ­Ù‚ÙŠÙ‚ Ø§Ù„Ø£Ù‡Ø¯Ø§Ù Ø§Ù„ÙƒØ¨Ø±Ù‰.",
            "Ø¯Ù„ÙŠÙ„ ØªØ·Ø¨ÙŠÙ‚ÙŠ ÙŠØ­ÙˆÙ„ Ø§Ù„Ø³Ø§Ø¹Ø§Øª Ø§Ù„Ø¨Ø§ÙƒØ±Ø© Ø¥Ù„Ù‰ ÙˆØ§Ø­Ø© Ù…Ù† Ø§Ù„Ø¥Ù†Ø¬Ø§Ø² ÙˆØ§Ù„Ù†Ø´Ø§Ø· Ø§Ù„Ù…ØªØ¬Ø¯Ø¯.",
            "Ø®Ø·ÙˆØ§Øª ÙˆØ§Ø¶Ø­Ø© ÙˆØ³Ù‡Ù„Ø© Ø§Ù„ØªÙ†ÙÙŠØ° Ø£Ø«Ø¨ØªØª ÙØ§Ø¹Ù„ÙŠØªÙ‡Ø§ ÙÙŠ ØªØºÙŠÙŠØ± Ù†Ù…Ø· Ø­ÙŠØ§Ø© Ù…Ù„Ø§ÙŠÙŠÙ† Ø§Ù„Ù…Ø³ØªÙÙŠØ¯ÙŠÙ†.",
            false, false, 15.50m, 35, "/images/books/atomic-habits.svg", cId, "Arabic", 2017),

        CreateBook("Ø¹Ù‚Ø¯Ùƒ Ø§Ù„Ù†ÙØ³ÙŠØ© Ø³Ø¬Ù†Ùƒ Ø§Ù„Ø£Ø¨Ø¯ÙŠ", "Ø¯. ÙŠÙˆØ³Ù Ø§Ù„Ø­Ø³Ù†ÙŠ", null, "Ø¹ØµÙŠØ± Ø§Ù„ÙƒØªØ¨", "Paperback",
            "978-9779920801", 336, 4.81, 5300, "ØªÙÙƒÙŠÙƒ ØµØ¯Ù…Ø§Øª Ø§Ù„Ø·ÙÙˆÙ„Ø©",
            "ØªØ­Ù„ÙŠÙ„ Ù†ÙØ³ÙŠ ØªÙˆØ¹ÙˆÙŠ ÙŠØ³Ù„Ø· Ø§Ù„Ø¶ÙˆØ¡ Ø¹Ù„Ù‰ Ø§Ù„ØµØ¯Ù…Ø§Øª Ø§Ù„Ù…ØªÙˆØ§Ø±Ø«Ø© ÙˆØ§Ù„Ø¹Ù‚Ø¯ ØºÙŠØ± Ø§Ù„Ù…Ø¹Ø§Ù„Ø¬Ø©ØŒ Ù…Ù‚Ø¯Ù…Ø§Ù‹ Ø³Ø¨Ù„Ø§Ù‹ Ù„Ù„ØªØ´Ø§ÙÙŠ ÙˆØ§Ù„ØªØ­Ø±Ø± Ù…Ù† Ù„ÙˆÙ… Ø§Ù„Ø°Ø§Øª.",
            "Ù‚Ø±Ø§Ø¡Ø© Ø´Ø¬Ø§Ø¹Ø© ØªØ´Ø®Øµ Ø¬Ø°ÙˆØ± Ø§Ù„Ø§Ø¶Ø·Ø±Ø§Ø¨ Ø§Ù„Ø¯Ø§Ø®Ù„ÙŠ ÙˆØªÙØªØ­ Ù†ÙˆØ§ÙØ° Ø§Ù„Ø£Ù…Ù„ Ù„Ù„ØªØ¹Ø§ÙÙŠ Ø§Ù„Ù†ÙØ³ÙŠ.",
            "Ø·Ø±Ø­ ØµØ±ÙŠØ­ ÙˆÙ…Ø¤Ø«Ø± ÙŠÙ„Ø§Ù…Ø³ Ù…Ø´ÙƒÙ„Ø§Øª ÙŠØ¹ÙŠØ´Ù‡Ø§ Ø§Ù„ÙƒØ«ÙŠØ±ÙˆÙ† Ø¨ØµÙ…Øª ÙˆØ­ÙŠØ±Ø©.",
            false, false, 18.00m, 40, "/images/books/atomic-habits.svg", cId, "Arabic", 2021),

        CreateBook("Ù„Ø§ ØªØ­Ø²Ù†", "Ø¹Ø§Ø¦Ø¶ Ø§Ù„Ù‚Ø±Ù†ÙŠ", null, "Ù…ÙƒØªØ¨Ø© Ø§Ù„Ø¹Ø¨ÙŠÙƒØ§Ù†", "Hardcover",
            "978-9960418384", 584, 4.90, 9100, "Ø±Ø³Ø§Ø¦Ù„ Ø§Ù„Ø³ÙƒÙŠÙ†Ø© ÙˆØ§Ù„ØªÙØ§Ø¤Ù„",
            "Ø¯Ø±Ø§Ø³Ø© Ø¥ÙŠÙ…Ø§Ù†ÙŠØ© ÙˆØ£Ø¯Ø¨ÙŠØ© Ù…ØªÙØ±Ø¯Ø© ØªØ¯Ø¹Ùˆ Ø¥Ù„Ù‰ Ø§Ù„ØªÙØ§Ø¤Ù„ ÙˆØ§Ù„Ø±Ø¶Ø§ ÙˆØ·Ø±Ø¯ Ø§Ù„Ù‡Ù…ÙˆÙ… Ù…Ù† Ø®Ù„Ø§Ù„ ØªØ¯Ø¨Ø± Ø¢ÙŠØ§Øª Ø§Ù„ÙƒØªØ§Ø¨ ÙˆØ³ÙŠØ± Ø§Ù„Ø­ÙƒÙ…Ø§Ø¡ ÙˆØ§Ù„ØµØ§Ù„Ø­ÙŠÙ†.",
            "Ù…ÙˆØ³ÙˆØ¹Ø© Ø±ÙˆØ­ÙŠØ© ÙˆØ£Ø¯Ø¨ÙŠØ© ØªØ¨Ø« Ø§Ù„Ø£Ù…Ù„ ÙˆØ§Ù„Ø³ÙƒÙŠÙ†Ø© ÙÙŠ Ø§Ù„Ù‚Ù„ÙˆØ¨ Ø§Ù„Ù…ØªØ¹Ø¨Ø© ÙˆØªØ¯Ø¹Ùˆ Ù„Ø­Ø³Ù† Ø§Ù„Ø¸Ù†.",
            "Ø¨Ù„Ø³Ù… Ø¯Ø§ÙØ¦ ÙŠÙ‚ÙˆÙŠ Ø§Ù„Ø¹Ø²Ø§Ø¦Ù… ÙˆÙŠØ¹ÙŠÙ† Ø¹Ù„Ù‰ Ù…ÙˆØ§Ø¬Ù‡Ø© ØªÙ‚Ù„Ø¨Ø§Øª Ø§Ù„Ø­ÙŠØ§Ø© Ø¨Ø§Ù„ØµØ¨Ø± ÙˆØ§Ù„Ø§Ø­ØªØ³Ø§Ø¨.",
            false, true, 20.00m, 55, "/images/books/atomic-habits.svg", cId, "Arabic", 2001),

        CreateBook("Can't Hurt Me: Master Your Mind", "David Goggins", null, "Lioncrest Publishing", "Hardcover",
            "978-1544512280", 364, 4.91, 6200, "Mental Toughness Blueprint",
            "An astonishing autobiographical account of conquering trauma, prejudice, and physical limitations through relentless self-accountability and discipline.",
            "A raw, unyielding testament to the untapped reservoir of human capability and grit.",
            "Fiercely empowering advice that dismantles every excuse holding you back from excellence.",
            false, false, 23.00m, 30, "/images/books/cant-hurt-me.jpg", cId, "English", 2018),

        CreateBook("Ù‚ÙˆØ© Ø¹Ù‚Ù„Ùƒ Ø§Ù„Ø¨Ø§Ø·Ù†", "Ø¬ÙˆØ²ÙŠÙ Ù…ÙŠØ±ÙÙŠ", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Paperback",
            "978-9960761282", 312, 4.77, 4400, "Ø£Ø³Ø±Ø§Ø± Ø§Ù„Ø·Ø§Ù‚Ø© Ø§Ù„Ø°Ù‡Ù†ÙŠØ©",
            "Ø§Ù„ÙƒØªØ§Ø¨ Ø§Ù„Ø±Ø§Ø¦Ø¯ Ø¹Ø§Ù„Ù…ÙŠØ§Ù‹ ÙÙŠ Ø´Ø±Ø­ ÙƒÙŠÙÙŠØ© Ø§Ø³ØªØ®Ø¯Ø§Ù… Ø§Ù„ØªØµÙˆØ± Ø§Ù„Ø°Ù‡Ù†ÙŠ Ø§Ù„Ø¥ÙŠØ¬Ø§Ø¨ÙŠ ÙˆØ§Ù„Ø¥ÙŠÙ…Ø§Ù† Ù„ØªÙˆØ¬ÙŠÙ‡ Ø§Ù„Ø¹Ù‚Ù„ Ø§Ù„Ø¨Ø§Ø·Ù† Ù†Ø­Ùˆ Ø§Ù„Ù†Ø¬Ø§Ø­ ÙˆØ§Ù„ØµØ­Ø©.",
            "Ù…Ø±Ø¬Ø¹ Ø¨Ø§Ø±Ø² ÙÙŠ Ø§Ù„Ø±Ø¨Ø· Ø¨ÙŠÙ† Ù‚ÙˆÙ‰ Ø§Ù„ØªÙÙƒÙŠØ± Ø§Ù„Ø¥ÙŠØ¬Ø§Ø¨ÙŠ ÙˆØ§Ù„ØªØ­ÙˆÙ„ Ø§Ù„ÙˆØ§Ù‚Ø¹ÙŠ ÙÙŠ Ø§Ù„Ø­ÙŠØ§Ø© Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ©.",
            "ÙŠÙ‚Ø¯Ù… ØªÙˆØ¬ÙŠÙ‡Ø§Øª Ù…ÙÙŠØ¯Ø© ÙˆÙ…Ø±ÙŠØ­Ø© Ù„Ø¨Ø±Ù…Ø¬Ø© Ø§Ù„Ø£ÙÙƒØ§Ø± Ù†Ø­Ùˆ Ø§Ù„Ø·Ù…Ø£Ù†ÙŠÙ†Ø© ÙˆØ§Ù„Ø¥Ù†Ø¬Ø§Ø².",
            false, false, 16.50m, 35, "/images/books/atomic-habits.svg", cId, "Arabic", 2010)
    };
}
