using Bogus;
using Microsoft.EntityFrameworkCore;

/*
    THIS WAS AI GENERATED, VIA CLAUDE. SIMPLY FOR SEEDING PURPOSES FOR PERFORMANCE TESTS
 */
public static class DbSeeder
{
    public static async Task SeedAsync(
        AppDbContext db,
        Func<string, string> hashPassword,   // use the same hasher as your login
        int users = 1000, int books = 5000, int reviews = 50000)
    {
        if (await db.Set<Book>().AnyAsync())
        {
            Console.WriteLine("Database already has data, skipping seed.");
            return;
        }

        Randomizer.Seed = new Random(42);    // same data on every run
        db.ChangeTracker.AutoDetectChangesEnabled = false;

        // Hash once, reuse for all users (hashing 1000x would be slow)
        var passwordHash = hashPassword("Password1!");

        // ---------- Users ----------
        var userFaker = new Faker<User>()
            .RuleFor(u => u.Name, f =>
            {
                var n = f.Internet.UserName();
                if (n.Length < 3) n = n.PadRight(3, 'x');
                return n.Length > 64 ? n[..64] : n;
            })
            .RuleFor(u => u.YearOfBirth, f => f.Random.Int(1950, 2008))
            .RuleFor(u => u.PasswordHash, _ => passwordHash)
            .RuleFor(u => u.IsBlocked, _ => false)
            .RuleFor(u => u.Role, _ => Role.User);

        var userList = userFaker.Generate(users);
        for (int i = 0; i < userList.Count; i++)
            userList[i].Email = $"user{i}@loadtest.com";   // unique and predictable

        // Make sure the account your JMeter plan uses exists
        userList[0].Email = "test@gmail.com";
        userList[0].Name = "test";

        await InsertInBatches(db, userList);

        // ---------- Books ----------
        var bookFaker = new Faker<Book>()
            .RuleFor(b => b.Name, f => f.Lorem.Sentence(3, 4).TrimEnd('.'))
            .RuleFor(b => b.Summary, f => f.Lorem.Paragraphs(1, 3))
            .RuleFor(b => b.Publisher, f => f.Company.CompanyName())
            .RuleFor(b => b.YearOfRelease, f => f.Random.Int(1950, 2026))
            .RuleFor(b => b.NumberOfPage, f => f.Random.Int(40, 1200))
            .RuleFor(b => b.Isbn, f => f.Random.Long(9_780_000_000_000, 9_799_999_999_999));

        var bookList = bookFaker.Generate(books);
        // ensure unique ISBNs in case you have a unique index
        for (int i = 0; i < bookList.Count; i++)
            bookList[i].Isbn = 9_780_000_000_000 + i;

        await InsertInBatches(db, bookList);

        // ---------- Reviews ----------
        var userIds = await db.Set<User>().AsNoTracking().Select(u => u.Id).ToListAsync();
        var bookIds = await db.Set<Book>().AsNoTracking().Select(b => b.Id).ToListAsync();

        var f2 = new Faker();
        var used = new HashSet<(long, long)>();   // avoid duplicate (user, book) in case of a unique rule
        var reviewList = new List<Review>(reviews);
        var maxPairs = (long)userIds.Count * bookIds.Count;
        var target = (int)Math.Min(reviews, maxPairs);

        while (reviewList.Count < target)
        {
            var uid = f2.PickRandom(userIds);
            var bid = f2.PickRandom(bookIds);
            if (!used.Add((uid, bid))) continue;

            reviewList.Add(new Review
            {
                UserId = uid,
                BookId = bid,
                Star = f2.Random.Int(0, 5),
                Text = f2.Lorem.Paragraph(f2.Random.Int(1, 4)),
                TimeToRead = f2.Random.Float(0.5f, 40f),
                DateOfReview = f2.Date.Past(2).ToUniversalTime(),
                IsDeleted = false,
                wasEdited = false
            });
        }

        await InsertInBatches(db, reviewList);

        Console.WriteLine($"Seeded {userList.Count} users, {bookList.Count} books, {reviewList.Count} reviews.");
    }

    private static async Task InsertInBatches<T>(AppDbContext db, List<T> items, int batchSize = 1000) where T : class
    {
        foreach (var chunk in items.Chunk(batchSize))
        {
            db.Set<T>().AddRange(chunk);
            await db.SaveChangesAsync();
            db.ChangeTracker.Clear();   // keeps memory flat
        }
    }
}
