using Bookito.Domain.Entities;

namespace Bookito.DAL.Seed;

public static partial class BookCatalogSeedData
{
    // 6. HISTORY & BIOGRAPHY (14 books)
    private static List<Product> GetHistoryBiographyBooks(int cId) => new()
    {
        CreateBook("Sapiens: A Brief History of Humankind", "Yuval Noah Harari", null, "Harper", "Hardcover",
            "978-0062316097", 464, 4.90, 8400, "Global Intellectual Sensation",
            "A breathtaking narrative spanning 70,000 years, tracing how an insignificant ape became the master of planet Earth through the cognitive, agricultural, and scientific revolutions.",
            "Bold, wide-ranging, and provocative; Harari challenges conventional historical assumptions.",
            "An invigorating survey of human destiny and collective mythmaking that alters how you view humanity.",
            false, true, 26.50m, 50, "/images/books/sapiens.jpg", cId, "English", 2014),

        CreateBook("Ø§Ù„Ø¹Ø§Ù‚Ù„: ØªØ§Ø±ÙŠØ® Ù…Ø®ØªØµØ± Ù„Ù„Ù†ÙˆØ¹ Ø§Ù„Ø¨Ø´Ø±ÙŠ", "ÙŠÙˆÙØ§Ù„ Ù†ÙˆØ­ Ù‡Ø±Ø§Ø±ÙŠ", "Ø­Ø³ÙŠÙ† Ø§Ù„Ø¹Ø¨Ø±Ø©", "Ø¯Ø§Ø± Ø§Ù„ØªÙ†ÙˆÙŠØ±", "Hardcover",
            "978-6144720615", 520, 4.91, 5600, "ØªØ§Ø±ÙŠØ® Ø§Ù„Ø­Ø¶Ø§Ø±Ø© Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ©",
            "Ù‚Ø±Ø§Ø¡Ø© Ù…ÙˆØ³ÙˆØ¹ÙŠØ© ÙÙŠ Ù…Ø³ÙŠØ±Ø© Ø§Ù„Ø¨Ø´Ø±ÙŠØ© ÙˆØµØ¹ÙˆØ¯ Ø§Ù„Ø¥Ù†Ø³Ø§Ù† Ø§Ù„Ø¹Ø§Ù‚Ù„ Ø¹Ø¨Ø± Ø«ÙˆØ±Ø§Øª Ø§Ù„Ø¥Ø¯Ø±Ø§Ùƒ ÙˆØ§Ù„Ø²Ø±Ø§Ø¹Ø© ÙˆØ§Ù„Ø¹Ù„Ù…ØŒ ÙˆØªØ£Ø«ÙŠØ± Ø§Ù„Ù†Ø¸Ù… Ø§Ù„Ø§Ù‚ØªØµØ§Ø¯ÙŠØ© ÙˆØ§Ù„Ø£Ø³Ø§Ø·ÙŠØ± Ø§Ù„Ù…Ø´ØªØ±ÙƒØ©.",
            "Ø£Ø­Ø¯ Ø£ÙƒØ«Ø± Ø§Ù„ÙƒØªØ¨ Ø§Ù„ÙÙƒØ±ÙŠØ© Ù…Ø¨ÙŠØ¹Ø§Ù‹ ÙˆØªØ£Ø«ÙŠØ±Ø§Ù‹ ÙÙŠ Ø§Ù„Ø¹Ø§Ù„Ù… Ø¨ØªØ±Ø¬Ù…Ø© Ø¹Ø±Ø¨ÙŠØ© Ø±ØµÙŠÙ†Ø© ÙˆÙ…Ù…ØªØ¹Ø©.",
            "ÙƒØªØ§Ø¨ Ø§Ø³ØªØ«Ù†Ø§Ø¦ÙŠ ÙŠÙ…Ù†Ø­Ùƒ Ù†Ø¸Ø±Ø© Ø¨Ø§Ù†ÙˆØ±Ø§Ù…ÙŠØ© Ø´Ø§Ù…Ù„Ø© Ø¹Ù„Ù‰ Ù…ÙˆÙ‚Ø¹ Ø§Ù„Ø¥Ù†Ø³Ø§Ù† ÙÙŠ Ø§Ù„ÙƒÙˆÙ† ÙˆØ§Ù„ØªØ§Ø±ÙŠØ®.",
            false, true, 27.00m, 42, "/images/books/sapiens.svg", cId, "Arabic", 2018),

        CreateBook("The Diary of a Young Girl", "Anne Frank", "B.M. Mooyaart", "Bantam", "Hardcover (Clothbound)",
            "978-0553296983", 283, 4.88, 6700, "Historical Human Testament",
            "Discovered in the attic where she spent the last years of her life, Anne Frank's remarkable diary has become a world classic and an enduring symbol of human dignity against tyranny.",
            "A luminous, heartbreaking testament to the indestructible resilience of youth and hope.",
            "Deeply intimate, profoundly honest, and among history's most moving personal chronicles.",
            false, false, 16.00m, 35, "/images/books/the-diary-of-a-young-girl.jpg", cId, "English", 1947),

        CreateBook("Ø¹Ø¨Ù‚Ø±ÙŠØ© Ù…Ø­Ù…Ø¯", "Ø¹Ø¨Ø§Ø³ Ù…Ø­Ù…ÙˆØ¯ Ø§Ù„Ø¹Ù‚Ø§Ø¯", null, "Ø¯Ø§Ø± Ù†Ù‡Ø¶Ø© Ù…ØµØ±", "Hardcover",
            "978-9771424109", 240, 4.95, 6200, "Ø³Ù„Ø³Ù„Ø© Ø§Ù„Ø¹Ø¨Ù‚Ø±ÙŠØ§Øª Ø§Ù„Ø®Ø§Ù„Ø¯Ø©",
            "Ø¯Ø±Ø§Ø³Ø© Ù†ÙØ³ÙŠØ© ÙˆØ£Ø¯Ø¨ÙŠØ© ÙØ°Ø© ØªØ­Ù„Ù„ Ø§Ù„Ø³Ù…Ø§Øª Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ© ÙˆØ§Ù„Ù‚ÙŠØ§Ø¯ÙŠØ© ÙˆØ§Ù„Ø®Ù„Ù‚ÙŠØ© Ø§Ù„Ø¹Ø¸Ù…Ù‰ ÙÙŠ Ø´Ø®ØµÙŠØ© Ø§Ù„Ù†Ø¨ÙŠ Ù…Ø­Ù…Ø¯ ØµÙ„Ù‰ Ø§Ù„Ù„Ù‡ Ø¹Ù„ÙŠÙ‡ ÙˆØ³Ù„Ù… ÙƒÙ‚Ø§Ø¦Ø¯ ÙˆÙ…ØµÙ„Ø­ ÙˆØ¥Ù†Ø³Ø§Ù†.",
            "Ù‚Ù…Ø© Ø§Ù„Ø¨ÙŠØ§Ù† Ø§Ù„Ø¹Ù‚Ø§Ø¯ÙŠ Ø§Ù„Ø±ØµÙŠÙ† ÙÙŠ ØªØ­Ù„ÙŠÙ„ Ø§Ù„Ø´Ø®ØµÙŠØ§Øª Ø§Ù„ØªØ§Ø±ÙŠØ®ÙŠØ© Ø§Ù„ÙƒØ¨Ø±Ù‰ Ø¨Ø¹ÙŠÙ† Ø§Ù„Ø¨Ø§Ø­Ø« Ø§Ù„Ù…Ù†ØµÙ.",
            "ØªØ­ÙØ© ÙÙƒØ±ÙŠØ© ÙˆØ£Ø¯Ø¨ÙŠØ© Ø´Ø§Ù…Ø®Ø© ØªØ¨Ø±Ø² Ø¹Ù…Ù‚ Ø§Ù„Ø¨ØµÙŠØ±Ø© ÙˆØ§Ù„ØªØ­Ù„ÙŠÙ„ Ø§Ù„Ø³ÙŠÙƒÙˆÙ„ÙˆØ¬ÙŠ Ø§Ù„Ø¯Ù‚ÙŠÙ‚.",
            false, true, 15.00m, 45, "/images/books/al-aaqil.svg", cId, "Arabic", 1942),

        CreateBook("Guns, Germs, and Steel", "Jared Diamond", null, "W.W. Norton & Company", "Paperback",
            "978-0393354324", 528, 4.77, 4900, "Pulitzer Prize Winner",
            "A ground-breaking exploration into why Eurasians conquered or displaced Native Americans, Africans, and Australians, based on geography, agriculture, and epidemiology.",
            "A monumental work that demolishes racial theories of history through scientific geography.",
            "Fascinating and sweeping; an intellectual journey that reshapes your understanding of civilizations.",
            false, false, 24.00m, 30, "/images/books/guns-germs-and-steel.jpg", cId, "English", 1997),

        CreateBook("Ø±Ø­Ù„ØªÙŠ Ù…Ù† Ø§Ù„Ø´Ùƒ Ø¥Ù„Ù‰ Ø§Ù„Ø¥ÙŠÙ…Ø§Ù†", "Ø¯. Ù…ØµØ·ÙÙ‰ Ù…Ø­Ù…ÙˆØ¯", null, "Ø¯Ø§Ø± Ø£Ø®Ø¨Ø§Ø± Ø§Ù„ÙŠÙˆÙ…", "Paperback",
            "978-9770800652", 144, 4.89, 7800, "Ø®ÙˆØ§Ø·Ø± ÙÙƒØ±ÙŠØ© ÙˆÙÙ„Ø³ÙÙŠØ©",
            "Ù…Ø­Ø·Ø§Øª ÙÙƒØ±ÙŠØ© ÙˆØ¹Ù„Ù…ÙŠØ© ÙˆØ«ÙŠÙ‚Ø© Ø®Ø§Ø¶Ù‡Ø§ Ø§Ù„Ù…ÙÙƒØ± Ø¯. Ù…ØµØ·ÙÙ‰ Ù…Ø­Ù…ÙˆØ¯ Ø¹Ù„Ù‰ Ù…Ø¯Ø§Ø± Ø«Ù„Ø§Ø«ÙŠÙ† Ø¹Ø§Ù…Ø§Ù‹ Ø¨Ø­Ø«Ø§Ù‹ Ø¹Ù† Ø§Ù„Ø­Ù‚ÙŠÙ‚Ø© ÙˆØ§Ù„ÙŠÙ‚ÙŠÙ† Ø§Ù„Ø¥ÙŠÙ…Ø§Ù†ÙŠ Ø¹Ø¨Ø± Ø£Ø¯Ù„Ø© Ø§Ù„Ø¹Ù„Ù… ÙˆØ§Ù„ÙƒÙˆÙ†.",
            "Ø£Ø´Ù‡Ø± ÙƒØªØ¨ Ø§Ù„Ø¯ÙƒØªÙˆØ± Ù…ØµØ·ÙÙ‰ Ù…Ø­Ù…ÙˆØ¯ Ø§Ù„ÙÙƒØ±ÙŠØ© Ø§Ù„ØªÙŠ Ø³Ø§Ù‡Ù…Øª ÙÙŠ ØªØµØ­ÙŠØ­ Ù…ÙØ§Ù‡ÙŠÙ… Ø£Ø¬ÙŠØ§Ù„ Ù…Ù† Ø§Ù„Ø´Ø¨Ø§Ø¨.",
            "Ø£Ø³Ù„ÙˆØ¨ ÙÙ„Ø³ÙÙŠ ÙˆØ¹Ù„Ù…ÙŠ Ø¨Ø¯ÙŠØ¹ ÙŠØ²Ø§ÙˆØ¬ Ø¨ÙŠÙ† Ø§Ù„Ø¹Ù‚Ù„ ÙˆØ§Ù„Ù‚Ù„Ø¨ ÙÙŠ Ø±Ø­Ù„Ø© Ø§Ù„Ø¥ÙŠÙ…Ø§Ù† Ø§Ù„ØµØ§Ø¯Ù‚.",
            false, true, 13.00m, 50, "/images/books/al-aaqil.svg", cId, "Arabic", 1970),

        CreateBook("Ù…Ù‚Ø¯Ù…Ø© Ø§Ø¨Ù† Ø®Ù„Ø¯ÙˆÙ†", "Ø§Ø¨Ù† Ø®Ù„Ø¯ÙˆÙ†", null, "Ø¯Ø§Ø± Ø¥Ø­ÙŠØ§Ø¡ Ø§Ù„ØªØ±Ø§Ø« Ø§Ù„Ø¹Ø±Ø¨ÙŠ", "Hardcover Archival",
            "978-9953429380", 650, 4.98, 4300, "ØªØ£Ø³ÙŠØ³ Ø¹Ù„Ù… Ø§Ù„Ø§Ø¬ØªÙ…Ø§Ø¹ ÙˆØ§Ù„ØªØ§Ø±ÙŠØ®",
            "Ø§Ù„Ø£Ø«Ø± Ø§Ù„Ù…Ø¹Ø±ÙÙŠ Ø§Ù„Ø±Ø§Ø¦Ø¯ Ø¹Ø§Ù„Ù…ÙŠØ§Ù‹ ÙÙŠ ØªØ£Ø³ÙŠØ³ ÙÙ„Ø³ÙØ© Ø§Ù„ØªØ§Ø±ÙŠØ® ÙˆØ¹Ù„Ù… Ø§Ù„Ø§Ø¬ØªÙ…Ø§Ø¹ ÙˆØ§Ù„Ø¹Ù…Ø±Ø§Ù† Ø§Ù„Ø¨Ø´Ø±ÙŠ ÙˆØ·Ø¨Ø§Ø¦Ø¹ Ø§Ù„Ø¯ÙˆÙ„ ÙˆÙ†Ø¸Ø±ÙŠØ§Øª ØµØ¹ÙˆØ¯ ÙˆØ³Ù‚ÙˆØ· Ø§Ù„Ø­Ø¶Ø§Ø±Ø§Øª.",
            "Ø£Ø¹Ø¸Ù… Ø¯Ø±Ø§Ø³Ø© ÙÙƒØ±ÙŠØ© ÙˆØ§Ø¬ØªÙ…Ø§Ø¹ÙŠØ© Ø£Ù†ØªØ¬ØªÙ‡Ø§ Ø§Ù„Ø­Ø¶Ø§Ø±Ø© Ø§Ù„Ø¥Ø³Ù„Ø§Ù…ÙŠØ© ÙˆØ£Ø´Ø§Ø¯Øª Ø¨Ù‡Ø§ Ø§Ù„Ø£ÙƒØ§Ø¯ÙŠÙ…ÙŠØ§Øª Ø§Ù„Ø¹Ø§Ù„Ù…ÙŠØ©.",
            "Ù…Ø±Ø¬Ø¹ Ø®Ø§Ù„Ø¯ Ù„Ø§ ØºÙ†Ù‰ Ø¹Ù†Ù‡ Ù„ÙÙ‡Ù… Ø·Ø¨Ø§Ø¦Ø¹ Ø§Ù„Ø´Ø¹ÙˆØ¨ ÙˆÙ‚ÙˆØ§Ù†ÙŠÙ† Ø§Ù„Ø³ÙŠØ§Ø³Ø© ÙˆØ§Ù„Ø§Ø¬ØªÙ…Ø§Ø¹ Ø§Ù„Ø¨Ø´Ø±ÙŠ.",
            false, true, 35.00m, 25, "/images/books/al-aaqil.svg", cId, "Arabic", 1377),

        CreateBook("Steve Jobs", "Walter Isaacson", null, "Simon & Schuster", "Hardcover",
            "978-1451648539", 656, 4.86, 6100, "The Exclusive Biography",
            "Based on more than forty interviews with Jobs conducted over two years, Isaacson tells the astonishing story of the roller-coaster life and searingly intense personality of a creative entrepreneur.",
            "An unvarnished, masterfully reported portrait of a visionary who transformed digital culture.",
            "A gripping case study in creative obsession, uncompromising design, and flawed humanity.",
            false, false, 28.00m, 32, "/images/books/a-brief-history-of-time-ar.jpg", cId, "English", 2011),

        CreateBook("Ø³ØªÙŠÙ Ø¬ÙˆØ¨Ø²", "ÙˆØ§Ù„ØªØ± Ø¥ÙŠØ²Ø§ÙƒØ³ÙˆÙ†", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Hardcover",
            "978-6035032543", 670, 4.85, 3800, "Ø§Ù„Ø³ÙŠØ±Ø© Ø§Ù„Ø°Ø§ØªÙŠØ© Ø§Ù„Ù…Ø¹ØªÙ…Ø¯Ø©",
            "Ø§Ù„Ø³ÙŠØ±Ø© Ø§Ù„Ø±Ø³Ù…ÙŠØ© Ø§Ù„Ø´Ø§Ù…Ù„Ø© Ø§Ù„ØªÙŠ ØªØ±ØµØ¯ Ù…Ø³ÙŠØ±Ø© Ø§Ù„Ø¹Ø¨Ù‚Ø±ÙŠ Ø³ØªÙŠÙ Ø¬ÙˆØ¨Ø² Ù…Ø¤Ø³Ø³ Ø¢Ø¨Ù„ ÙˆØ«ÙˆØ±ØªÙ‡ ÙÙŠ Ø¹ÙˆØ§Ù„Ù… Ø§Ù„Ø­ÙˆØ§Ø³ÙŠØ¨ ÙˆØ§Ù„Ù…ÙˆØ³ÙŠÙ‚Ù‰ ÙˆØ§Ù„Ù‡ÙˆØ§ØªÙ Ø§Ù„Ø°ÙƒÙŠØ© ÙˆØ§Ù„ØªØµÙ…ÙŠÙ….",
            "ØªØ±Ø¬Ù…Ø© Ø¹Ø±Ø¨ÙŠØ© ÙØ§Ø®Ø±Ø© Ù„Ø³ÙŠØ±Ø© Ù…Ù„Ù‡Ù…Ø© ØªØ¬Ù…Ø¹ Ø¨ÙŠÙ† Ø§Ù„Ø´ØºÙ ÙˆØ§Ù„Ø§Ø¨ØªÙƒØ§Ø± ÙˆØ§Ù„ØµØ±Ø§Ù…Ø© Ø§Ù„ÙÙ†ÙŠØ©.",
            "Ø¯Ø±Ø³ Ø§Ø³ØªØ«Ù†Ø§Ø¦ÙŠ ÙÙŠ Ø§Ù„Ø¥ØµØ±Ø§Ø± Ø¹Ù„Ù‰ Ø§Ù„ØªÙ…ÙŠØ² ÙˆØµÙ†Ø§Ø¹Ø© Ø§Ù„Ù…Ø³ØªÙ‚Ø¨Ù„ Ø¨Ø¬Ø±Ø£Ø© Ù„Ø§ ØªÙ„ÙŠÙ†.",
            false, false, 28.00m, 28, "/images/books/steve-jobs.svg", cId, "Arabic", 2012),

        CreateBook("The Silk Roads: A New History", "Peter Frankopan", null, "Bloomsbury Publishing", "Paperback",
            "978-1408839997", 656, 4.84, 4200, "A Major Reassessment",
            "A breathtaking major history of the world that reorients our geopolitical perspective toward the East, where civilizations, religions, and empires arose along ancient trading routes.",
            "A rare book that genuinely alters your understanding of world history and global economic roots.",
            "Vibrant, impeccably researched, and dazzlingly written across vast geographies and centuries.",
            false, false, 26.00m, 30, "/images/books/steve-jobs-ar.jpg", cId, "English", 2015),

        CreateBook("Ø·ÙˆÙ‚ Ø§Ù„Ø­Ù…Ø§Ù…Ø© ÙÙŠ Ø§Ù„Ø£Ù„ÙØ© ÙˆØ§Ù„Ø£Ù„Ø§Ù", "Ø§Ø¨Ù† Ø­Ø²Ù… Ø§Ù„Ø£Ù†Ø¯Ù„Ø³ÙŠ", null, "Ø¯Ø§Ø± Ø§Ù„ÙƒØªØ¨ Ø§Ù„Ø¹Ù„Ù…ÙŠØ©", "Hardcover (Clothbound)",
            "978-2745104274", 280, 4.85, 3100, "ØªØ±Ø§Ø« Ø§Ù„Ø£Ø¯Ø¨ Ø§Ù„Ø£Ù†Ø¯Ù„Ø³ÙŠ",
            "Ø¯Ø±Ø§Ø³Ø© Ù†ÙØ³ÙŠØ© ÙˆØ£Ø¯Ø¨ÙŠØ© Ø±Ù‚ÙŠÙ‚Ø© ØµØ§ØºÙ‡Ø§ Ø§Ù„Ø¥Ù…Ø§Ù… Ø§Ø¨Ù† Ø­Ø²Ù… ÙÙŠ Ø·Ù„ÙŠØ·Ù„Ø©ØŒ Ù…Ø­Ù„Ù„Ø§Ù‹ Ù…Ø§Ù‡ÙŠØ© Ø§Ù„Ø­Ø¨ ÙˆØ£Ø¹Ø±Ø§Ø¶Ù‡ ÙˆØ¹Ù„Ø§Ù…Ø§ØªÙ‡ ÙˆÙˆÙØ§Ø¡ Ø§Ù„Ù…Ø­Ø¨ÙŠÙ† Ø¨Ø£Ø³Ù„ÙˆØ¨ Ù†Ø«Ø±ÙŠ ÙˆØ´Ø¹Ø±ÙŠ Ø£Ù†Ø¯Ù„Ø³ÙŠ Ø±Ø§Ø¦Ø¹.",
            "Ø£Ø¬Ù…Ù„ Ù…Ø§ ÙƒÙØªØ¨ ÙÙŠ Ø§Ù„ØªØ±Ø§Ø« Ø§Ù„Ø¹Ø±Ø¨ÙŠ Ø§Ù„ÙƒÙ„Ø§Ø³ÙŠÙƒÙŠ Ø¹Ù† ÙÙ„Ø³ÙØ© Ø§Ù„Ù…ÙˆØ¯Ø© ÙˆØ·Ø¨Ø§Ø¦Ø¹ Ø§Ù„Ù‚Ù„ÙˆØ¨.",
            "ÙƒØªØ§Ø¨ ÙŠÙÙŠØ¶ Ø¨Ø§Ù„Ø±Ù‚Ø© ÙˆØ§Ù„Ø¹ÙØ© ÙˆØ§Ù„ØªØ­Ù„ÙŠÙ„ Ø§Ù„Ù†ÙØ³ÙŠ Ø§Ù„Ø¨Ø§Ø±Ø¹ Ù„Ø¹ÙˆØ§Ø·Ù Ø§Ù„Ù†ÙØ³ Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ©.",
            false, false, 18.00m, 35, "/images/books/steve-jobs.svg", cId, "Arabic", 1022),

        CreateBook("Ø­ÙŠØ§Ø© ÙÙŠ Ø§Ù„Ø¥Ø¯Ø§Ø±Ø©", "ØºØ§Ø²ÙŠ Ø¹Ø¨Ø¯ Ø§Ù„Ø±Ø­Ù…Ù† Ø§Ù„Ù‚ØµÙŠØ¨ÙŠ", null, "Ø§Ù„Ù…Ø¤Ø³Ø³Ø© Ø§Ù„Ø¹Ø±Ø¨ÙŠØ© Ù„Ù„Ø¯Ø±Ø§Ø³Ø§Øª ÙˆØ§Ù„Ù†Ø´Ø±", "Paperback",
            "978-9953441580", 360, 4.94, 5800, "Ø³ÙŠØ±Ø© Ø¥Ø¯Ø§Ø±ÙŠØ© ÙˆØªÙ†Ù…ÙˆÙŠØ© Ø±Ø§Ø¦Ø¯Ø©",
            "Ø³ÙŠØ±Ø© Ø¥Ø¯Ø§Ø±ÙŠØ© Ø«Ø±ÙŠØ© ÙŠØ³Ø¬Ù„ ÙÙŠÙ‡Ø§ Ø§Ù„Ø¯ÙƒØªÙˆØ± ØºØ§Ø²ÙŠ Ø§Ù„Ù‚ØµÙŠØ¨ÙŠ ØªØ¬Ø§Ø±Ø¨Ù‡ ÙˆÙ…ÙˆØ§Ù‚ÙÙ‡ ÙÙŠ Ø§Ù„ÙˆØ²Ø§Ø±Ø§Øª ÙˆØ§Ù„Ù…Ø¤Ø³Ø³Ø§Øª Ø§Ù„Ø¯Ø¨Ù„ÙˆÙ…Ø§Ø³ÙŠØ©ØŒ Ù…Ù‚Ø¯Ù…Ø§Ù‹ Ø¯Ø±ÙˆØ³Ø§Ù‹ Ø¨Ù„ÙŠØºØ© ÙÙŠ Ø§Ù„ØªÙ†Ù…ÙŠØ© ÙˆØ§Ù„Ù†Ø²Ø§Ù‡Ø© ÙˆØ§Ù„Ù‚ÙŠØ§Ø¯Ø©.",
            "Ø§Ù„ÙƒØªØ§Ø¨ Ø§Ù„Ø¥Ø¯Ø§Ø±ÙŠ Ø§Ù„Ø¹Ø±Ø¨ÙŠ Ø§Ù„Ø£ÙƒØ«Ø± Ø¥Ù„Ù‡Ø§Ù…Ø§Ù‹ ÙˆØ´Ù‡Ø±Ø© ÙÙŠ Ø§Ù„Ø¹Ù‚ÙˆØ¯ Ø§Ù„Ø£Ø®ÙŠØ±Ø© Ø¨Ø£Ø³Ù„ÙˆØ¨ Ø£Ø¯Ø¨ÙŠ Ø³Ø§Ø®Ø± ÙˆØ¹Ù…ÙŠÙ‚.",
            "Ø¯Ù„ÙŠÙ„ Ù‚ÙŠØ§Ø¯ÙŠ Ø±Ø§Ø¦Ø¹ ÙŠØ¬Ù…Ø¹ Ø¨ÙŠÙ† Ø§Ù„Ø­ÙƒÙ…Ø© Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ© ÙˆØ§Ù„Ø®Ø¨Ø±Ø© Ø§Ù„Ø¹Ù…Ù„ÙŠØ© ÙˆØ§Ù„ÙˆØ·Ù†ÙŠØ© Ø§Ù„ØµØ§Ø¯Ù‚Ø©.",
            false, true, 21.00m, 40, "/images/books/steve-jobs.svg", cId, "Arabic", 1998),

        CreateBook("A Short History of Nearly Everything", "Bill Bryson", null, "Broadway Books", "Paperback",
            "978-0767908184", 544, 4.88, 5900, "Science Popularization Masterpiece",
            "Bill Bryson confronts his greatest challenge: explaining how we got from there, being nothing at all, to here, being us, exploring geology, physics, biology, and the cosmos.",
            "Witty, immensely accessible, and bursting with delightful historical and scientific curiosities.",
            "Bryson makes the hardest sciences feel as exhilarating and entertaining as a great adventure novel.",
            false, false, 23.00m, 35, "/images/books/the-muqaddimah-ibn-khaldun.jpg", cId, "English", 2003),

        CreateBook("ØªØ§Ø±ÙŠØ® Ù…ÙˆØ¬Ø² Ù„Ù„Ø²Ù…Ø§Ù†", "Ø³ØªÙŠÙÙ† Ù‡ÙˆÙƒÙŠÙ†Øº", "Ø¯. Ù…ØµØ·ÙÙ‰ Ø¥Ø¨Ø±Ø§Ù‡ÙŠÙ… ÙÙ‡Ù…ÙŠ", "Ø§Ù„Ù‡ÙŠØ¦Ø© Ø§Ù„Ù…ØµØ±ÙŠØ© Ø§Ù„Ø¹Ø§Ù…Ø© Ù„Ù„ÙƒØªØ§Ø¨", "Paperback",
            "978-9770123560", 260, 4.87, 4100, "Ù…Ù† Ø§Ù„Ø§Ù†ÙØ¬Ø§Ø± Ø§Ù„Ø¹Ø¸ÙŠÙ… Ø¥Ù„Ù‰ Ø§Ù„Ø«Ù‚ÙˆØ¨ Ø§Ù„Ø³ÙˆØ¯Ø§Ø¡",
            "Ø´Ø±Ø­ Ù…Ø¨Ø³Ø· ÙˆÙ…Ø¨Ù‡Ø± ÙŠÙ‚Ø¯Ù…Ù‡ Ø¹Ø§Ù„Ù… Ø§Ù„ÙÙŠØ²ÙŠØ§Ø¡ Ø§Ù„ÙÙ„ÙƒÙŠØ© Ø³ØªÙŠÙÙ† Ù‡ÙˆÙƒÙŠÙ†Øº Ø­ÙˆÙ„ Ù†Ø´Ø£Ø© Ø§Ù„ÙƒÙˆÙ† ÙˆØ§Ù„Ø«Ù‚ÙˆØ¨ Ø§Ù„Ø³ÙˆØ¯Ø§Ø¡ ÙˆØ³Ù‡Ù… Ø§Ù„Ø²Ù…Ø§Ù† ÙˆÙ†Ø¸Ø±ÙŠØ© Ø§Ù„Ù†Ø³Ø¨ÙŠØ© ÙˆÙ…ÙŠÙƒØ§Ù†ÙŠÙƒØ§ Ø§Ù„ÙƒÙ….",
            "Ø§Ù„Ø¹Ù…Ù„ Ø§Ù„Ø¹Ù„Ù…ÙŠ Ø§Ù„ÙƒÙ„Ø§Ø³ÙŠÙƒÙŠ Ø§Ù„Ø°ÙŠ ÙØªØ­ Ø£Ø¨ÙˆØ§Ø¨ Ø£Ø³Ø±Ø§Ø± Ø§Ù„ÙÙŠØ²ÙŠØ§Ø¡ Ø§Ù„ÙƒÙˆÙ†ÙŠØ© Ù„Ø¹Ø§Ù…Ø© Ø§Ù„Ù‚Ø±Ø§Ø¡ Ø­ÙˆÙ„ Ø§Ù„Ø¹Ø§Ù„Ù….",
            "ØªØ±Ø¬Ù…Ø© Ø¹Ù„Ù…ÙŠØ© Ù…ØªÙ‚Ù†Ø© ØªÙ‚Ø±Ø¨ Ø£Ø­Ø¯Ø« Ù†Ø¸Ø±ÙŠØ§Øª Ø§Ù„ÙÙŠØ²ÙŠØ§Ø¡ Ø§Ù„ÙƒÙˆÙ†ÙŠØ© Ø¨Ø£Ø³Ù„ÙˆØ¨ Ø´Ø§Ø¦Ù‚ ÙˆØ³Ù„Ø³.",
            false, false, 17.00m, 35, "/images/books/steve-jobs.svg", cId, "Arabic", 1990)
    };

