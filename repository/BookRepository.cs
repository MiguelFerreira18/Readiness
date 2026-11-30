using Microsoft.EntityFrameworkCore;

public class BookRepository
{
    private readonly AppDbContext _context;

    public BookRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<BookSearchResponseDto>> SearchAsync(
        string query,
        CancellationToken cancellationToken)
    {
        var term = query.Trim();

        var books = _context.Books
            .AsNoTracking()
            .Where(book =>
                book.Name.Contains(term) ||
                (book.Publisher != null &&
                 book.Publisher.Contains(term)));

        if (long.TryParse(term, out var isbn))
        {
            books = books.Where(book =>
                book.Name.Contains(term) ||
                (book.Publisher != null &&
                 book.Publisher.Contains(term)) ||
                book.Isbn == isbn);
        }

        return books
            .OrderBy(book => book.Name)
            .Take(20)
            .Select(book => new BookSearchResponseDto(
                book.Id,
                book.Name,
                book.Publisher,
                book.YearOfRelease,
                book.Isbn,
                _context.AuthorBooks.Any(
                    authorBook => authorBook.BookId == book.Id)))
            .ToListAsync(cancellationToken);
    }
}