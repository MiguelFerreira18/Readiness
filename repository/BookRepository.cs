using Microsoft.EntityFrameworkCore;
using readiness.mapper;

public interface IBookRepository
{
    public Task<Book> AddAsync(Book book);
    public Task<BookResponse?> GetBookByIdAsync(long id);
    public Task<List<Book>> GetAllAsync();
    public Task<bool> ExistsByIsbnAsync(long isbn);
    public Task<Book?> UpdateAsync(Book book);
}


public class BookRepository : IBookRepository
{
    
    private readonly AppDbContext _context;
    public BookRepository(AppDbContext context) => _context = context;
    
    
    public Task<BookResponse?> GetBookByIdAsync(long id)
        => _context.Books
            .Include(b => b.Categories)
            .Where(b => b.Id == id)
            .ProjectToResponse()
            .FirstOrDefaultAsync();
    
    public Task<List<Book>> GetAllAsync()
        => _context.Books
            .Include(b => b.Categories)
            .ToListAsync();
    
    public async Task<Book> AddAsync(Book book)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public Task<bool> ExistsByIsbnAsync(long isbn)
    {
        return _context.Books.AnyAsync(b => b.Isbn == isbn);
    }
    
    public async Task<Book?> UpdateAsync(Book book)
    {
        var existing = await _context.Books
            .FirstOrDefaultAsync(b => b.Id == book.Id);

        if (existing is null) return null; // There is no book 404
        
        existing.Name          = book.Name;
        existing.Summary       = book.Summary;
        existing.Publisher     = book.Publisher;
        existing.YearOfRelease = book.YearOfRelease;
        existing.NumberOfPage  = book.NumberOfPage;
        existing.Isbn          = book.Isbn;
        //Update of BookCategory is done separately
        
        await _context.SaveChangesAsync();
        return existing;
    }
}