    // 7. BUSINESS & FINANCE (14 books)
    private static List<Product> GetBusinessFinanceBooks(int cId) => new()
    {
        CreateBook("Rich Dad Poor Dad", "Robert T. Kiyosaki", null, "Plata Publishing", "Paperback",
            "978-1612680194", 336, 4.83, 8900, "Personal Finance Classic",
            "The story of Robert Kiyosaki growing up with two dads: his real father and the father of his best friend, his rich dad, teaching fundamental lessons on assets, cashflow, and financial literacy.",
            "The undisputed gateway text that liberated millions from the modern corporate rat race.",
            "Simple, provocative, and immensely effective at clarifying how money truly operates.",
            false, true, 21.00m, 50, "/images/books/the-psychology-of-money.jpg", cId, "English", 1997),

        CreateBook("Ø§Ù„Ø£Ø¨ Ø§Ù„ØºÙ†ÙŠ ÙˆØ§Ù„Ø£Ø¨ Ø§Ù„ÙÙ‚ÙŠØ±", "Ø±ÙˆØ¨Ø±Øª ÙƒÙŠÙˆØ³Ø§ÙƒÙŠ", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Paperback",
            "978-9960761268", 350, 4.82, 6200, "Ø¯Ù„ÙŠÙ„Ùƒ Ù„Ù„Ø«Ù‚Ø§ÙØ© Ø§Ù„Ù…Ø§Ù„ÙŠØ©",
            "ÙƒØªØ§Ø¨ Ø§Ù„ØªØ«Ù‚ÙŠÙ Ø§Ù„Ù…Ø§Ù„ÙŠ Ø§Ù„Ø£ÙƒØ«Ø± Ø´Ù‡Ø±Ø© Ø¹Ø§Ù„Ù…ÙŠØ§Ù‹ ÙŠØ´Ø±Ø­ Ø§Ù„ÙØ§Ø±Ù‚ Ø§Ù„Ø¬ÙˆÙ‡Ø±ÙŠ Ø¨ÙŠÙ† Ø§Ù„Ø£ØµÙˆÙ„ ÙˆØ§Ù„Ø®ØµÙˆÙ… ÙˆÙƒÙŠÙÙŠØ© ØªØ­Ù‚ÙŠÙ‚ Ø§Ù„Ø§Ø³ØªÙ‚Ù„Ø§Ù„ Ø§Ù„Ù…Ø§Ù„ÙŠ ÙˆØ¨Ù†Ø§Ø¡ Ø§Ù„Ø«Ø±ÙˆØ©.",
            "Ø§Ù„Ù…Ø±Ø¬Ø¹ Ø§Ù„Ù…Ø§Ù„ÙŠ Ø§Ù„ÙƒÙ„Ø§Ø³ÙŠÙƒÙŠ Ø§Ù„Ø°ÙŠ Ø£Ø­Ø¯Ø« Ø«ÙˆØ±Ø© ÙÙŠ Ø§Ù„ÙˆØ¹ÙŠ Ø§Ù„Ù…Ø§Ù„ÙŠ Ù„Ø±ÙˆØ§Ø¯ Ø§Ù„Ø£Ø¹Ù…Ø§Ù„ ÙˆØ§Ù„Ø´Ø¨Ø§Ø¨.",
            "Ø£Ø³Ù„ÙˆØ¨ Ù‚ØµØµÙŠ Ø¨Ø³ÙŠØ· ÙˆÙˆØ§Ù‚Ø¹ÙŠ ÙŠÙÙƒÙƒ Ø§Ù„Ù…ÙØ§Ù‡ÙŠÙ… Ø§Ù„Ù…ØºÙ„ÙˆØ·Ø© Ø­ÙˆÙ„ Ø§Ù„ÙˆØ¸ÙŠÙØ© ÙˆØ§Ù„Ø§Ø³ØªØ«Ù…Ø§Ø±.",
            false, true, 20.00m, 45, "/images/books/steve-jobs.svg", cId, "Arabic", 2005),

        CreateBook("The Psychology of Money", "Morgan Housel", null, "Harriman House", "Hardcover",
            "978-0857197689", 256, 4.91, 7400, "Timeless Lessons on Wealth",
            "Doing well with money isn't necessarily about what you know. It's about how you behave. Morgan Housel shares 19 short stories exploring the strange ways people think about money.",
            "The smartest, most lucid and humane finance book published in the twenty-first century.",
            "Wise, unpretentious, and deeply insightful on human ego, risk, and true independence.",
            false, true, 22.50m, 45, "/images/books/rich-dad-poor-dad.jpg", cId, "English", 2020),

        CreateBook("Ø³ÙŠÙƒÙˆÙ„ÙˆØ¬ÙŠØ© Ø§Ù„Ù…Ø§Ù„", "Ù…ÙˆØ±ØºØ§Ù† Ù‡Ø§ÙˆØ³Ù„", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Paperback",
            "978-6035039238", 270, 4.90, 5100, "Ø¯Ø±ÙˆØ³ Ø®Ø§Ù„Ø¯Ø© ÙÙŠ Ø§Ù„Ø«Ø±ÙˆØ© ÙˆØ§Ù„Ø³Ø¹Ø§Ø¯Ø©",
            "ØªØ³Ø¹Ø© Ø¹Ø´Ø± ÙØµÙ„Ø§Ù‹ ØªØ³ØªÙƒØ´Ù Ø§Ù„Ø³Ù„ÙˆÙƒÙŠØ§Øª Ø§Ù„Ø¨Ø´Ø±ÙŠØ© ÙˆØ§Ù„Ø£ÙˆÙ‡Ø§Ù… Ø§Ù„Ù†ÙØ³ÙŠØ© Ø§Ù„ØªÙŠ ØªØ­ÙƒÙ… Ù‚Ø±Ø§Ø±Ø§ØªÙ†Ø§ Ø§Ù„Ù…Ø§Ù„ÙŠØ©ØŒ ÙˆÙƒÙŠÙ ÙŠÙ‚ÙˆØ¯ Ø§Ù„ØªÙˆØ§Ø¶Ø¹ ÙˆØ§Ù„ØµØ¨Ø± Ø¥Ù„Ù‰ Ø§Ù„Ø£Ù…Ø§Ù† Ø§Ù„Ù…Ø§Ù„ÙŠ Ø§Ù„Ø­Ù‚ÙŠÙ‚ÙŠ.",
            "Ø£ÙØ¶Ù„ ÙƒØªØ§Ø¨ Ø­Ø¯ÙŠØ« ÙÙŠ ÙÙ‡Ù… Ø³ÙŠÙƒÙˆÙ„ÙˆØ¬ÙŠØ© Ø§Ù„Ø§Ø³ØªØ«Ù…Ø§Ø± ÙˆØ§Ù„ØªØ¹Ø§Ù…Ù„ Ø§Ù„Ø­ÙƒÙŠÙ… Ù…Ø¹ Ø§Ù„Ø«Ø±ÙˆØ© ÙˆØ§Ù„Ø²Ù…Ù†.",
            "Ø£ÙÙƒØ§Ø± Ø¬ÙˆÙ‡Ø±ÙŠØ© Ø¹Ù…ÙŠÙ‚Ø© Ù…ÙƒØªÙˆØ¨Ø© Ø¨Ù„ØºØ© Ø³Ø±Ø¯ÙŠØ© Ù…Ù…ØªØ¹Ø© ØªÙ„Ø§Ø¦Ù… Ø§Ù„Ù…Ø¨ØªØ¯Ø¦ ÙˆØ§Ù„Ù…Ø³ØªØ«Ù…Ø± Ø§Ù„Ù…Ø­ØªØ±Ù.",
            false, true, 22.00m, 40, "/images/books/steve-jobs.svg", cId, "Arabic", 2021),

        CreateBook("Zero to One", "Peter Thiel", "Blake Masters", "Crown Business", "Hardcover",
            "978-0804139298", 224, 4.76, 5100, "Notes on Startups",
            "If you want to build a better future, you must believe in secrets. PayPal co-founder Peter Thiel shows how we can find singular ways to create new technological monopolies from zero to one.",
            "A contrarian, intensely sharp operational guide to genuine innovation and category creation.",
            "Challenges consensus thinking and inspires creators to build monopoly value through uniqueness.",
            false, false, 19.50m, 35, "/images/books/zero-to-one.jpg", cId, "English", 2014),

        CreateBook("Ù…Ù† Ø§Ù„ØµÙØ± Ø¥Ù„Ù‰ Ø§Ù„ÙˆØ§Ø­Ø¯", "Ø¨ÙŠØªØ± Ø«ÙŠÙ„", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Paperback",
            "978-6035035315", 240, 4.75, 3400, "ÙƒÙŠÙ ØªØ¨Ù†ÙŠ Ø§Ù„Ù…Ø³ØªÙ‚Ø¨Ù„",
            "ÙŠÙ‚Ø¯Ù… Ø§Ù„Ù…Ø³ØªØ«Ù…Ø± Ø¨ÙŠØªØ± Ø«ÙŠÙ„ Ø±Ø¤ÙŠØ© ØºÙŠØ± Ù…Ø£Ù„ÙˆÙØ© Ù„Ø±ÙŠØ§Ø¯Ø© Ø§Ù„Ø£Ø¹Ù…Ø§Ù„ ÙˆØ§Ù„Ø§Ø¨ØªÙƒØ§Ø± Ø§Ù„ØªÙƒÙ†ÙˆÙ„ÙˆØ¬ÙŠØŒ Ù…ÙˆØ¶Ø­Ø§Ù‹ Ø§Ù„ÙØ§Ø±Ù‚ Ø¨ÙŠÙ† Ø§Ù„Ù†Ø³Ø® ÙˆØ§Ù„ØªÙ‚Ù„ÙŠØ¯ ÙˆØ¨ÙŠÙ† Ø®Ù„Ù‚ Ù…Ù†ØªØ¬ Ø§Ø³ØªØ«Ù†Ø§Ø¦ÙŠ Ø¬Ø¯ÙŠØ¯.",
            "Ø¯Ù„ÙŠÙ„ Ù„Ø§ ØºÙ†Ù‰ Ø¹Ù†Ù‡ Ù„Ù…Ø¤Ø³Ø³ÙŠ Ø§Ù„Ø´Ø±ÙƒØ§Øª Ø§Ù„Ù†Ø§Ø´Ø¦Ø© ÙˆØ±ÙˆØ§Ø¯ Ø§Ù„ØªÙƒÙ†ÙˆÙ„ÙˆØ¬ÙŠØ§ ÙÙŠ Ø§Ù„Ø¹Ø§Ù„Ù… Ø§Ù„Ø¹Ø±Ø¨ÙŠ.",
            "Ø£Ø·Ø±ÙˆØ­Ø§Øª Ø°ÙƒÙŠØ© ØªØ­ÙØ² Ø¹Ù„Ù‰ Ø§Ù„ØªÙÙƒÙŠØ± Ø§Ù„Ù†Ù‚Ø¯ÙŠ ÙˆØµÙ†Ø§Ø¹Ø© Ù‚ÙŠÙ…Ø© Ø­Ù‚ÙŠÙ‚ÙŠØ© ÙÙŠ Ø§Ù„Ø£Ø³ÙˆØ§Ù‚ Ø§Ù„Ù…Ø¹Ø§ØµØ±Ø©.",
            false, false, 19.00m, 30, "/images/books/steve-jobs.svg", cId, "Arabic", 2015),

        CreateBook("The Lean Startup", "Eric Ries", null, "Crown Business", "Hardcover",
            "978-0307887894", 336, 4.74, 4600, "Agile Innovation Framework",
            "Most startups fail. But many of those failures are preventable. The Lean Startup approach fosters companies that are both more capital efficient and leverage human creativity more effectively.",
            "The revolutionary agile blueprint that defined Silicon Valley's iterative methodology.",
            "Indispensable framework for testing assumptions, building MVPs, and pivoting smartly.",
            false, false, 23.00m, 30, "/images/books/the-lean-startup.jpg", cId, "English", 2011),

        CreateBook("Ù„ÙŠÙ† Ø³ØªØ§Ø±Øª Ø£Ø¨", "Ø¥Ø±ÙŠÙƒ Ø±ÙŠØ³", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Paperback",
            "978-6035033724", 340, 4.72, 2900, "Ø±ÙŠØ§Ø¯Ø© Ø§Ù„Ø£Ø¹Ù…Ø§Ù„ Ø§Ù„Ù…Ø±Ù†Ø©",
            "Ù…Ù†Ù‡Ø¬ÙŠØ© Ø§Ù„Ø´Ø±ÙƒØ§Øª Ø§Ù„Ù†Ø§Ø´Ø¦Ø© Ø§Ù„Ù…Ø±Ù†Ø© Ø§Ù„Ù‚Ø§Ø¦Ù…Ø© Ø¹Ù„Ù‰ Ø³Ø±Ø¹Ø© Ø¥Ø·Ù„Ø§Ù‚ Ø§Ù„Ù†Ù…Ø§Ø°Ø¬ Ø§Ù„Ø£ÙˆÙ„ÙŠØ© ÙˆÙ‚ÙŠØ§Ø³ Ø§Ø³ØªØ¬Ø§Ø¨Ø© Ø§Ù„Ø¹Ù…Ù„Ø§Ø¡ ÙˆØ§Ù„ØªØ¹Ù„Ù… Ø§Ù„Ù…Ø³ØªÙ…Ø± Ù„ØªÙ‚Ù„ÙŠÙ„ Ø§Ù„Ù‡Ø¯Ø± Ø§Ù„Ù…Ø§Ù„ÙŠ ÙˆØ§Ù„Ø²Ù…Ù†ÙŠ.",
            "Ø§Ù„Ù…Ø±Ø¬Ø¹ Ø§Ù„Ø£Ù‡Ù… Ù„ØªØ£Ø³ÙŠØ³ ÙˆØ¥Ø¯Ø§Ø±Ø© Ø§Ù„Ù…Ø´Ø§Ø±ÙŠØ¹ Ø§Ù„Ø±ÙŠØ§Ø¯ÙŠØ© Ø¨Ø£Ø¹Ù„Ù‰ Ù‚Ø¯Ø± Ù…Ù† Ø§Ù„Ù…Ø±ÙˆÙ†Ø© ÙˆØ§Ù„ÙƒÙØ§Ø¡Ø©.",
            "ÙŠÙ‚Ø¯Ù… Ø§Ø³ØªØ±Ø§ØªÙŠØ¬ÙŠØ§Øª ÙˆØ§Ø¶Ø­Ø© ÙˆÙ…Ø¬Ø±Ø¨Ø© Ù„Ø§Ø®ØªØ¨Ø§Ø± Ø£ÙÙƒØ§Ø± Ø§Ù„Ù…Ø´Ø§Ø±ÙŠØ¹ ÙˆØªØ­ÙˆÙŠÙ„Ù‡Ø§ Ø¥Ù„Ù‰ Ù†Ø¬Ø§Ø­Ø§Øª Ù…Ø³ØªØ¯Ø§Ù…Ø©.",
            false, false, 22.50m, 28, "/images/books/steve-jobs.svg", cId, "Arabic", 2013),

        CreateBook("Good to Great", "Jim Collins", null, "HarperBusiness", "Hardcover (Clothbound)",
            "978-0066620992", 320, 4.79, 4800, "Why Some Companies Make the Leap",
            "Using rigorous metrics, Jim Collins and his research team identify the definitive determinants of how good companies transform into enduring, elite performers.",
            "The premier management study on disciplined people, disciplined thought, and disciplined action.",
            "A masterclass in level-5 leadership and the flywheel effect that transforms organizations.",
            false, false, 25.00m, 32, "/images/books/the-intelligent-investor.jpg", cId, "English", 2001),

        CreateBook("ÙƒÙŠÙ ØªØ¤Ø«Ø± Ø¹Ù„Ù‰ Ø§Ù„Ø¢Ø®Ø±ÙŠÙ† ÙˆØªÙƒØªØ³Ø¨ Ø§Ù„Ø£ØµØ¯Ù‚Ø§Ø¡", "Ø¯ÙŠÙ„ ÙƒØ§Ø±Ù†ÙŠØ¬ÙŠ", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Paperback",
            "978-9960761251", 310, 4.87, 6500, "ÙÙ† Ø§Ù„ØªÙˆØ§ØµÙ„ Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠ ÙˆØ§Ù„Ù…Ù‡Ù†ÙŠ",
            "Ø§Ù„ÙƒØªØ§Ø¨ Ø§Ù„Ø±Ø§Ø¦Ø¯ ØªØ§Ø±ÙŠØ®ÙŠØ§Ù‹ ÙÙŠ Ø¥ØªÙ‚Ø§Ù† Ù…Ù‡Ø§Ø±Ø§Øª Ø§Ù„Ø¥Ù‚Ù†Ø§Ø¹ ÙˆØ¨Ù†Ø§Ø¡ Ø§Ù„Ø¹Ù„Ø§Ù‚Ø§Øª Ø§Ù„Ø¥ÙŠØ¬Ø§Ø¨ÙŠØ© ÙˆØ§Ù„ØªØ¹Ø§Ù…Ù„ Ø§Ù„Ø¯Ø¨Ù„ÙˆÙ…Ø§Ø³ÙŠ Ø§Ù„Ø­ÙƒÙŠÙ… ÙÙŠ Ø¨ÙŠØ¦Ø§Øª Ø§Ù„Ø¹Ù…Ù„ ÙˆØ§Ù„Ø­ÙŠØ§Ø© Ø§Ù„Ø´Ø®ØµÙŠØ©.",
            "Ø§Ù„Ù…Ø±Ø¬Ø¹ Ø§Ù„Ø®Ø§Ù„Ø¯ Ø§Ù„Ø°ÙŠ Ù„Ø§ ÙŠØ²Ø§Ù„ ÙŠØ´ÙƒÙ„ Ø£Ø³Ø§Ø³ ÙÙ†ÙˆÙ† Ø§Ù„ØªÙØ§ÙˆØ¶ ÙˆØ§Ù„ØªÙˆØ§ØµÙ„ Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠ Ø§Ù„Ù†Ø§Ø¬Ø­.",
            "Ù‚ÙˆØ§Ø¹Ø¯ Ø°Ù‡Ø¨ÙŠØ© Ø³Ù‡Ù„Ø© ÙˆØ¹Ù…ÙŠÙ‚Ø© ØªÙØªØ­ Ø£Ø¨ÙˆØ§Ø¨ Ø§Ù„Ù‚Ù„ÙˆØ¨ ÙˆØªØµÙ†Ø¹ Ø§Ù„Ù†Ø¬Ø§Ø­ Ø§Ù„Ù…Ù‡Ù†ÙŠ ÙˆØ§Ù„Ø´Ø®ØµÙŠ.",
            false, false, 17.00m, 45, "/images/books/steve-jobs.svg", cId, "Arabic", 2002),

        CreateBook("Principles: Life and Work", "Ray Dalio", null, "Simon & Schuster", "Hardcover Archival",
            "978-1501124020", 592, 4.84, 5300, "Systematic Decision Making",
            "Ray Dalio, one of the world's most successful investors, shares the unconventional principles that he developed and refined over forty years at Bridgewater Associates.",
            "A monumental framework for radical truth, radical transparency, and algorithmic decision engineering.",
            "An extraordinary treatise on building resilient organizations and principled personal character.",
            false, false, 29.00m, 28, "/images/books/principles-life-and-work.jpg", cId, "English", 2017),

        CreateBook("The Richest Man in Babylon", "George S. Clason", null, "Signet / Penguin", "Paperback",
            "978-0451205360", 192, 4.85, 5900, "Babylonian Financial Parables",
            "Beloved by millions, this timeless classic holds the secret to all personal wealth through entertaining parables set in ancient Babylon, the cradle of financial wisdom.",
            "A delightful, foundational treasury of financial prudence, saving discipline, and compound wisdom.",
            "Essential financial truths expressed with simple, enduring clarity and warmth.",
            false, false, 15.00m, 40, "/images/books/the-richest-man-in-babylon.jpg", cId, "English", 1926),

        CreateBook("Ø£ØºÙ†Ù‰ Ø±Ø¬Ù„ ÙÙŠ Ø¨Ø§Ø¨Ù„", "Ø¬ÙˆØ±Ø¬ ÙƒÙ„Ø§Ø³ÙˆÙ†", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Ù…ÙƒØªØ¨Ø© Ø¬Ø±ÙŠØ±", "Paperback",
            "978-9960761244", 200, 4.86, 4900, "Ù‚ÙˆØ§Ø¹Ø¯ Ø§Ù„Ø«Ø±ÙˆØ© Ø§Ù„Ø¨Ø§Ø¨Ù„ÙŠØ© Ø§Ù„Ù‚Ø¯ÙŠÙ…Ø©",
            "Ù…Ø¬Ù…ÙˆØ¹Ø© Ø­ÙƒØ§ÙŠØ§Øª Ø±Ù…Ø²ÙŠØ© ØªØ¯ÙˆØ± ÙÙŠ Ø¨Ø§Ø¨Ù„ Ø§Ù„Ù‚Ø¯ÙŠÙ…Ø© ØªØ´Ø±Ø­ Ø§Ù„Ù‚ÙˆØ§Ù†ÙŠÙ† Ø§Ù„Ø³Ø¨Ø¹Ø© Ø§Ù„Ø°Ù‡Ø¨ÙŠØ© Ù„Ø§Ø¯Ø®Ø§Ø± Ø§Ù„Ù…Ø§Ù„ ÙˆØªÙ†Ù…ÙŠØªÙ‡ ÙˆØ­Ù…Ø§ÙŠØªÙ‡ Ù…Ù† Ø§Ù„Ø®Ø³Ø§Ø±Ø© Ø¨Ø­ÙƒÙ…Ø© ÙˆØ¹Ù‚Ù„Ø§Ù†ÙŠØ©.",
            "Ø§Ù„ÙƒØªØ§Ø¨ Ø§Ù„Ù…Ø§Ù„ÙŠ Ø§Ù„ÙƒÙ„Ø§Ø³ÙŠÙƒÙŠ Ø§Ù„Ø£Ø¨Ø³Ø· ÙˆØ§Ù„Ø£ÙƒØ«Ø± Ù†ÙØ¹Ø§Ù‹ Ù„ÙƒÙ„ Ù…Ù† ÙŠØ¨Ø¯Ø£ Ø±Ø­Ù„Ø© Ø§Ù„Ø§Ø³ØªØ«Ù…Ø§Ø± ÙˆØ§Ù„Ø§Ø¯Ø®Ø§Ø±.",
            "Ù†ØµØ§Ø¦Ø­ Ø­ÙƒÙŠÙ…Ø© Ù„Ø§ ØªØ¨Ù„Ù‰ Ø¨Ø§Ù„Ø²Ù…Ù† ØªØ¹Ù„Ù…Ùƒ ÙƒÙŠÙ ØªØ¬Ø¹Ù„ Ø£Ù…ÙˆØ§Ù„Ùƒ ØªØ¹Ù…Ù„ Ù…Ù† Ø£Ø¬Ù„Ùƒ Ø¯Ø§Ø¦Ù…Ø§Ù‹.",
            false, false, 14.50m, 45, "/images/books/steve-jobs.svg", cId, "Arabic", 2003),

        CreateBook("Thinking, Fast and Slow", "Daniel Kahneman", null, "Farrar, Straus and Giroux", "Paperback",
            "978-0374533557", 512, 4.85, 6200, "Nobel Laureate in Economics",
            "Daniel Kahneman takes us on a groundbreaking tour of the mind and explains the two systems that drive the way we think: System 1 is fast, intuitive, and emotional; System 2 is slower and deliberative.",
            "A monumental masterpiece of behavioral economics and cognitive clarity.",
            "Profoundly changes how you assess risk, heuristics, intuition, and human judgment.",
            false, false, 26.00m, 32, "/images/books/thinking-fast-and-slow.jpg", cId, "English", 2011)
    };

