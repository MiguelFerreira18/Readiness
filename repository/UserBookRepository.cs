using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using readiness.model;

namespace readiness.repository;

public class UserBookRepository
{
    private readonly AppDbContext _context;

    public UserBookRepository(AppDbContext context)
    {
        _context = context;
    }


    public async Task SetBookStatusAsync(long userId, long bookId, ReadingStatus status)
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


    public async Task RemoveBookStatusAsync(long userId, long bookId, ReadingStatus status)
    {
        var userBook = await _context.UserBooks
            .FirstOrDefaultAsync(ub => ub.UserId == userId && ub.BookId == bookId && ub.Status == status);

        if (userBook != null)
        {
            _context.UserBooks.Remove(userBook);
            await _context.SaveChangesAsync();
        }
    }


    public async Task<List<Book>> GetBooksByStatusAsync(long userId, ReadingStatus status)
    {
        var userBooks = await _context.UserBooks
            .Where(ub => ub.UserId == userId && ub.Status == status)
            .ToListAsync();

        var bookIds = userBooks.Select(ub => ub.BookId).ToList();

        return await _context.Books.Where(b => bookIds.Contains(b.Id)).ToListAsync();
    }
}