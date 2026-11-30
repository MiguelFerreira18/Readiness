using readiness.mapper;
using readiness.repository;

namespace readiness.service;


public interface IBookService
{
    Task<BookResponse?> CreateAsync(Book book, long userId);
    Task<BookResponse?> UpdateAsync(Book updated);
    Task<List<BookResponse>> GetAllAsync();
    Task<BookResponse?> GetByIdAsync(long id);
}


public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }
    
    public async Task<BookResponse?> CreateAsync(Book book, long userId)
    {
        if (await _bookRepository.ExistsByIsbnAsync(book.Isbn)) return null;
        await _bookRepository.AddAsync(book);
        return await _bookRepository.GetBookByIdAsync(book.Id);
    }
    
    public async Task<BookResponse?> UpdateAsync( Book toUpdate)
    {
        Book? updatedBook = await _bookRepository.UpdateAsync(toUpdate);
        if (updatedBook is null) return null;
        return updatedBook.ToResponse();
    }
    
    public async Task<List<BookResponse>> GetAllAsync()
    {
        List<Book> books = await _bookRepository.GetAllAsync();
        return books.Select(b => b.ToResponse()).ToList();
    }
    
    public async Task<BookResponse?> GetByIdAsync(long id)
    {
        return await _bookRepository.GetBookByIdAsync(id);
    }
}