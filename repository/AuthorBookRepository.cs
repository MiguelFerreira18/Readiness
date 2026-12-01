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
        long bookId)
    {
        return _context.Books
            .AnyAsync(book => book.Id == bookId);
    }

    public Task<AuthorBook?> GetByBookIdAsync(
        long bookId)
    {
        return _context.AuthorBooks
            .AsNoTracking()
            .FirstOrDefaultAsync(
                authorBook => authorBook.BookId == bookId);
    }

    public Task<bool> UserHasClaimAsync(
        long userId)
    {
        return _context.AuthorBooks
            .AnyAsync(
                authorBook => authorBook.UserId == userId);
    }

    public async Task AddAsync(
        AuthorBook authorBook)
    {
        _context.AuthorBooks.Add(authorBook);
        await _context.SaveChangesAsync();
    }

    public Task<User?> GetUserByIdAsync(
    long userId)
    {
        return _context.Users
            .FirstOrDefaultAsync(user => user.Id == userId);
    }

    public Task<AuthorBook?> GetByUserIdAsync(
        long userId)
    {
        return _context.AuthorBooks
            .AsNoTracking()
            .FirstOrDefaultAsync(
                authorBook => authorBook.UserId == userId);
    }

    public async Task AssignAsync(
        User user,
        long bookId)
    {
        user.Role = Role.Author;

        _context.AuthorBooks.Add(new AuthorBook
        {
            UserId = user.Id,
            BookId = bookId
        });

        await _context.SaveChangesAsync();
    }
}
