using Bookito.Domain.Entities;

namespace Bookito.DAL.Seed;

public static partial class BookCatalogSeedData
{
    // 3. FICTION (14 books)
    private static List<Product> GetFictionBooks(int cId) => new()
    {
        CreateBook("The Alchemist", "Paulo Coelho", "Alan R. Clarke", "HarperOne", "Hardcover (Clothbound)",
            "978-0062315007", 208, 4.88, 4200, "International Bestseller",
            "An enchanting allegorical tale following the Andalusian shepherd boy Santiago on his journey across the deserts of Egypt in pursuit of his personal destiny.",
            "A dazzling fable that celebrates listening to one's heart and recognizing life's subtle omens.",
            "A luminous, transformative novel whose timeless spiritual wisdom resonates across cultures.",
            false, true, 16.00m, 45, "/images/books/the-alchemist.jpg", cId, "English", 1988),

        CreateBook("Ø§Ù„Ø®ÙŠÙ…ÙŠØ§Ø¦ÙŠ", "Ø¨Ø§ÙˆÙ„Ùˆ ÙƒÙˆÙŠÙ„Ùˆ", "Ø¨Ù‡Ø§Ø¡ Ø·Ø§Ù‡Ø±", "Ø´Ø±ÙƒØ© Ø§Ù„Ù…Ø·Ø¨ÙˆØ¹Ø§Øª Ù„Ù„ØªÙˆØ²ÙŠØ¹ ÙˆØ§Ù„Ù†Ø´Ø±", "Paperback",
            "978-9953250083", 215, 4.89, 3100, "ØªØ±Ø¬Ù…Ø© Ø£Ø¯Ø¨ÙŠØ© ÙƒÙ„Ø§Ø³ÙŠÙƒÙŠØ©",
            "Ø±ÙˆØ§ÙŠØ© Ø±Ù…Ø²ÙŠØ© Ø¨Ø¯ÙŠØ¹Ø© ØªØ±ÙˆÙŠ Ù…Ø³ÙŠØ±Ø© Ø§Ù„Ø´Ø§Ø¨ Ø§Ù„Ø£Ù†Ø¯Ù„Ø³ÙŠ Ø³Ø§Ù†ØªÙŠØ§ØºÙˆ Ø¨Ø­Ø«Ø§Ù‹ Ø¹Ù† Ø£Ø³Ø·ÙˆØ±ØªÙ‡ Ø§Ù„Ø´Ø®ØµÙŠØ© ÙÙŠ ØµØ­Ø±Ø§Ø¡ Ù…ØµØ± Ø§Ù„Ù‚Ø¯ÙŠÙ…Ø©ØŒ Ø¨ØªØ±Ø¬Ù…Ø© Ø§Ù„Ø£Ø¯ÙŠØ¨ Ø¨Ù‡Ø§Ø¡ Ø·Ø§Ù‡Ø±.",
            "Ø³Ø±Ø¯ Ø±Ù…Ø²ÙŠ Ø¨Ø¯ÙŠØ¹ ÙŠÙ„Ù‡Ù… Ø§Ù„Ù‚Ù„ÙˆØ¨ Ù„Ù„Ø¨Ø­Ø« Ø¹Ù† Ø§Ù„Ø±Ø³Ø§Ù„Ø© Ø§Ù„Ø­Ù‚ÙŠÙ‚ÙŠØ© ÙÙŠ Ø§Ù„Ø­ÙŠØ§Ø©.",
            "ØªØ±Ø¬Ù…Ø© Ø£Ø¯Ø¨ÙŠØ© Ø±Ø§Ø¦Ø¹Ø© ØµØ§ØºØª Ø§Ù„Ø­ÙƒÙ…Ø© Ø§Ù„ØµÙˆÙÙŠØ© ÙˆØ§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ© Ø¨Ø£Ø³Ù„ÙˆØ¨ Ø¹Ø±Ø¨ÙŠ Ø±Ø§Ù‚Ù.",
            false, true, 15.50m, 40, "/images/books/the-secret-history.svg", cId, "Arabic", 1996),

        CreateBook("1984", "George Orwell", null, "Secker & Warburg", "Hardcover Archival",
            "978-0451524935", 328, 4.92, 5600, "Dystopian Landmark",
            "Orwell's chilling masterpiece of totalitarian surveillance, bureaucratic falsification of history, and the tragic rebellion of Winston Smith against Big Brother.",
            "The defining political cautionary novel of the twentieth century, sharper and more urgent than ever.",
            "An unforgettable depiction of psychological control and the enduring yearning for inner truth.",
            false, true, 18.00m, 50, "/images/books/1984.jpg", cId, "English", 1949),

        CreateBook("Ù¡Ù©Ù¨Ù¤", "Ø¬ÙˆØ±Ø¬ Ø£ÙˆØ±ÙˆÙŠÙ„", "Ø£Ù†ÙˆØ± Ø§Ù„Ø´Ø§Ù…ÙŠ", "Ø¯Ø§Ø± Ø§Ù„ØªÙ†ÙˆÙŠØ±", "Paperback",
            "978-6144720042", 352, 4.91, 2800, "Ø£Ø¯Ø¨ Ø§Ù„Ù…Ø¯ÙŠÙ†Ø© Ø§Ù„ÙØ§Ø³Ø¯Ø©",
            "ØªØ­ÙØ© Ø£ÙˆØ±ÙˆÙŠÙ„ Ø§Ù„Ø®Ø§Ù„Ø¯Ø© Ø§Ù„ØªÙŠ ØªÙ†Ø¨Ø£Øª Ø¨Ù…Ø¬ØªÙ…Ø¹ Ø§Ù„Ù…Ø±Ø§Ù‚Ø¨Ø© Ø§Ù„Ø´Ø§Ù…Ù„Ø© ÙˆØ³Ø­Ù‚ Ø§Ù„ÙÙƒØ± Ø§Ù„Ø­Ø± ÙÙŠ Ø£ÙˆÙ‚ÙŠØ§Ù†ÙŠØ§ØŒ Ø±Ø§ØµØ¯Ø© Ù…Ø£Ø³Ø§Ø© ÙˆÙ†Ø³ØªÙˆÙ† Ø³Ù…ÙŠØ« ÙˆØ­Ø±Ø¨Ù‡ Ø¶Ø¯ Ø§Ù„Ø·ØºÙŠØ§Ù†.",
            "Ù†Ø¨ÙˆØ¡Ø© Ø£Ø¯Ø¨ÙŠØ© ÙƒØ¨Ø±Ù‰ ØªØ³Ø§Ø¦Ù„ Ù…Ø®Ø§Ø·Ø± Ø§Ù„Ø³ÙŠØ·Ø±Ø© Ø¹Ù„Ù‰ Ø§Ù„Ø°Ø§ÙƒØ±Ø© ÙˆØ§Ù„Ù„ØºØ© Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ©.",
            "Ø±ÙˆØ§ÙŠØ© Ù…Ø±Ø¹Ø¨Ø© Ø¨ØµØ¯Ù‚Ù‡Ø§ ÙˆØ¹Ù…Ù‚ Ø§Ø³ØªØ´Ø±Ø§ÙÙ‡Ø§ Ù„Ø£Ø´ÙƒØ§Ù„ Ø§Ù„Ø§Ø³ØªØ¨Ø¯Ø§Ø¯ Ø§Ù„Ù…Ø¹Ø§ØµØ±.",
            false, false, 17.50m, 35, "/images/books/1984.svg", cId, "Arabic", 2014),

        CreateBook("The Shadow of the Wind", "Carlos Ruiz ZafÃ³n", "Lucia Graves", "Penguin Books", "Hardcover (Clothbound)",
            "978-0143034902", 496, 4.93, 3800, "Cemetery of Forgotten Books",
            "Barcelona, 1945: Young Daniel is initiated into the secret Cemetery of Forgotten Books, choosing an obscure volume by JuliÃ¡n Carax that entangles him in murder and dark obsession.",
            "A breathtaking gothic romance and literary detective story woven with pure bibliophilic magic.",
            "An atmospheric tour de force that reminds every reader why they first fell in love with literature.",
            true, true, 24.00m, 30, "/images/books/the-shadow-of-the-wind.jpg", cId, "English", 2001),

        CreateBook("Ø¸Ù„ Ø§Ù„Ø±ÙŠØ­", "ÙƒØ§Ø±Ù„ÙˆØ³ Ø²Ø§ÙÙˆÙ†", "Ù…Ø¹Ø§ÙˆÙŠØ© Ø¹Ø¨Ø¯ Ø§Ù„Ù…Ø¬ÙŠØ¯", "Ø¯Ø§Ø± Ù…Ø³ÙƒÙŠÙ„ÙŠØ§Ù†ÙŠ", "Hardcover",
            "978-9973038616", 530, 4.94, 3200, "Ù…Ù„Ø­Ù…Ø© Ù…Ù‚Ø¨Ø±Ø© Ø§Ù„ÙƒØªØ¨ Ø§Ù„Ù…Ù†Ø³ÙŠØ©",
            "Ø¨Ø±Ø´Ù„ÙˆÙ†Ø© 1945ØŒ ÙŠÙ‚ØªØ§Ø¯ Ø§Ù„ÙˆØ§Ù„Ø¯ Ø§Ø¨Ù†Ù‡ Ø¯Ø§Ù†ÙŠØ§Ù„ Ø¥Ù„Ù‰ Ù…Ù‚Ø¨Ø±Ø© Ø§Ù„ÙƒØªØ¨ Ø§Ù„Ù…Ù†Ø³ÙŠØ©ØŒ Ù„ÙŠØ®ØªØ§Ø± Ø±ÙˆØ§ÙŠØ© ØºØ§Ù…Ø¶Ø© ØªØ¬Ø±Ù‘Ù‡ Ø¥Ù„Ù‰ Ø¯ÙˆØ§Ù…Ø© Ù…Ù† Ø§Ù„Ø£Ø³Ø±Ø§Ø± ÙˆØ§Ù„ØºÙ…ÙˆØ¶ ÙˆØ§Ù„Ø¹Ø´Ù‚ Ø§Ù„Ù…Ø³ØªØ­ÙŠÙ„.",
            "ØªØ­ÙØ© Ø§Ù„Ø±ÙˆØ§ÙŠØ© Ø§Ù„Ù‚ÙˆØ·ÙŠØ© Ø§Ù„Ù…Ø¹Ø§ØµØ±Ø© Ø¨ØªØ±Ø¬Ù…Ø© Ø¨Ø§Ø°Ø®Ø© ØªØ£Ø³Ø± Ø§Ù„ÙˆØ¬Ø¯Ø§Ù† Ø¨Ø¬Ù…Ø§Ù„Ù‡Ø§.",
            "Ø¹Ù…Ù„ Ø±ÙˆØ§Ø¦ÙŠ Ø§Ø³ØªØ«Ù†Ø§Ø¦ÙŠ ÙŠØ­ØªÙÙŠ Ø¨Ø±ÙˆØ­ Ø§Ù„ÙƒØªØ¨ ÙˆÙ‚Ø¯Ø³ÙŠØ© Ø§Ù„ÙƒÙ„Ù…Ø© Ø§Ù„Ù…ÙƒØªÙˆØ¨Ø©.",
            false, true, 25.00m, 32, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2013),

        CreateBook("The Secret History", "Donna Tartt", null, "Knopf / Borzoi Books", "Hardcover (Clothbound)",
            "978-0679744411", 576, 4.90, 4100, "Dark Academia Classic",
            "A close-knit cadre of brilliant, eccentric classics students at an elite Vermont college fall under the spell of their charismatic mentor, with catastrophic moral consequences.",
            "A mesmerizing collegiate psychological drama that explores intellectual hubris, guilt, and aesthetic isolation.",
            "Tartt's prose is crystalline and unforgettable, setting the undisputed benchmark for dark academia.",
            false, true, 28.00m, 28, "/images/books/the-secret-history.svg", cId, "English", 1992),

        CreateBook("The Kite Runner", "Khaled Hosseini", null, "Riverhead Books", "Deckle-Edge Paperback",
            "978-1594631931", 372, 4.89, 4900, "Modern Classic",
            "A searing narrative of boyhood friendship, devastating betrayal, and the long, arduous road to redemption set against the turbulent backdrop of modern Afghanistan.",
            "An intensely moving, emotionally devastating portrayal of fathers, sons, and the burden of unexpiated guilt.",
            "A story of rare power and grace that illuminates the enduring human capacity for moral courage.",
            false, false, 19.50m, 35, "/images/books/the-kite-runner.jpg", cId, "English", 2003),

        CreateBook("Ø¹Ø¯Ø§Ø¡ Ø§Ù„Ø·Ø§Ø¦Ø±Ø© Ø§Ù„ÙˆØ±Ù‚ÙŠØ©", "Ø®Ø§Ù„Ø¯ Ø­Ø³ÙŠÙ†ÙŠ", "Ø¥ÙŠÙ‡Ø§Ø¨ Ø¹Ø¨Ø¯ Ø§Ù„Ø­Ù…ÙŠØ¯", "Ø¯Ø§Ø± Ø¨Ù„ÙˆÙ…Ø²Ø¨Ø±ÙŠ - Ù…Ø¤Ø³Ø³Ø© Ù‚Ø·Ø±", "Paperback",
            "978-9992142271", 508, 4.90, 2200, "Ø±ÙˆØ§ÙŠØ© Ø¹Ø§Ù„Ù…ÙŠØ© Ù…Ø¤Ø«Ø±Ø©",
            "Ø­ÙƒØ§ÙŠØ© Ø§Ù„ØµØ¯Ø§Ù‚Ø© ÙˆØ§Ù„Ø®ÙŠØ§Ù†Ø© ÙˆØ§Ù„ØºÙØ±Ø§Ù† Ø§Ù„ØªÙŠ ØªØ¯ÙˆØ± Ø¨ÙŠÙ† ÙƒØ§Ø¨ÙˆÙ„ ÙˆØ£Ù…Ø±ÙŠÙƒØ§ØŒ Ù…Ø³Ù„Ø·Ø© Ø§Ù„Ø¶ÙˆØ¡ Ø¹Ù„Ù‰ Ù†Ø¯ÙˆØ¨ Ø§Ù„Ù…Ø§Ø¶ÙŠ ÙˆØ§Ù„Ø±Ø­Ù„Ø© Ø§Ù„Ø´Ø§Ù‚Ø© Ù„Ù„ØªÙƒÙÙŠØ± Ø¹Ù† Ø§Ù„Ø°Ù†Ø¨.",
            "Ø³Ø±Ø¯ Ø¥Ù†Ø³Ø§Ù†ÙŠ Ø±ÙÙŠØ¹ ÙŠØºÙˆØµ ÙÙŠ ØªØ¹Ù‚ÙŠØ¯Ø§Øª Ø§Ù„Ø¶Ù…ÙŠØ± ÙˆØ§Ù„Ø¨Ø­Ø« Ø¹Ù† Ø§Ù„Ø®Ù„Ø§Øµ.",
            "Ø±ÙˆØ§ÙŠØ© ØªØ¨ÙƒÙŠÙƒ Ø¨ØµØ¯Ù‚Ù‡Ø§ Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠ ÙˆØªÙ…Ù†Ø­Ùƒ Ø¯Ø±Ø³Ø§Ù‹ Ø®Ø§Ù„Ø¯Ø§Ù‹ ÙÙŠ Ø§Ù„Ø´Ø¬Ø§Ø¹Ø© ÙˆØ§Ù„ÙˆÙØ§Ø¡.",
            false, false, 21.00m, 25, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2010),

        CreateBook("One Hundred Years of Solitude", "Gabriel GarcÃ­a MÃ¡rquez", "Gregory Rabassa", "Harper & Row", "Clothbound Hardcover",
            "978-0060883287", 417, 4.93, 5200, "Nobel Masterwork",
            "The monumental chronicle of seven generations of the BuendÃ­a family in the mythic village of Macondo, blending historical reality with incandescent magical vision.",
            "The crowning pinnacle of twentieth-century world literature and the supreme fountainhead of magical realism.",
            "An epic tapestry of love, revolution, and tragic destiny that reshaped global storytelling forever.",
            false, true, 26.00m, 24, "/images/books/one-hundred-years-of-solitude.jpg", cId, "English", 1967),

        CreateBook("Ù…Ø§Ø¦Ø© Ø¹Ø§Ù… Ù…Ù† Ø§Ù„Ø¹Ø²Ù„Ø©", "ØºØ§Ø¨Ø±ÙŠÙŠÙ„ ØºØ§Ø±Ø³ÙŠØ§ Ù…Ø§Ø±ÙƒÙŠØ²", "ØµØ§Ù„Ø­ Ø¹Ù„Ù…Ø§Ù†ÙŠ", "Ø¯Ø§Ø± Ø§Ù„Ù…Ø¯Ù‰", "Hardcover",
            "978-2843054174", 512, 4.95, 3900, "Ø¯Ø±Ø© Ø§Ù„ÙˆØ§Ù‚Ø¹ÙŠØ© Ø§Ù„Ø³Ø­Ø±ÙŠØ©",
            "Ù…Ù„Ø­Ù…Ø© Ø¹Ø§Ø¦Ù„Ø© Ø¨ÙˆÙŠÙ†Ø¯ÙŠØ§ ÙÙŠ Ù‚Ø±ÙŠØ© Ù…Ø§ÙƒÙˆÙ†Ø¯Ùˆ Ø§Ù„Ø£Ø³Ø·ÙˆØ±ÙŠØ© Ø­ÙŠØ« ØªØªØ´Ø§Ø¨Ùƒ Ø®ÙŠÙˆØ· Ø§Ù„Ø¹Ø²Ù„Ø© ÙˆØ§Ù„Ø­Ø±ÙˆØ¨ ÙˆØ§Ù„ÙˆØ§Ù‚Ø¹ Ø¨Ø§Ù„Ø³Ø­Ø±ØŒ Ø¨ØªØ±Ø¬Ù…Ø© ØµØ§Ù„Ø­ Ø¹Ù„Ù…Ø§Ù†ÙŠ.",
            "Ù‚Ù…Ø© Ø§Ù„Ø±ÙˆØ§ÙŠØ© Ø§Ù„Ø¹Ø§Ù„Ù…ÙŠØ© Ø§Ù„ØªÙŠ ØªØ¬Ø³Ø¯ Ø±ÙˆØ­ Ø£Ù…Ø±ÙŠÙƒØ§ Ø§Ù„Ù„Ø§ØªÙŠÙ†ÙŠØ© ÙˆØªØ§Ø±ÙŠØ®Ù‡Ø§ Ø§Ù„ØµØ§Ø®Ø¨.",
            "Ù†Øµ Ø¹Ø¨Ù‚Ø±ÙŠ Ø³Ø§Ø­Ø± ÙŠÙ…ØªØ²Ø¬ ÙÙŠÙ‡ Ø§Ù„Ø®ÙŠØ§Ù„ Ø§Ù„Ø£Ø³Ø·ÙˆØ±ÙŠ Ø¨Ø§Ù„Ø­Ù‚Ø§Ø¦Ù‚ Ø§Ù„ØªØ§Ø±ÙŠØ®ÙŠØ© ÙˆØ§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠØ©.",
            false, true, 25.00m, 28, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 1991),

        CreateBook("The Great Gatsby", "F. Scott Fitzgerald", null, "Charles Scribner's Sons", "Paperback",
            "978-0743273565", 180, 4.76, 3400, "Jazz Age Tragedy",
            "The lyrical, tragic portrait of mysterious millionaire Jay Gatsby and his doomed passion for Daisy Buchanan amidst the opulent recklessness of Roaring Twenties Long Island.",
            "The quintessential American prose poem on illusion, class boundaries, and the elusive green light.",
            "Impeccably constructed and exquisitely written; a timeless exploration of romantic obsession.",
            false, false, 15.00m, 45, "/images/books/the-great-gatsby.jpg", cId, "English", 1925),

        CreateBook("Kafka on the Shore", "Haruki Murakami", "Philip Gabriel", "Knopf", "Deckle-Edge Paperback",
            "978-1400079278", 480, 4.81, 2900, "Surrealist Odyssey",
            "A spellbinding narrative oscillating between runaway teenager Kafka Tamura and an elderly savant named Nakata who speaks with cats, amid fish rains and metaphysical portals.",
            "Murakami's most inventive and structurally daring synthesis of Greek tragedy and modern Japanese surrealism.",
            "A hypnotic labyrinth of riddles, music, and philosophical curiosity that lingers endlessly.",
            false, false, 22.00m, 25, "/images/books/kafka-on-the-shore.jpg", cId, "English", 2002),

        CreateBook("ÙƒØ§ÙÙƒØ§ Ø¹Ù„Ù‰ Ø§Ù„Ø´Ø§Ø·Ø¦", "Ù‡Ø§Ø±ÙˆÙƒÙŠ Ù…ÙˆØ±Ø§ÙƒØ§Ù…ÙŠ", "Ø¥ÙŠÙ…Ø§Ù† Ø­Ø±Ø² Ø§Ù„Ù„Ù‡", "Ø§Ù„Ù…Ø±ÙƒØ² Ø§Ù„Ø«Ù‚Ø§ÙÙŠ Ø§Ù„Ø¹Ø±Ø¨ÙŠ", "Hardcover",
            "978-9953682198", 630, 4.83, 1950, "ØºØ±Ø§Ø¦Ø¨ÙŠØ© ÙŠØ§Ø¨Ø§Ù†ÙŠØ© Ø³Ø§Ø­Ø±Ø©",
            "Ø±ÙˆØ§ÙŠØ© Ø§Ø³ØªØ«Ù†Ø§Ø¦ÙŠØ© ØªØ¯ÙˆØ± Ø¨ÙŠÙ† Ø§Ù„ÙØªÙ‰ Ø§Ù„Ù‡Ø§Ø±Ø¨ ÙƒØ§ÙÙƒØ§ ØªØ§Ù…ÙˆØ±Ø§ ÙˆØ§Ù„Ø¹Ø¬ÙˆØ² Ù†Ø§ÙƒØ§ØªØ§ Ø§Ù„Ø°ÙŠ ÙŠÙÙ‡Ù… Ù„ØºØ© Ø§Ù„Ù‚Ø·Ø·ØŒ ÙÙŠ Ø­Ø¨ÙƒØ© ØªÙ„ØªÙ‚ÙŠ ÙÙŠÙ‡Ø§ Ø¹ÙˆØ§Ù„Ù… Ø§Ù„Ø£Ø­Ù„Ø§Ù… Ø¨Ø§Ù„ÙˆØ§Ù‚Ø¹ Ø§Ù„ØºØ§Ù…Ø¶.",
            "Ø³Ø­Ø± Ø£Ø¯Ø¨ÙŠ ÙŠØ§Ø¨Ø§Ù†ÙŠ ÙŠØ£Ø®Ø°Ùƒ Ø¥Ù„Ù‰ Ø­Ø§ÙØ© Ø§Ù„ÙˆØ¹ÙŠ Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠ ÙˆØ§Ù„ØºØ±Ø§Ø¨Ø© Ø§Ù„ÙØ§ØªÙ†Ø©.",
            "Ø±Ø­Ù„Ø© ÙÙ„Ø³ÙÙŠØ© ØªØ£Ù…Ù„ÙŠØ© ØªØ®Ù„Ø· Ø§Ù„Ø£Ø³Ø·ÙˆØ±Ø© Ø§Ù„Ù‚Ø¯ÙŠÙ…Ø© Ø¨ØªÙ†Ø§Ù‚Ø¶Ø§Øª Ø§Ù„Ø¹Ø§Ù„Ù… Ø§Ù„Ù…Ø¹Ø§ØµØ±.",
            false, false, 24.00m, 22, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2007)
    };

