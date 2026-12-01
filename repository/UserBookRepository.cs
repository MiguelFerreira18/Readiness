using Microsoft.EntityFrameworkCore;

public interface IUserBookRepository
{
    public Task SetBookStatusAsync(long userId, long bookId, BookStatus status);
    public Task RemoveBookStatusAsync(long userId, long bookId, BookStatus status);
    public Task<List<Book>> GetBooksByStatusAsync(long userId, BookStatus status);
    public Task<bool> isBookOnUser(long userId, long bookId);
}


public class UserBookRepository : IUserBookRepository
{
    private readonly AppDbContext _context;

    public UserBookRepository(AppDbContext context)
    {
        _context = context;
    }


    public async Task SetBookStatusAsync(long userId, long bookId, BookStatus status)
    {
        var userBook = await _context.UserBooks
            .FirstOrDefaultAsync(ub => ub.UserId == userId && ub.BookId == bookId);

        if (userBook != null)
        {
            userBook.Status = status;
        }
        else
        {
            _context.UserBooks.Add(new UserBook
            {
                UserId = userId,
                BookId = bookId,
                Status = status
            });
        }

        await _context.SaveChangesAsync();
    }


    public async Task RemoveBookStatusAsync(long userId, long bookId, BookStatus status)
    {
        var userBook = await _context.UserBooks
            .FirstOrDefaultAsync(ub => ub.UserId == userId && ub.BookId == bookId && ub.Status == status);

        if (userBook != null)
        {
            _context.UserBooks.Remove(userBook);
            await _context.SaveChangesAsync();
        }
    }


    public async Task<List<Book>> GetBooksByStatusAsync(long userId, BookStatus status)
    {
        return await _context.UserBooks
            .AsNoTracking()
                    .Where(ub => ub.UserId == userId && ub.Status == status)
                    .Select(ub => ub.Book)
                    .ToListAsync();
    }

    public async Task<bool> isBookOnUser(long userId, long bookId)
    {
        return await _context.UserBooks.AnyAsync(ub => ub.BookId == bookId && ub.UserId == userId);
    }

}
