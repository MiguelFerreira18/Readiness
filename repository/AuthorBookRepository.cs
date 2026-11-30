using Microsoft.EntityFrameworkCore;
using readiness.model;

public class AuthorBookRepository
{
    private readonly AppDbContext _context;

    public AuthorBookRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> BookExistsAsync(
        long bookId,
        CancellationToken cancellationToken)
    {
        return _context.Books
            .AnyAsync(book => book.Id == bookId, cancellationToken);
    }

    public Task<AuthorBook?> GetByBookIdAsync(
        long bookId,
        CancellationToken cancellationToken)
    {
        return _context.AuthorBooks
            .AsNoTracking()
            .FirstOrDefaultAsync(
                authorBook => authorBook.BookId == bookId,
                cancellationToken);
    }

    public Task<bool> UserHasClaimAsync(
        long userId,
        CancellationToken cancellationToken)
    {
        return _context.AuthorBooks
            .AnyAsync(
                authorBook => authorBook.UserId == userId,
                cancellationToken);
    }

    public async Task AddAsync(
        AuthorBook authorBook,
        CancellationToken cancellationToken)
    {
        _context.AuthorBooks.Add(authorBook);
        await _context.SaveChangesAsync(cancellationToken);
    }
}