    // 4. FANTASY & SCI-FI (14 books)
    private static List<Product> GetFantasySciFiBooks(int cId) => new()
    {
        CreateBook("Dune", "Frank Herbert", null, "Chilton Books / Ace", "Hardcover Archival",
            "978-0441013593", 688, 4.92, 7800, "The Sci-Fi Masterpiece",
            "The sprawling saga of Paul Atreides and desert world Arrakis, sole source of the universe's most coveted commodity, melange spice, amidst imperial intrigue.",
            "A monumental ecological, political, and philosophical milestone that redefined modern science fiction.",
            "Herbert's worldbuilding is vast, prophetic, and completely peerless in scale and depth.",
            false, true, 29.00m, 45, "/images/books/dune.jpg", cId, "English", 1965),

        CreateBook("ÙƒØ«ÙŠØ¨", "ÙØ±Ø§Ù†Ùƒ Ù‡Ø±Ø¨Ø±Øª", "Ù‡Ø´Ø§Ù… ÙÙ‡Ù…ÙŠ", "Ø¯Ø§Ø± ÙƒÙ„Ù…Ø§Øª", "Hardcover",
            "978-9921743630", 720, 4.90, 3100, "Ù…Ù„Ø­Ù…Ø© Ø§Ù„Ø®ÙŠØ§Ù„ Ø§Ù„Ø¹Ù„Ù…ÙŠ Ø§Ù„ÙƒØ¨Ø±Ù‰",
            "Ø¹Ù„Ù‰ ÙƒÙˆÙƒØ¨ Ø£Ø±Ø§ÙƒÙŠØ³ Ø§Ù„ØµØ­Ø±Ø§ÙˆÙŠØŒ ÙŠÙ‚ÙˆØ¯ Ø§Ù„Ø´Ø§Ø¨ Ø¨ÙˆÙ„ Ø¢ØªØ±ÙŠØ¯ÙŠØ² Ø«ÙˆØ±Ø© Ù‚Ø¨Ø§Ø¦Ù„ Ø§Ù„ÙØ±ÙŠÙ…Ù† Ù„Ù„Ø³ÙŠØ·Ø±Ø© Ø¹Ù„Ù‰ Ù…Ø§Ø¯Ø© Ø§Ù„ØªÙˆØ§Ø¨Ù„ Ø§Ù„Ø«Ù…ÙŠÙ†Ø© Ø§Ù„ØªÙŠ ØªØ¹ØªÙ…Ø¯ Ø¹Ù„ÙŠÙ‡Ø§ Ø¥Ù…Ø¨Ø±Ø§Ø·ÙˆØ±ÙŠØ© Ø§Ù„ÙØ¶Ø§Ø¡.",
            "Ø£Ø¹Ø¸Ù… Ù…Ù„Ø­Ù…Ø© Ø®ÙŠØ§Ù„ Ø¹Ù„Ù…ÙŠ ÙÙŠ Ø§Ù„ØªØ§Ø±ÙŠØ® Ø§Ù„Ø¥Ù†Ø³Ø§Ù†ÙŠ Ø£ØµØ¨Ø­Øª Ù…ØªØ§Ø­Ø© Ø¨Ø§Ù„Ø¹Ø±Ø¨ÙŠØ© ÙÙŠ Ø·Ø¨Ø¹Ø© ÙØ§Ø®Ø±Ø©.",
            "ØªØ±Ø¬Ù…Ø© Ø±Ø§Ù‚ÙŠØ© Ù„Ù…Ù„Ø­Ù…Ø© ØªØ¯Ù…Ø¬ Ø¨ÙŠÙ† Ø§Ù„Ø¨ÙŠØ¦Ø© ÙˆØ§Ù„Ø³ÙŠØ§Ø³Ø© ÙˆÙÙ„Ø³ÙØ© Ø§Ù„Ø£Ø¯ÙŠØ§Ù† ÙÙŠ Ø¥Ø·Ø§Ø± ÙØ¶Ø§Ø¦ÙŠ Ù…Ù„Ø­Ù…ÙŠ.",
            false, true, 30.00m, 35, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2021),

        CreateBook("The Hobbit", "J.R.R. Tolkien", null, "George Allen & Unwin", "Hardcover (Clothbound)",
            "978-0547928227", 310, 4.91, 6300, "Middle-earth Classic",
            "The timeless adventure of respectable homebody Bilbo Baggins, summoned by Gandalf the wizard and thirteen dwarves on an impossible quest to outwit Smaug the Dragon.",
            "An enchanting, perfectly paced fairy story that introduced Middle-earth to global consciousness.",
            "Pure narrative gold that continues to kindle wonder in readers of all generations.",
            false, false, 19.00m, 40, "/images/books/a-game-of-thrones.jpg", cId, "English", 1937),

        CreateBook("The Fellowship of the Ring", "J.R.R. Tolkien", null, "George Allen & Unwin", "Hardcover Archival",
            "978-0547928210", 432, 4.96, 8500, "The Lord of the Rings: Part I",
            "Frodo Baggins inherits the One Ring of Power and must brave perils across ancient realms alongside a fellowship of heroes to reach Mordor's fire.",
            "The towering high-water mark of modern mythopoeia and mythic heroism.",
            "A masterwork of linguistic majesty, moral resonance, and breathtaking world creation.",
            false, true, 25.00m, 38, "/images/books/a-game-of-thrones-ar.jpg", cId, "English", 1954),

        CreateBook("Ø³ÙŠØ¯ Ø§Ù„Ø®ÙˆØ§ØªÙ…: Ø±ÙÙ‚Ø© Ø§Ù„Ø®Ø§ØªÙ…", "Ø¬. Ø±. Ø±. ØªÙˆÙ„ÙƒÙŠÙ†", "Ø¹Ù…Ø±Ùˆ Ø®ÙŠØ±ÙŠ", "Ø¯Ø§Ø± Ø¢ÙØ§Ù‚ Ù„Ù„Ù†Ø´Ø±", "Hardcover",
            "978-9774652233", 540, 4.92, 2700, "Ù…Ù„Ø­Ù…Ø© Ø§Ù„Ø£Ø±Ø¶ Ø§Ù„ÙˆØ³Ø·Ù‰",
            "Ø§Ù„Ø¬Ø²Ø¡ Ø§Ù„Ø£ÙˆÙ„ Ù…Ù† Ù…Ù„Ø­Ù…Ø© Ø³ÙŠØ¯ Ø§Ù„Ø®ÙˆØ§ØªÙ…Ø› Ø­ÙŠØ« ÙŠÙ†Ø·Ù„Ù‚ ÙØ±ÙˆØ¯Ùˆ Ø¨Ø§ØºÙ†Ø² Ù…Ø¹ Ø±ÙÙ‚Ø© Ø§Ù„Ø®Ø§ØªÙ… Ù†Ø­Ùˆ Ø¬Ø¨Ù„ Ø§Ù„Ù‡Ù„Ø§Ùƒ Ù„Ø¥Ù†Ù‚Ø§Ø° Ø§Ù„Ø£Ø±Ø¶ Ø§Ù„ÙˆØ³Ø·Ù‰ Ù…Ù† Ø¨Ø·Ø´ Ø³Ø§ÙˆØ±ÙˆÙ† ÙˆÙ‚ÙˆÙ‰ Ø§Ù„Ø¸Ù„Ø§Ù….",
            "Ø§Ù„Ù†Øµ Ø§Ù„ØªØ£Ø³ÙŠØ³ÙŠ Ù„Ø£Ø¯Ø¨ Ø§Ù„ÙØ§Ù†ØªØ§Ø²ÙŠØ§ Ø§Ù„Ø¹Ø§Ù„Ù…ÙŠØ© ÙŠÙ†Ø¨Ø¶ Ø¨Ø§Ù„Ø­ÙŠØ§Ø© Ø¨Ù„ØºØ© Ø¹Ø±Ø¨ÙŠØ© Ø¯Ù‚ÙŠÙ‚Ø© ÙˆØ¬Ø°Ø§Ø¨Ø©.",
            "Ø±Ø­Ù„Ø© Ø¨Ø·ÙˆÙ„ÙŠØ© Ø£Ø³Ø·ÙˆØ±ÙŠØ© ØªØ­ØªÙÙŠ Ø¨Ø§Ù„ØµØ¯Ø§Ù‚Ø© ÙˆØ§Ù„ØªØ¶Ø­ÙŠØ© ÙˆØ§Ù„Ø¥ØµØ±Ø§Ø± ÙÙŠ Ù…ÙˆØ§Ø¬Ù‡Ø© Ø§Ù„Ø´Ø± Ø§Ù„Ù…Ø·Ù„Ù‚.",
            false, false, 27.00m, 30, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2012),

        CreateBook("ÙØ±Ø§Ù†ÙƒØ´ØªØ§ÙŠÙ† ÙÙŠ Ø¨ØºØ¯Ø§Ø¯", "Ø£Ø­Ù…Ø¯ Ø³Ø¹Ø¯Ø§ÙˆÙŠ", null, "Ù…Ù†Ø´ÙˆØ±Ø§Øª Ø§Ù„Ø¬Ù…Ù„", "Paperback",
            "978-9953298719", 352, 4.82, 3900, "Ø§Ù„Ø¨ÙˆÙƒØ± Ø§Ù„Ø¹Ø±Ø¨ÙŠØ© ÙˆÙØ§Ù†ØªØ§Ø²ÙŠØ§ Ø§Ù„Ø­Ø±Ø¨",
            "ÙŠÙ‚ÙˆÙ… Ø¨Ø§Ø¦Ø¹ Ø§Ù„Ø¹Ø§Ø¯ÙŠØ§Øª Ù‡Ø§Ø¯ÙŠ Ø§Ù„Ø¹ØªØ§Ùƒ Ø¨Ø¬Ù…Ø¹ Ø¨Ù‚Ø§ÙŠØ§ Ø¬Ø«Ø« Ø¶Ø­Ø§ÙŠØ§ Ø§Ù„Ø¹Ù†Ù ÙÙŠ Ø¨ØºØ¯Ø§Ø¯ ÙˆØªØ®ÙŠÙŠØ·Ù‡Ø§ Ù„ÙŠÙ†ØªØ¬ ÙƒØ§Ø¦Ù†Ø§Ù‹ ØºØ±ÙŠØ¨Ø§Ù‹ ØªØ¯Ø¨ ÙÙŠÙ‡ Ø§Ù„Ø±ÙˆØ­ Ù„ÙŠØ«Ø£Ø± Ù„ÙƒÙ„ Ø§Ù„Ø£Ø¬Ø²Ø§Ø¡ Ø§Ù„Ù…ÙÙ‚ÙˆØ¯Ø©.",
            "ÙØ§Ù†ØªØ§Ø²ÙŠØ§ Ø³ÙˆØ¯Ø§ÙˆÙŠØ© Ø¨Ø¯ÙŠØ¹Ø© ØªÙÙƒÙƒ Ø¯ÙˆØ§Ù…Ø© Ø§Ù„Ø¹Ù†Ù Ø§Ù„Ù…Ø¬ØªÙ…Ø¹ÙŠ Ø¨Ø°ÙƒØ§Ø¡ ÙˆØ¬Ø±Ø£Ø© Ø£Ø¯Ø¨ÙŠØ© Ù†Ø§Ø¯Ø±Ø©.",
            "Ø±ÙˆØ§ÙŠØ© Ø£ØµÙŠÙ„Ø© ØªØ¬Ù…Ø¹ Ø¨ÙŠÙ† Ø§Ù„Ø±Ø¹Ø¨ ÙˆØ§Ù„ØªØ­Ù„ÙŠÙ„ Ø§Ù„Ø³ÙŠØ§Ø³ÙŠ Ø§Ù„Ø¹Ù…ÙŠÙ‚ Ù„Ù„Ù…Ø£Ø³Ø§Ø© Ø§Ù„Ø¹Ø±Ø§Ù‚ÙŠØ©.",
            false, true, 20.00m, 35, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2013),

        CreateBook("The Name of the Wind", "Patrick Rothfuss", null, "DAW Books", "Hardcover (Clothbound)",
            "978-0756404741", 662, 4.89, 4400, "The Kingkiller Chronicle",
            "The autobiographical confession of Kvothe, famed wizard, musician, and fugitive, recounting his youth at the University and tragic pursuit of the elusive Chandrian.",
            "A breathtaking achievement in fantasy narration with prose as lyrical as a lute's melody.",
            "Rothfuss elevates heroic fantasy into a sumptuous, intimate literary meditation.",
            true, true, 27.00m, 28, "/images/books/the-hobbit-ar.jpg", cId, "English", 2007),

        CreateBook("A Game of Thrones", "George R.R. Martin", null, "Bantam Spectra", "Hardcover",
            "978-0553103540", 694, 4.90, 7100, "A Song of Ice and Fire",
            "Summers span decades and winter looms over Westeros, as noble dynasties clash for the Iron Throne while an ancient menace stirs beyond the Wall.",
            "A gritty, uncompromising reinvention of political realism within an epic fantasy universe.",
            "Martin crafts complex, morally ambiguous figures that redefine stakes and narrative tension.",
            false, true, 28.50m, 35, "/images/books/the-fellowship-of-the-ring.jpg", cId, "English", 1996),

        CreateBook("Ù„Ø¹Ø¨Ø© Ø§Ù„Ø¹Ø±ÙˆØ´", "Ø¬ÙˆØ±Ø¬ Ø±. Ø±. Ù…Ø§Ø±ØªÙ†", "Ù‡Ø´Ø§Ù… ÙÙ‡Ù…ÙŠ", "Ø¯Ø§Ø± Ø§Ù„ØªÙ†ÙˆÙŠØ±", "Hardcover",
            "978-6144720462", 850, 4.89, 3900, "Ø£ØºÙ†ÙŠØ© Ø§Ù„Ø¬Ù„ÙŠØ¯ ÙˆØ§Ù„Ù†Ø§Ø±",
            "ÙÙŠ Ù‚Ø§Ø±Ø© ÙˆÙŠØ³ØªØ±ÙˆØ³ Ø§Ù„Ø£Ø³Ø·ÙˆØ±ÙŠØ© Ø­ÙŠØ« ØªØªØµØ§Ø±Ø¹ Ø§Ù„Ø¹Ø§Ø¦Ù„Ø§Øª Ø§Ù„Ù†Ø¨ÙŠÙ„Ø© Ø¹Ù„Ù‰ Ø§Ù„Ø¹Ø±Ø´ Ø§Ù„Ø­Ø¯ÙŠØ¯ÙŠØŒ Ø¨ÙŠÙ†Ù…Ø§ ÙŠØ³ØªÙŠÙ‚Ø¸ Ø§Ù„Ø®Ø·Ø± Ø§Ù„Ù‚Ø¯ÙŠÙ… Ø®Ù„Ù Ø§Ù„Ø¬Ø¯Ø§Ø± Ø§Ù„Ø¬Ù„ÙŠØ¯ÙŠ Ø§Ù„Ø¹Ø¸ÙŠÙ… ÙÙŠ Ø§Ù„Ø´Ù…Ø§Ù„.",
            "Ù…Ù„Ø­Ù…Ø© Ø§Ù„ØµØ±Ø§Ø¹ Ø¹Ù„Ù‰ Ø§Ù„Ø³Ù„Ø·Ø© Ø¨ÙƒÙ„ Ù‚Ø³ÙˆØªÙ‡Ø§ ÙˆØ¯Ù‡Ø§Ø¦Ù‡Ø§ Ø¨ØªØ±Ø¬Ù…Ø© Ø¹Ø±Ø¨ÙŠØ© ÙØ§Ø¦Ù‚Ø© Ø§Ù„Ø±ÙˆØ¹Ø© ÙˆØ§Ù„Ø¨ÙŠØ§Ù†.",
            "Ø­Ø¨ÙƒØ© Ø³ÙŠØ§Ø³ÙŠØ© Ù…Ù„Ø­Ù…ÙŠØ© ØªØ¬Ù…Ø¹ Ø¨ÙŠÙ† Ø§Ù„Ù…ÙƒØ§Ø¦Ø¯ ÙˆØ§Ù„Ø¨Ø·ÙˆÙ„Ø© ÙˆØ§Ù„Ø£Ø³Ø§Ø·ÙŠØ± Ø§Ù„ØºØ§Ù…Ø¶Ø© Ø¨Ø¨Ø±Ø§Ø¹Ø©.",
            false, false, 32.00m, 30, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2015),

        CreateBook("The Way of Kings", "Brandon Sanderson", null, "Tor Books", "Hardcover Archival",
            "978-0765326355", 1007, 4.95, 5600, "The Stormlight Archive",
            "On storm-wracked Roshar, a disgraced slave, a highborn general, and an ambitious scholar discover their intertwined roles in reviving the lost Knights Radiant.",
            "A breathtaking tour de force in world construction, kinetic magic systems, and heroic spirit.",
            "Sanderson delivers an emotional, high-stakes spectacle of unmatched scope and precision.",
            false, true, 34.00m, 25, "/images/books/neuromancer.jpg", cId, "English", 2010),

        CreateBook("Ø®ÙˆÙ", "Ø£Ø³Ø§Ù…Ø© Ø§Ù„Ù…Ø³Ù„Ù…", null, "Ù…Ø±ÙƒØ² Ø§Ù„Ø£Ø¯Ø¨ Ø§Ù„Ø¹Ø±Ø¨ÙŠ", "Paperback",
            "978-6038165034", 310, 4.84, 6100, "Ø±ÙˆØ§ÙŠØ© ÙØ§Ù†ØªØ§Ø²ÙŠØ§ ÙˆØ±Ø¹Ø¨ Ø¹Ø±Ø¨ÙŠ",
            "Ø´Ø§Ø¨ Ù…Ø­Ø¨ Ù„Ù„Ù‚Ø±Ø§Ø¡Ø© ÙŠØªÙˆØ±Ø· Ø¹Ø¨Ø± ÙƒØªØ§Ø¨ ØºØ§Ù…Ø¶ ÙÙŠ Ø§Ù„Ø§ØªØµØ§Ù„ Ø¨Ø§Ù„Ø¹ÙˆØ§Ù„Ù… Ø§Ù„Ø³ÙÙ„ÙŠØ© ÙˆØ§Ù„Ù‚Ø±Ù†Ø§Ø¡ ÙˆØ§Ù„Ø¬Ù†ØŒ Ù„ØªØ¨Ø¯Ø£ Ø±Ø­Ù„Ø© Ù…Ø«ÙŠØ±Ø© ØªØªØ­Ø¯Ù‰ Ø§Ù„Ø­Ø¯ÙˆØ¯ Ø¨ÙŠÙ† Ø§Ù„Ø¹Ù‚Ù„ ÙˆØ§Ù„Ù…Ø¬Ù‡ÙˆÙ„.",
            "Ø±ÙˆØ§ÙŠØ© Ø­Ù‚Ù‚Øª Ø§Ù†ØªØ´Ø§Ø±Ø§Ù‹ Ø³Ø§Ø­Ù‚Ø§Ù‹ ÙÙŠ Ø§Ù„Ù…Ø´Ù‡Ø¯ Ø§Ù„Ø±ÙˆØ§Ø¦ÙŠ Ø§Ù„Ø®Ù„ÙŠØ¬ÙŠ ÙˆØ§Ù„Ø¹Ø±Ø¨ÙŠ Ø¨Ø£Ø³Ù„ÙˆØ¨Ù‡Ø§ Ø§Ù„Ø³Ù„Ø³.",
            "Ù…ØºØ§Ù…Ø±Ø© Ø³Ø±Ø¯ÙŠØ© Ù…Ù…ØªØ¹Ø© ØªØºÙˆØµ ÙÙŠ Ø§Ù„Ø£Ø³Ø§Ø·ÙŠØ± Ø§Ù„Ø´Ø¹Ø¨ÙŠØ© Ø¨Ø¬Ø±Ø£Ø© ÙˆØªØ´ÙˆÙŠÙ‚ Ù…ØªØµØ§Ø¹Ø¯.",
            false, false, 18.00m, 45, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2015),

        CreateBook("Ø¨Ø³Ø§ØªÙŠÙ† Ø¹Ø±Ø¨Ø³ØªØ§Ù†", "Ø£Ø³Ø§Ù…Ø© Ø§Ù„Ù…Ø³Ù„Ù…", null, "Ù…Ø±ÙƒØ² Ø§Ù„Ø£Ø¯Ø¨ Ø§Ù„Ø¹Ø±Ø¨ÙŠ", "Hardcover",
            "978-6038165027", 536, 4.86, 5400, "Ù…Ù„Ø­Ù…Ø© Ø§Ù„Ø³Ø§Ø­Ø±Ø§Øª Ø§Ù„ØªØ§Ø±ÙŠØ®ÙŠØ©",
            "ØµØ±Ø§Ø¹ Ù…Ù„Ø­Ù…ÙŠ ÙŠØ¯ÙˆØ± ÙÙŠ Ø´Ø¨Ù‡ Ø§Ù„Ø¬Ø²ÙŠØ±Ø© Ø§Ù„Ø¹Ø±Ø¨ÙŠØ© Ù‚Ø¨Ù„ Ø§Ù„Ø¥Ø³Ù„Ø§Ù… Ø¨ÙŠÙ† Ø³Ø§Ø­Ø±ØªÙŠÙ† Ø¹Ø¸ÙŠÙ…ØªÙŠÙ†Ø› Ø£ÙØ³Ø§Ø± Ø§Ù„ÙØ§Ø±Ø³ÙŠØ© ÙˆØ¯Ø¹Ø¬Ø§Ø¡ Ø§Ù„Ø¹Ø±Ø¨ÙŠØ©ØŒ ÙˆÙ…Ø§ ÙŠØªØ±ØªØ¨ Ø¹Ù„Ù‰ Ø°Ù„Ùƒ Ù…Ù† Ø­Ø±ÙˆØ¨ Ø³Ø­Ø±ÙŠØ© ÙˆØ«Ø§Ø±Ø§Øª.",
            "Ù…Ù„Ø­Ù…Ø© ÙØ§Ù†ØªØ§Ø²ÙŠØ§ ØªØ§Ø±ÙŠØ®ÙŠØ© Ø¹Ø±Ø¨ÙŠØ© Ø­Ø§ÙÙ„Ø© Ø¨Ø§Ù„ØªØ´ÙˆÙŠÙ‚ ÙˆØ§Ù„ØµØ±Ø§Ø¹Ø§Øª Ø§Ù„Ù…Ù„Ø­Ù…ÙŠØ© Ø§Ù„Ù…Ø«ÙŠØ±Ø©.",
            "Ø¨Ù†Ø§Ø¡ Ø¯Ø±Ø§Ù…ÙŠ ÙˆØ§Ø³Ø¹ Ø§Ù„Ø£ÙÙ‚ Ø£Ø¨Ø¯Ø¹ ÙÙŠ Ø§Ø³ØªÙ„Ù‡Ø§Ù… Ø§Ù„ØªØ±Ø§Ø« Ø§Ù„Ø£Ø³Ø·ÙˆØ±ÙŠ Ø§Ù„Ø¹Ø±Ø¨ÙŠ Ø§Ù„Ù‚Ø¯ÙŠÙ….",
            false, false, 22.00m, 35, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2015),

        CreateBook("Neuromancer", "William Gibson", null, "Ace Books", "Paperback",
            "978-0441569595", 271, 4.74, 3800, "Cyberpunk Genesis",
            "Burned-out console cowboy Case is recruited by a shadowy benefactor for one last desperate digital heist against a super-intelligent rogue AI in the matrix.",
            "The groundbreaking milestone that envisioned the internet, cyberspace, and neural interfaces.",
            "A stylistic triumph whose neon-lit vision continues to dictate modern sci-fi aesthetics.",
            false, false, 17.50m, 30, "/images/books/fahrenheit-451.jpg", cId, "English", 1984),

        CreateBook("The Three-Body Problem", "Cixin Liu", "Ken Liu", "Tor Books", "Hardcover",
            "978-0765382030", 400, 4.83, 4500, "Hugo Award Winner",
            "During China's Cultural Revolution, a covert astrophysical initiative makes contact with a dying planetary civilization, precipitating a slow-motion cosmic conflict.",
            "Hard science fiction operating at a breathtaking cosmic scale with mind-bending scope.",
            "A dazzling blend of advanced physics, sociopolitical history, and cosmic dread.",
            false, false, 23.00m, 28, "/images/books/stories-of-tomorrow.jpg", cId, "English", 2014)
    };