    // 8. CHILDREN & YOUNG ADULT (14 books)
    private static List<Product> GetChildrenYoungAdultBooks(int cId) => new()
    {
        CreateBook("Harry Potter and the Philosopher's Stone", "J.K. Rowling", null, "Bloomsbury", "Hardcover",
            "978-0747532743", 223, 4.96, 9200, "The Wizarding World Begins",
            "Harry Potter has never even heard of Hogwarts when the letters start dropping on the doormat at number four, Privet Drive, whisking him away into a magical wizarding heritage.",
            "The beloved modern myth that reignited reading for a generation of global readers.",
            "Rich with warmth, friendship, wonder, and the triumph of love over darkness.",
            false, true, 20.00m, 60, "/images/books/harry-potter-and-the-philosophers-stone.jpg", cId, "English", 1997),

        CreateBook("Ù‡Ø§Ø±ÙŠ Ø¨ÙˆØªØ± ÙˆØ­Ø¬Ø± Ø§Ù„ÙÙŠÙ„Ø³ÙˆÙ", "Ø¬. Ùƒ. Ø±ÙˆÙ„ÙŠÙ†Ø¬", "Ø±Ø¬Ø§Ø¡ Ø¹Ø¨Ø¯ Ø§Ù„Ù„Ù‡", "Ø¯Ø§Ø± Ù†Ù‡Ø¶Ø© Ù…ØµØ±", "Paperback",
            "978-9771413646", 280, 4.95, 7100, "Ø¨Ø¯Ø§ÙŠØ© Ø¹Ø§Ù„Ù… Ø§Ù„Ø³Ø­Ø±",
            "ÙŠÙƒØªØ´Ù Ø§Ù„ØµØ¨ÙŠ Ø§Ù„ÙŠØªÙŠÙ… Ù‡Ø§Ø±ÙŠ Ø¨ÙˆØªØ± ÙÙŠ Ø¹ÙŠØ¯ Ù…ÙŠÙ„Ø§Ø¯Ù‡ Ø§Ù„Ø­Ø§Ø¯ÙŠ Ø¹Ø´Ø± Ø£Ù†Ù‡ Ø³Ø§Ø­Ø±ØŒ ÙÙŠØºØ§Ø¯Ø± Ù…Ù†Ø²Ù„ Ø®Ø§Ù„ØªÙ‡ Ø§Ù„Ù‚Ø§Ø³ÙŠ Ù„ÙŠÙ„ØªØ­Ù‚ Ø¨Ù…Ø¯Ø±Ø³Ø© Ù‡ÙˆØ¬ÙˆÙˆØ±ØªØ³ Ù„Ù„Ø³Ø­Ø± ÙˆØ§Ù„Ø´Ø¹ÙˆØ°Ø©.",
            "Ø§Ù„Ø±ÙˆØ§ÙŠØ© Ø§Ù„Ø¹Ø§Ù„Ù…ÙŠØ© Ø§Ù„ØªÙŠ ÙØªÙ†Øª Ù‚Ù„ÙˆØ¨ Ø§Ù„Ù‚Ø±Ø§Ø¡ Ø§Ù„ØµØºØ§Ø± ÙˆØ§Ù„ÙƒØ¨Ø§Ø± ÙÙŠ Ø¬Ù…ÙŠØ¹ Ø£Ø±Ø¬Ø§Ø¡ Ø§Ù„Ø£Ø±Ø¶.",
            "ØªØ±Ø¬Ù…Ø© Ø¹Ø±Ø¨ÙŠØ© Ù…Ù…ØªØ¹Ø© Ù†Ù‚Ù„Øª Ø¹Ø§Ù„Ù… Ø§Ù„Ø³Ø­Ø± ÙˆØ§Ù„ØºÙ…ÙˆØ¶ ÙˆØ§Ù„ØµØ¯Ø§Ù‚Ø© Ø¨Ø±ÙˆØ­ Ø¨Ù‡ÙŠØ¬Ø© ÙˆØ´Ø§Ø¦Ù‚Ø©.",
            false, true, 19.50m, 50, "/images/books/steve-jobs.svg", cId, "Arabic", 2000),

        CreateBook("Harry Potter and the Chamber of Secrets", "J.K. Rowling", null, "Bloomsbury", "Hardcover",
            "978-0747538493", 251, 4.94, 7800, "Year Two at Hogwarts",
            "Harry Potter's summer has included the worst birthday ever, doomy warnings from a house-elf called Dobby, and rescue from the Dursleys by his friend Ron Weasley in a magical flying car.",
            "A suspenseful, spine-tingling second term packed with spiders, polyjuice, and ancient chambers.",
            "Expands Hogwarts lore and deepens the unbreakable camaraderie of Harry, Ron, and Hermione.",
            false, false, 21.00m, 45, "/images/books/harry-potter-and-the-chamber-of-secrets.jpg", cId, "English", 1998),

        CreateBook("The Little Prince", "Antoine de Saint-ExupÃ©ry", "Richard Howard", "Harcourt", "Clothbound Hardcover",
            "978-0156012195", 96, 4.94, 8200, "Poetic Fable for All Ages",
            "A pilot stranded in the Sahara meets an enigmatic young prince fallen from an asteroid who shares wise observations on love, loss, and the strange preoccupations of grown-ups.",
            "An exquisite, tender philosophical gem on seeing truly with the heart alone.",
            "Universally cherished; speaks with equal beauty and poignancy to children and adults.",
            false, true, 14.00m, 50, "/images/books/the-little-prince.jpg", cId, "English", 1943),

        CreateBook("Ø§Ù„Ø£Ù…ÙŠØ± Ø§Ù„ØµØºÙŠØ±", "Ø£Ù†Ø·ÙˆØ§Ù† Ø¯Ùˆ Ø³Ø§Ù†Øª Ø¥ÙƒØ²ÙˆØ¨ÙŠØ±ÙŠ", "Ù…Ø­Ù…Ø¯ Ø§Ù„Ù‚Ø§Ø¶ÙŠ", "Ø§Ù„Ù…Ø±ÙƒØ² Ø§Ù„Ø«Ù‚Ø§ÙÙŠ Ø§Ù„Ø¹Ø±Ø¨ÙŠ", "Hardcover",
            "978-9953685519", 120, 4.95, 6800, "Ø§Ù„ØªØ­ÙØ© Ø§Ù„ÙÙ„Ø³ÙÙŠØ© Ø§Ù„Ø®Ø§Ù„Ø¯Ø©",
            "Ø­ÙƒØ§ÙŠØ© Ø´Ø§Ø¹Ø±ÙŠØ© Ø±Ù‚ÙŠÙ‚Ø© ØªÙ„ØªÙ‚ÙŠ ÙÙŠÙ‡Ø§ Ø¨Ø±Ø§Ø¡Ø© Ø·ÙÙ„ Ù‚Ø§Ø¯Ù… Ù…Ù† ÙƒÙˆÙŠÙƒØ¨ Ø¨Ø¹ÙŠØ¯ Ø¨Ø·ÙŠØ§Ø± ØªØ§Ø¦Ù‡ ÙÙŠ Ø§Ù„ØµØ­Ø±Ø§Ø¡ØŒ Ù…ØªØ£Ù…Ù„Ø§Ù‹ ÙÙŠ Ù…Ø¹Ù†Ù‰ Ø§Ù„ØµØ¯Ø§Ù‚Ø© ÙˆØ§Ù„Ù…Ø­Ø¨Ø© ÙˆØ¨Ø³Ø§Ø·Ø© Ø§Ù„Ø³Ø¹Ø§Ø¯Ø© Ø§Ù„Ø­Ù‚ÙŠÙ‚ÙŠØ©.",
            "Ø£Ø¬Ù…Ù„ ÙˆØ£Ø±Ù‚ Ù‚ØµØ© ÙÙ„Ø³ÙÙŠØ© ÙÙŠ Ø§Ù„Ø£Ø¯Ø¨ Ø§Ù„Ø¹Ø§Ù„Ù…ÙŠ ØªØ®Ø§Ø·Ø¨ Ø±ÙˆØ­ Ø§Ù„Ø·ÙÙ„ Ø¯Ø§Ø®Ù„ ÙƒÙ„ Ø¥Ù†Ø³Ø§Ù† Ø¨Ø§Ù„Øº.",
            "ØªØ±Ø¬Ù…Ø© Ø£Ø¯Ø¨ÙŠØ© Ø´Ø§Ø¹Ø±ÙŠØ© Ø±ÙÙŠØ¹Ø© ØªØµÙˆÙ† Ø±Ù‚Ø© Ø§Ù„ÙƒÙ„Ù…Ø§Øª Ø§Ù„Ø£ØµÙ„ÙŠØ© ÙˆØ¯ÙØ¡ Ø±Ø³Ø§Ù„ØªÙ‡Ø§ Ø§Ù„Ø®Ø§Ù„Ø¯Ø©.",
            false, true, 13.50m, 45, "/images/books/steve-jobs.svg", cId, "Arabic", 2012),

        CreateBook("The Lightning Thief", "Rick Riordan", null, "Disney Hyperion", "Paperback",
            "978-0786838653", 377, 4.88, 6400, "Percy Jackson & the Olympians",
            "Twelve-year-old Percy Jackson discovers his father is Poseidon, Greek god of the sea, and is accused of stealing Zeus's master lightning bolt, sending him on a cross-country mythological quest.",
            "A brilliantly funny, fast-paced fusion of ancient Greek mythology and modern American youth.",
            "Irresistible humor and heart that transforms classical myths into contemporary adventure.",
            false, false, 18.00m, 40, "/images/books/the-lightning-thief.jpg", cId, "English", 2005),

        CreateBook("The Hunger Games", "Suzanne Collins", null, "Scholastic Press", "Hardcover",
            "978-0439023481", 374, 4.89, 8100, "Dystopian Young Adult Titan",
            "In the ruins of North America, sixteen-year-old Katniss Everdeen volunteers in her younger sister's place for the Capitol's televised annual fight to the death known as the Hunger Games.",
            "A breathtaking, relentlessly intense survival epic that defined modern dystopian YA fiction.",
            "Katniss Everdeen stands tall as one of young adult fiction's most formidable protagonists.",
            false, true, 19.00m, 45, "/images/books/the-hunger-games.jpg", cId, "English", 2008),

        CreateBook("Ù…Ø¨Ø§Ø±ÙŠØ§Øª Ø§Ù„Ø¬ÙˆØ¹", "Ø³ÙˆØ²Ø§Ù† ÙƒÙˆÙ„Ù†Ø²", "Ø³Ø¹ÙŠØ¯ Ø§Ù„Ø­Ø³Ù†ÙŠØ©", "Ø§Ù„Ø¯Ø§Ø± Ø§Ù„Ø¹Ø±Ø¨ÙŠØ© Ù„Ù„Ø¹Ù„ÙˆÙ… Ù†Ø§Ø´Ø±ÙˆÙ†", "Paperback",
            "978-6140101838", 400, 4.87, 4300, "Ù…Ù„Ø­Ù…Ø© Ø§Ù„ØµØ±Ø§Ø¹ ÙˆØ§Ù„Ø¨Ù‚Ø§Ø¡",
            "ØªØªØ·ÙˆØ¹ Ø§Ù„Ø´Ø§Ø¨Ø© ÙƒØ§ØªÙ†ÙŠØ³ Ø¥ÙŠÙØ±Ø¯ÙŠÙ† Ø¨Ø¯ÙŠÙ„Ø© Ø¹Ù† Ø£Ø®ØªÙ‡Ø§ Ø§Ù„ØµØºØ±Ù‰ Ù„Ø®ÙˆØ¶ Ù…Ø¨Ø§Ø±ÙŠØ§Øª Ø§Ù„Ø¬ÙˆØ¹ Ø§Ù„Ø³Ù†ÙˆÙŠØ© Ø§Ù„Ù…Ù…ÙŠØªØ© Ø§Ù„ØªÙŠ ØªÙØ±Ø¶Ù‡Ø§ Ø§Ù„ÙƒØ§Ø¨ÙŠØªÙˆÙ„ Ø¹Ù„Ù‰ Ù…Ù‚Ø§Ø·Ø¹Ø§Øª Ø¨Ø§Ù†ÙŠÙ… Ø§Ù„Ù…Ø³ØªØ¹Ø¨Ø¯Ø©.",
            "Ø±ÙˆØ§ÙŠØ© Ø®ÙŠØ§Ù„ Ø¹Ù„Ù…ÙŠ ÙˆØªØ´ÙˆÙŠÙ‚ Ù…Ø¨Ù‡Ø±Ø© Ø­ØµØ¯Øª Ø´Ù‡Ø±Ø© Ø¹Ø§Ù„Ù…ÙŠØ© ÙƒØ§Ø³Ø­Ø© Ø¨ÙŠÙ† Ø¬Ù…Ù‡ÙˆØ± Ø§Ù„Ø´Ø¨Ø§Ø¨.",
            "Ø­Ø¨ÙƒØ© ØªØ­Ø¨Ø³ Ø§Ù„Ø£Ù†ÙØ§Ø³ ØªØ¬Ø³Ø¯ Ø§Ù„ØªØ¶Ø­ÙŠØ© ÙˆØ§Ù„Ø¨Ø·ÙˆÙ„Ø© Ø¯ÙØ§Ø¹Ø§Ù‹ Ø¹Ù† Ø§Ù„Ø­Ø±ÙŠØ© ÙˆØ§Ù„ÙƒØ±Ø§Ù…Ø© Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ©.",
            false, false, 19.00m, 35, "/images/books/harry-potter-1.svg", cId, "Arabic", 2011),

        CreateBook("Ù‚ØµØµ Ø§Ù„Ø£Ù†Ø¨ÙŠØ§Ø¡ Ù„Ù„Ø£Ø·ÙØ§Ù„", "Ø¯. Ø¹Ø¨Ø¯ Ø§Ù„Ø­ÙŠ Ø§Ù„ÙØ®Ø±Ø§Ù†ÙŠ", null, "Ø¯Ø§Ø± Ø§Ù„ÙÙƒØ± Ø§Ù„Ø¹Ø±Ø¨ÙŠ", "Hardcover",
            "978-9771029144", 240, 4.93, 5600, "ØªØ±Ø¨ÙŠØ© Ø¥ÙŠÙ…Ø§Ù†ÙŠØ© ÙˆÙ‚ØµØµÙŠØ©",
            "Ø¹Ø±Ø¶ ØªØ±Ø¨ÙˆÙŠ Ù…Ø´ÙˆÙ‚ Ù„Ø³ÙŠØ± ÙˆÙ‚ØµØµ Ø§Ù„Ø£Ù†Ø¨ÙŠØ§Ø¡ Ø¹Ù„ÙŠÙ‡Ù… Ø§Ù„Ø³Ù„Ø§Ù… Ø¨Ø£Ø³Ù„ÙˆØ¨ Ù„ØºÙˆÙŠ Ù…ÙŠØ³Ø± ÙˆØ±Ø³ÙˆÙ… Ù…Ø¹Ø¨Ø±Ø© ØªÙ†Ø§Ø³Ø¨ Ø¹Ù‚ÙˆÙ„ Ø§Ù„Ù†Ø§Ø´Ø¦Ø© Ù„ØºØ±Ø³ Ø§Ù„Ù‚ÙŠÙ… ÙˆØ§Ù„Ø£Ø®Ù„Ø§Ù‚ Ø§Ù„Ø­Ù…ÙŠØ¯Ø©.",
            "ÙƒØªØ§Ø¨ ØªØ±Ø¨ÙˆÙŠ Ù…ØªÙ…ÙŠØ² ÙŠØ¬Ù…Ø¹ Ø¨ÙŠÙ† Ø³Ù„Ø§Ø³Ø© Ø§Ù„Ø³Ø±Ø¯ ÙˆØ¹Ù…Ù‚ Ø§Ù„Ù…Ø¹Ù†Ù‰ Ø§Ù„Ø£Ø®Ù„Ø§Ù‚ÙŠ Ù„Ù„Ù†Ø´Ø¡ ÙˆØ§Ù„ÙŠØ§ÙØ¹ÙŠÙ†.",
            "Ù…Ø±Ø¬Ø¹ Ù‚ÙŠÙ… Ù„Ù„Ø£Ø³Ø±Ø© Ø§Ù„Ù…Ø³Ù„Ù…Ø© ÙÙŠ ØªÙ‚Ø¯ÙŠÙ… Ø§Ù„Ø³ÙŠØ±Ø© Ø§Ù„Ø¹Ø·Ø±Ø© Ø¨Ø£Ø³Ù„ÙˆØ¨ Ù…Ø´ÙˆÙ‚ ÙˆØ¬Ø°Ø§Ø¨ Ù„Ù„Ø£Ø·ÙØ§Ù„.",
            false, false, 16.00m, 40, "/images/books/harry-potter-1.svg", cId, "Arabic", 2015),

        CreateBook("Charlotte's Web", "E.B. White", "Garth Williams", "Harper & Brothers", "Paperback",
            "978-0064400558", 192, 4.85, 5400, "Newbery Honor Classic",
            "The tender, magical story of Wilbur the pig, saved from slaughter by his friend Fern and a wise, compassionate barn spider named Charlotte who weaves praise into her web.",
            "An immortal children's classic on devotion, selflessness, and the natural cycle of life.",
            "Gentle, profound, and universally poignant; among the most beautiful books in children's literature.",
            false, false, 15.00m, 35, "/images/books/charlottes-web.jpg", cId, "English", 1952),

        CreateBook("Matilda", "Roald Dahl", "Quentin Blake", "Jonathan Cape / Puffin", "Paperback",
            "978-0142410370", 240, 4.91, 6200, "A Book-Lover's Champion",
            "Matilda Wormwood is a brilliant girl whose parents consider her a nuisance. When attacked by the tyrannical headmistress Miss Trunchbull, Matilda discovers she possesses telekinetic power.",
            "Roald Dahl's celebratory love letter to reading, youthful ingenuity, and moral triumph.",
            "Hilarious, delightfully wicked, and uplifting; an absolute essential for every bookshelf.",
            false, false, 16.50m, 40, "/images/books/matilda.jpg", cId, "English", 1988),

        CreateBook("The Giver", "Lois Lowry", null, "Houghton Mifflin", "Paperback",
            "978-0544336261", 240, 4.79, 4800, "Newbery Medal Winner",
            "Twelve-year-old Jonas lives in a seemingly utopian world of Sameness. But assigned as the Receiver of Memory, he discovers the dark costs of eliminating pain, love, and color from life.",
            "A haunting, thought-provoking parable on memory, individuality, and emotional truth.",
            "Lowry crafts a quietly devastating masterclass that prompts essential moral inquiries.",
            false, false, 17.00m, 35, "/images/books/the-giver.jpg", cId, "English", 1993),

        CreateBook("Wonder", "R.J. Palacio", null, "Alfred A. Knopf", "Hardcover",
            "978-0375869020", 320, 4.92, 6900, "Choose Kind",
            "August Pullman was born with a facial difference that prevented him from attending mainstream school until fifth grade, where his arrival challenges an entire community to choose kindness.",
            "A luminous, transformative anthem to empathy, community acceptance, and quiet courage.",
            "Profoundly heartwarming; will leave every reader determined to be kinder than necessary.",
            false, false, 18.50m, 42, "/images/books/wonder.jpg", cId, "English", 2012),

        CreateBook("The Lion, the Witch and the Wardrobe", "C.S. Lewis", "Pauline Baynes", "Geoffrey Bles", "Paperback",
            "978-0064471046", 208, 4.89, 7500, "The Chronicles of Narnia",
            "Four adventurous siblings step through an old wardrobe door into Narnia, a land frozen in eternal winter by the White Witch, awaiting the return of the Great Lion, Aslan.",
            "A shimmering portal into magical realms that has enraptured childhoods for decades.",
            "Timeless Christian allegory, chivalric adventure, and breathless wonder in equal measure.",
            false, false, 17.00m, 40, "/images/books/the-lion-the-witch-and-the-wardrobe.jpg", cId, "English", 1950)
    };
}