    // 5. MYSTERY & THRILLER (14 books)
    private static List<Product> GetMysteryThrillerBooks(int cId) => new()
    {
        CreateBook("The Silent Patient", "Alex Michaelides", null, "Celadon Books", "Hardcover",
            "978-1250301697", 336, 4.84, 7600, "Psychological Thriller Phenomenon",
            "Alicia Berenson's life is seemingly perfect until she shoots her husband five times and never speaks another word. Criminal psychotherapist Theo Faber is determined to unravel why.",
            "An impeccably paced, twist-laden psychological labyrinth with a devastating climax.",
            "A modern thriller masterclass that grips you by the throat and refuses to let go.",
            false, true, 19.50m, 50, "/images/books/the-silent-patient.jpg", cId, "English", 2019),

        CreateBook("Ø§Ù„Ù…Ø±ÙŠØ¶Ø© Ø§Ù„ØµØ§Ù…ØªØ©", "Ø£Ù„ÙŠÙƒØ³ Ù…Ø§ÙŠÙƒÙ„ÙŠØ¯ÙŠØ³", "Ù…Ø­Ù…Ø¯ Ù…ÙÙ„Ø­", "Ø¯Ø§Ø± Ù…Ø³ÙƒÙŠÙ„ÙŠØ§Ù†ÙŠ", "Paperback",
            "978-9938240979", 360, 4.85, 4800, "Ù„ØºØ² Ø§Ù„Ø¬Ø±ÙŠÙ…Ø© Ø§Ù„Ù†ÙØ³ÙŠØ©",
            "ØªØ·Ù„Ù‚ Ø§Ù„Ø±Ø³Ø§Ù…Ø© Ø£Ù„ÙŠØ³ÙŠØ§ Ø§Ù„Ù†Ø§Ø± Ø¹Ù„Ù‰ Ø²ÙˆØ¬Ù‡Ø§ Ø«Ù… ØªÙ„ØªØ²Ù… ØµÙ…ØªØ§Ù‹ Ù…Ø·Ø¨Ù‚Ø§Ù‹ Ù„Ø³Ù†ÙˆØ§ØªØŒ ÙÙŠØ­Ø§ÙˆÙ„ Ø§Ù„Ù…Ø¹Ø§Ù„Ø¬ Ø§Ù„Ù†ÙØ³ÙŠ Ø«ÙŠÙˆ ÙØ§Ø¨Ø± ÙƒØ³Ø± ØµÙ…ØªÙ‡Ø§ ÙˆØ§ÙƒØªØ´Ø§Ù Ø§Ù„Ø¯ÙˆØ§ÙØ¹ Ø§Ù„Ø®ÙÙŠØ© ÙˆØ±Ø§Ø¡ Ø§Ù„Ù…Ø£Ø³Ø§Ø©.",
            "Ø±ÙˆØ§ÙŠØ© ØºÙ…ÙˆØ¶ Ù…Ø°Ù‡Ù„Ø© Ø­Ø¨ÙƒØª Ø¨Ù…Ù‡Ø§Ø±Ø© Ø¹Ø§Ù„ÙŠØ© ØªÙØ§Ø¬Ø¦ Ø§Ù„Ù‚Ø§Ø±Ø¦ Ø¨Ù…Ù†Ø¹Ø·Ù Ø³Ø±Ø¯ÙŠ ØºÙŠØ± Ù…ØªÙˆÙ‚Ø¹.",
            "ØªØ±Ø¬Ù…Ø© Ø¹Ø±Ø¨ÙŠØ© Ù…ØªÙ‚Ù†Ø© Ø­Ø§ÙØ¸Øª Ø¹Ù„Ù‰ Ø§Ù„ØªÙˆØªØ± Ø§Ù„Ù†ÙØ³ÙŠ Ø§Ù„Ù…Ø´Ø­ÙˆÙ† Ø­ØªÙ‰ Ø§Ù„ØµÙØ­Ø© Ø§Ù„Ø£Ø®ÙŠØ±Ø©.",
            false, true, 19.00m, 42, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2020),

        CreateBook("And Then There Were None", "Agatha Christie", null, "Collins Crime Club", "Paperback",
            "978-0062073488", 272, 4.91, 6200, "Queen of Crime's Masterwork",
            "Ten strangers are lured to an isolated mansion on an island off the Devon coast. Each harbors a dark secret, and one by one they begin to die according to a sinister nursery rhyme.",
            "Christie's crowning structural triumph and the greatest locked-room mystery ever penned.",
            "Flawless deductive elegance and relentless escalating paranoia on a storm-swept isle.",
            false, false, 16.50m, 45, "/images/books/and-then-there-were-none.jpg", cId, "English", 1939),

        CreateBook("Ø«Ù… Ù„Ù… ÙŠØ¨Ù‚ Ø£Ø­Ø¯", "Ø£Ø¬Ø§Ø«Ø§ ÙƒØ±ÙŠØ³ØªÙŠ", "Ø¯Ø§Ø± Ø§Ù„Ø£Ø¬ÙŠØ§Ù„", "Ø¯Ø§Ø± Ø§Ù„Ø£Ø¬ÙŠØ§Ù„", "Paperback",
            "978-9953410524", 240, 4.90, 5100, "Ù„ØºØ² Ø¬Ø²ÙŠØ±Ø© Ø§Ù„Ù…ÙˆØª",
            "Ø¹Ø´Ø±Ø© ØºØ±Ø¨Ø§Ø¡ ØªØ¬Ù…Ø¹Ù‡Ù… Ø¯Ø¹ÙˆØ© ØºØ§Ù…Ø¶Ø© ÙÙŠ Ù‚ØµØ± Ù…Ø¹Ø²ÙˆÙ„ Ø¹Ù„Ù‰ Ø¬Ø²ÙŠØ±Ø© Ù†Ø§Ø¦ÙŠØ©ØŒ Ù„ØªØ¨Ø¯Ø£ Ø¬Ø±Ø§Ø¦Ù… Ù‚ØªÙ„ Ù…ØªØªØ§Ù„ÙŠØ© ÙˆÙ…Ø­ÙŠØ±Ø© ØªØªØ¨Ø¹ Ø£Ù†Ø´ÙˆØ¯Ø© Ø£Ø·ÙØ§Ù„ Ù‚Ø¯ÙŠÙ…Ø© Ø¯ÙˆÙ† ÙˆØ¬ÙˆØ¯ Ø£ÙŠ Ø´Ø®Øµ Ø¢Ø®Ø±.",
            "Ø¯Ø±Ø© Ø§Ù„Ø±ÙˆØ§ÙŠØ§Øª Ø§Ù„Ø¨ÙˆÙ„ÙŠØ³ÙŠØ© ÙÙŠ Ø§Ù„Ø¹Ø§Ù„Ù… Ø§Ù„ØªÙŠ Ø¨Ø±Ù‡Ù†Øª Ø¹Ù„Ù‰ Ø¹Ø¨Ù‚Ø±ÙŠØ© Ø£Ø¬Ø§Ø«Ø§ ÙƒØ±ÙŠØ³ØªÙŠ Ø§Ù„Ø§Ø³ØªØ«Ù†Ø§Ø¦ÙŠØ©.",
            "Ø­Ø¨ÙƒØ© Ø¹Ø¨Ù‚Ø±ÙŠØ© ÙˆÙ†Ù‡Ø§ÙŠØ© ØµØ§Ø¹Ù‚Ø© ØªØ¨Ø±Ø² ÙƒÙŠÙ ÙŠÙ…ÙƒÙ† Ù„Ù„Ø¹Ø¯Ø§Ù„Ø© Ø§Ù„Ù…ÙÙ‚ÙˆØ¯Ø© Ø£Ù† ØªØ£Ø®Ø° Ø·Ø§Ø¨Ø¹Ø§Ù‹ Ù…Ø®ÙŠÙØ§Ù‹.",
            false, false, 15.00m, 40, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2003),

        CreateBook("The Da Vinci Code", "Dan Brown", null, "Doubleday", "Hardcover",
            "978-0307474278", 489, 4.75, 6800, "Symbology & Conspiracies",
            "While in Paris, Harvard symbologist Robert Langdon is awakened by an urgent call: the curator of the Louvre has been murdered, leaving behind enigmatic clues and codes.",
            "A heart-pounding intellectual treasure hunt across the art and hidden history of Europe.",
            "Exhilarating narrative momentum that made art history and symbology thrilling global obsessions.",
            false, false, 21.00m, 40, "/images/books/the-da-vinci-code.jpg", cId, "English", 2003),

        CreateBook("Ø´ÙØ±Ø© Ø¯Ø§ÙÙ†Ø´ÙŠ", "Ø¯Ø§Ù† Ø¨Ø±Ø§ÙˆÙ†", "Ø³Ù…Ø© Ù…Ø­Ù…Ø¯ Ø¹Ø¨Ø¯ Ø±Ø¨Ù‡", "Ø§Ù„Ø¯Ø§Ø± Ø§Ù„Ø¹Ø±Ø¨ÙŠØ© Ù„Ù„Ø¹Ù„ÙˆÙ… Ù†Ø§Ø´Ø±ÙˆÙ†", "Hardcover",
            "978-9953299723", 490, 4.76, 5200, "Ø£Ù„ØºØ§Ø² Ø§Ù„Ø±Ù…ÙˆØ² ÙˆØ§Ù„ØªØ§Ø±ÙŠØ®",
            "Ø¬Ø±ÙŠÙ…Ø© Ù‚ØªÙ„ ÙÙŠ Ù…ØªØ­Ù Ø§Ù„Ù„ÙˆÙØ± ØªØ·Ù„Ù‚ Ø³Ø¨Ø§Ù‚Ø§Ù‹ Ù…Ø­Ù…ÙˆÙ…Ø§Ù‹ ÙÙŠ Ø¨Ø§Ø±ÙŠØ³ ÙˆÙ„Ù†Ø¯Ù† ÙŠÙ‚ÙˆØ¯Ù‡ Ø¹Ø§Ù„Ù… Ø§Ù„Ø±Ù…ÙˆØ² Ø±ÙˆØ¨Ø±Øª Ù„Ø§Ù†ØºØ¯ÙˆÙ† Ù„ÙÙƒ Ø´ÙØ±Ø§Øª Ø³Ø±ÙŠØ© ØªØ­Ù…ÙŠ Ø³Ø±Ø§Ù‹ ØªØ§Ø±ÙŠØ®ÙŠØ§Ù‹ Ø¹Ø±ÙŠÙ‚Ø§Ù‹.",
            "Ø±ÙˆØ§ÙŠØ© Ø§Ù„Ø¥Ø«Ø§Ø±Ø© Ø§Ù„Ø£Ø´Ù‡Ø± ÙÙŠ Ù…Ø·Ù„Ø¹ Ø§Ù„Ø£Ù„ÙÙŠØ© Ø§Ù„ØªÙŠ Ù…Ø²Ø¬Øª Ø¨ÙŠÙ† Ø§Ù„ÙÙ† ÙˆØ§Ù„ØªØ§Ø±ÙŠØ® ÙˆØ§Ù„Ù…Ø·Ø§Ø±Ø¯Ø§Øª Ø§Ù„Ø¨ÙˆÙ„ÙŠØ³ÙŠØ©.",
            "Ø¥ÙŠÙ‚Ø§Ø¹ Ø³Ø±ÙŠØ¹ ÙˆÙ…Ø¹Ù„ÙˆÙ…Ø§Øª ØªØ§Ø±ÙŠØ®ÙŠØ© Ù…Ø´ÙˆÙ‚Ø© ØªØ¬Ø¹Ù„Ùƒ Ù…Ø³Ù…Ø±Ø§Ù‹ Ø­ØªÙ‰ Ø­Ù„ Ø§Ù„Ù„ØºØ² Ø§Ù„Ø£Ø®ÙŠØ±.",
            false, false, 20.50m, 35, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2004),

        CreateBook("Gone Girl", "Gillian Flynn", null, "Crown Publishing Group", "Hardcover",
            "978-0307588371", 432, 4.80, 5500, "Domestic Suspense Landmark",
            "On a warm summer morning in North Carthage, Missouri, it is Nick and Amy Dunne's fifth wedding anniversary. Amy disappears, and under police pressure Nick's lies unravel.",
            "A razor-sharp, darkly toxic dissection of modern marriage, media circus, and psychopathy.",
            "Brilliantly plotted with one of modern fiction's most iconic and unnerving narrators.",
            false, false, 20.00m, 32, "/images/books/gone-girl.jpg", cId, "English", 2012),

        CreateBook("Ø³Ø± Ø§Ù„ØºØ±ÙØ© Ù¢Ù Ù§", "Ø£Ø­Ù…Ø¯ Ø®Ø§Ù„Ø¯ ØªÙˆÙÙŠÙ‚", null, "Ø¯Ø§Ø± ÙƒÙŠØ§Ù†", "Paperback",
            "978-9776407220", 210, 4.82, 4700, "ØºÙ…ÙˆØ¶ Ø§Ù„ÙÙ†Ø¯Ù‚ Ø§Ù„Ø¹ØªÙŠÙ‚",
            "ÙÙŠ ÙÙ†Ø¯Ù‚ Ù„ÙˆØ¯Ø¬ Ø¨Ù…Ø±Ø³Ù‰ Ù…Ø·Ø±ÙˆØ­ØŒ ØªØ±ÙØ¶ Ø¥Ø¯Ø§Ø±Ø© Ø§Ù„ÙÙ†Ø¯Ù‚ Ø¥ØºÙ„Ø§Ù‚ Ø§Ù„ØºØ±ÙØ© 207 Ø±ØºÙ… Ø§Ù„Ø£Ø­Ø¯Ø§Ø« Ø§Ù„Ù…Ø±Ø¹Ø¨Ø© Ø§Ù„ØªÙŠ ØªØ­Ø¯Ø« Ù„ÙƒÙ„ Ù…Ù† ÙŠÙ‚ÙŠÙ… ÙÙŠÙ‡Ø§ØŒ ÙˆÙŠØ­Ø§ÙˆÙ„ Ù…ÙˆØ¸Ù Ø§Ù„Ø§Ø³ØªÙ‚Ø¨Ø§Ù„ Ø¬Ù…Ø§Ù„ Ø§Ù„ØµÙˆØ§Ù ÙƒØ´Ù Ø§Ù„Ø³Ø±.",
            "Ø£Ø¯Ø¨ Ø±Ø¹Ø¨ Ù†ÙØ³ÙŠ ÙˆØªØ´ÙˆÙŠÙ‚ Ù…Ù…ØªØ¹ ØµØ§ØºÙ‡ Ø§Ù„Ø¹Ø±Ø§Ø¨ Ø¨Ø£Ø³Ù„ÙˆØ¨Ù‡ Ø§Ù„Ù…ØµØ±ÙŠ Ø§Ù„Ø¹Ø°Ø¨ ÙˆØ§Ù„Ø±ØµÙŠÙ†.",
            "Ù‚ØµØµ Ù…Ø´ÙˆÙ‚Ø© ÙˆÙ…ØªØ±Ø§Ø¨Ø·Ø© ØªØ¬Ø¹Ù„Ùƒ ØªØªØ±Ù‚Ø¨ ÙƒÙ„ Ù†Ø²ÙŠÙ„ Ø¬Ø¯ÙŠØ¯ ÙŠØ¯Ø®Ù„ ØªÙ„Ùƒ Ø§Ù„ØºØ±ÙØ© Ø§Ù„Ù…Ù„Ø¹ÙˆÙ†Ø©.",
            false, false, 15.50m, 38, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2008),

        CreateBook("Ø£Ø³Ø·ÙˆØ±Ø© Ø§Ù„Ù†Ø¯Ø§Ù‡Ø©", "Ø£Ø­Ù…Ø¯ Ø®Ø§Ù„Ø¯ ØªÙˆÙÙŠÙ‚", null, "Ø§Ù„Ù…Ø¤Ø³Ø³Ø© Ø§Ù„Ø¹Ø±Ø¨ÙŠØ© Ø§Ù„Ø­Ø¯ÙŠØ«Ø©", "Paperback",
            "978-9771101031", 140, 4.88, 5900, "Ø³Ù„Ø³Ù„Ø© Ù…Ø§ ÙˆØ±Ø§Ø¡ Ø§Ù„Ø·Ø¨ÙŠØ¹Ø©",
            "ÙŠØ®ÙˆØ¶ Ø·Ø¨ÙŠØ¨ Ø£Ù…Ø±Ø§Ø¶ Ø§Ù„Ø¯Ù… Ø§Ù„Ø¹Ø¬ÙˆØ² Ø±ÙØ¹Øª Ø¥Ø³Ù…Ø§Ø¹ÙŠÙ„ Ù…ØºØ§Ù…Ø±Ø© ØºØ§Ù…Ø¶Ø© ÙÙŠ Ø§Ù„Ø±ÙŠÙ Ø§Ù„Ù…ØµØ±ÙŠ Ù„Ù„ØªØ­Ù‚ÙŠÙ‚ ÙÙŠ Ø£Ø³Ø·ÙˆØ±Ø© Ø§Ù„Ù†Ø¯Ø§Ù‡Ø© Ø§Ù„ØªÙŠ ØªØ³Ù„Ø¨ Ø¹Ù‚ÙˆÙ„ Ø§Ù„Ø´Ø¨Ø§Ù† ÙˆØªØ¬Ø±Ù‡Ù… Ø¥Ù„Ù‰ Ø­ØªÙÙ‡Ù….",
            "Ø§Ù„Ø¹Ø¯Ø¯ Ø§Ù„ÙƒÙ„Ø§Ø³ÙŠÙƒÙŠ Ø§Ù„Ø£Ø¨Ø±Ø² ÙÙŠ Ø³Ù„Ø³Ù„Ø© Ù…Ø§ ÙˆØ±Ø§Ø¡ Ø§Ù„Ø·Ø¨ÙŠØ¹Ø© Ø§Ù„ØªÙŠ Ø´ÙƒÙ„Øª ÙˆØ¹ÙŠ Ø£Ø¬ÙŠØ§Ù„ Ù…Ù† Ø§Ù„Ù‚Ø±Ø§Ø¡.",
            "Ù…Ø²ÙŠØ¬ ÙØ±ÙŠØ¯ Ù…Ù† Ø§Ù„Ø³Ø®Ø±ÙŠØ© ÙˆØ§Ù„Ø´Ùƒ Ø§Ù„Ø¹Ù„Ù…ÙŠ ÙˆØ§Ù„ØºÙ…ÙˆØ¶ Ø§Ù„Ø±ÙŠÙÙŠ Ø§Ù„Ø£ØµÙŠÙ„.",
            false, false, 12.00m, 45, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 1993),

        CreateBook("The Girl with the Dragon Tattoo", "Stieg Larsson", "Reg Keeland", "Vintage", "Paperback",
            "978-0307949486", 672, 4.83, 4900, "Millennium Series: Book 1",
            "Disgraced financial journalist Mikael Blomkvist teams up with fiercely brilliant hacker Lisbeth Salander to investigate a four-decade-old disappearance in a wealthy Swedish dynasty.",
            "A formidable, hard-boiled mystery featuring modern crime fiction's most unforgettable heroine.",
            "Dark, intricate, and utterly absorbing; Nordic noir at its absolute pinnacle.",
            false, false, 23.50m, 30, "/images/books/room-207.svg", cId, "English", 2005),

        CreateBook("The Guest List", "Lucy Foley", null, "William Morrow", "Hardcover",
            "978-0062868930", 336, 4.68, 3800, "Locked-Room Wedding Mystery",
            "A glamorous celebrity wedding on a storm-lashed island off the rugged Irish coast turns deadly as old resentments and hidden secrets boil over into murder.",
            "A sharp, atmospheric contemporary Agatha Christie homage soaked in coastal dread.",
            "Multiple perspectives build mounting suspense to an explosive, satisfying conclusion.",
            false, false, 18.50m, 32, "/images/books/vertigo-ahmed-mourad.jpg", cId, "English", 2020),

        CreateBook("Ø¬Ø±ÙŠÙ…Ø© ÙÙŠ Ù‚Ø·Ø§Ø± Ø§Ù„Ø´Ø±Ù‚ Ø§Ù„Ø³Ø±ÙŠØ¹", "Ø£Ø¬Ø§Ø«Ø§ ÙƒØ±ÙŠØ³ØªÙŠ", "Ø¯Ø§Ø± Ø§Ù„Ø£Ø¬ÙŠØ§Ù„", "Ø¯Ø§Ø± Ø§Ù„Ø£Ø¬ÙŠØ§Ù„", "Paperback",
            "978-9953410531", 260, 4.89, 4400, "ØªØ­Ù‚ÙŠÙ‚Ø§Øª Ù‡ÙŠØ±ÙƒÙŠÙˆÙ„ Ø¨ÙˆØ§Ø±Ùˆ",
            "ØªØªÙˆÙ‚Ù Ø¹Ø¬Ù„Ø§Øª Ù‚Ø·Ø§Ø± Ø§Ù„Ø´Ø±Ù‚ Ø§Ù„Ø³Ø±ÙŠØ¹ ÙÙŠ Ø§Ù„Ø«Ù„ÙˆØ¬ Ø§Ù„ÙŠÙˆØºÙˆØ³Ù„Ø§ÙÙŠØ© Ù„ÙŠØ¹Ø«Ø± Ø¹Ù„Ù‰ Ù…Ø³Ø§ÙØ± Ø£Ù…Ø±ÙŠÙƒÙŠ Ù…Ù‚ØªÙˆÙ„Ø§Ù‹ØŒ ÙÙŠØªÙˆÙ„Ù‰ Ø§Ù„Ù…Ø­Ù‚Ù‚ Ø§Ù„Ø¨Ù„Ø¬ÙŠÙƒÙŠ Ø§Ù„Ø¹Ø¨Ù‚Ø±ÙŠ Ù‡ÙŠØ±ÙƒÙŠÙˆÙ„ Ø¨ÙˆØ§Ø±Ùˆ Ø§Ø³ØªØ¬ÙˆØ§Ø¨ Ø±ÙƒØ§Ø¨ Ø§Ù„Ø¹Ø±Ø¨Ø© Ø§Ù„ÙØ§Ø®Ø±Ø©.",
            "Ø¥Ø­Ø¯Ù‰ Ø£Ø¹Ø¸Ù… ÙˆØ£Ø´Ù‡Ø± Ø­Ø¨ÙƒØ§Øª Ø§Ù„ØªØ­Ø±ÙŠ Ø§Ù„Ø§Ø³ØªÙ†ØªØ§Ø¬ÙŠ Ø§Ù„ØªÙŠ ØµØ§ØºØªÙ‡Ø§ Ù…Ù„ÙƒØ© Ø§Ù„Ø¬Ø±ÙŠÙ…Ø© Ø§Ù„Ø¹Ø§Ù„Ù…ÙŠØ©.",
            "Ù†Ù‡Ø§ÙŠØ© Ø§Ø³ØªØ«Ù†Ø§Ø¦ÙŠØ© ÙˆØºÙŠØ± Ù…Ø³Ø¨ÙˆÙ‚Ø© ØªØ¯Ø±Ø³ ÙÙŠ Ù…Ø¯Ø§Ø±Ø³ ÙƒØªØ§Ø¨Ø© Ø§Ù„Ø£Ø¯Ø¨ Ø§Ù„Ø¨ÙˆÙ„ÙŠØ³ÙŠ.",
            false, false, 15.00m, 38, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2002),

        CreateBook("The Maidens", "Alex Michaelides", null, "Celadon Books", "Hardcover",
            "978-1250304452", 352, 4.62, 3300, "Gothic University Mystery",
            "Group therapist Mariana Andros investigates the murder of a student at Cambridge, convinced the culprit is charismatic Greek tragedy professor Edward Fosca and his secret society.",
            "A brooding academic noir saturated with Euripidean tragedy and dark collegiate atmosphere.",
            "Michaelides masterfully summons the shadowy allure of Cambridge courtyards and ancient rites.",
            false, false, 19.00m, 28, "/images/books/sherlock-holmes-ar.jpg", cId, "English", 2021),

        CreateBook("ÙÙŠØ±ØªÙŠØ¬Ùˆ", "Ø£Ø­Ù…Ø¯ Ù…Ø±Ø§Ø¯", null, "Ø¯Ø§Ø± Ø§Ù„Ø´Ø±ÙˆÙ‚", "Paperback",
            "978-9770921203", 390, 4.78, 4100, "Ø¥Ø«Ø§Ø±Ø© ÙˆØªØ´ÙˆÙŠÙ‚ Ù…ØµØ±ÙŠ",
            "ÙŠÙ„ØªÙ‚Ø· Ø§Ù„Ù…ØµÙˆØ± Ø§Ù„Ø´Ø§Ø¨ Ø£Ø­Ù…Ø¯ ÙƒÙ…Ø§Ù„ ØµÙˆØ±Ø§Ù‹ Ù„Ù…Ø¹Ø±ÙƒØ© Ù…Ø³Ù„Ø­Ø© Ø¯Ø§Ù…ÙŠØ© Ø¨ÙŠÙ† ÙƒØ¨Ø§Ø± Ø±Ø¬Ø§Ù„ Ø§Ù„Ø£Ø¹Ù…Ø§Ù„ ÙÙŠ Ø­Ø§Ù†Ø© ÙÙŠØ±ØªÙŠØ¬Ùˆ Ø§Ù„Ø±Ø§Ù‚ÙŠØ©ØŒ Ù„ÙŠØ¬Ø¯ Ù†ÙØ³Ù‡ Ù…Ø·Ø§Ø±Ø¯Ø§Ù‹ Ø¨Ø´Ø¨ÙƒØ© Ù…Ù† Ø§Ù„ÙØ³Ø§Ø¯ ÙˆØ£Ø³Ø±Ø§Ø± Ø§Ù„Ù†ÙÙˆØ°.",
            "Ø§Ù„Ø±ÙˆØ§ÙŠØ© Ø§Ù„Ø£ÙˆÙ„Ù‰ Ø§Ù„ØªÙŠ Ø¯Ø´Ù†Øª Ø¹ØµØ± Ø£Ø¯Ø¨ Ø§Ù„Ø¥Ø«Ø§Ø±Ø© ÙˆØ§Ù„ØªØ´ÙˆÙŠÙ‚ Ø§Ù„Ù…Ø¹Ø§ØµØ± ÙÙŠ Ù…ØµØ±.",
            "Ø­Ø±ÙƒØ© Ø³ÙŠÙ†Ù…Ø§Ø¦ÙŠØ© Ø³Ø±ÙŠØ¹Ø© ÙˆØ£Ø³Ù„ÙˆØ¨ Ù…Ø´ÙˆÙ‚ ÙŠØ±Ø³Ù… ÙƒÙˆØ§Ù„ÙŠØ³ Ø§Ù„Ø¹Ø§Ù„Ù… Ø§Ù„Ø³Ø±ÙŠ Ù„Ù„Ù†ÙÙˆØ° ÙˆØ§Ù„Ù…Ø§Ù„.",
            false, false, 18.00m, 35, "/images/books/shadow-of-the-wind.svg", cId, "Arabic", 2007)
    };
}
