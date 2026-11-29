public class UserBookService
{

    private readonly UserBookRepository _bookRepository;

    public UserBookService(UserBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    // --- ALTERAR ESTADO ---

    public async Task SetBookStatusAsync(long userId, long bookId, BookStatus status)
    {
        await _bookRepository.SetBookStatusAsync(userId, bookId, status);
    }

    public async Task RemoveBookStatusAsync(long userId, long bookId, BookStatus status)
    {
        await _bookRepository.RemoveBookStatusAsync(userId, bookId, status);
    }

    // --- CONSULTAS (GETs) ---

    public async Task<List<Book>> GetAllWishesAsync(long userId)
    {
        return await _bookRepository.GetBooksByStatusAsync(userId, BookStatus.Wish);
    }

    public async Task<List<Book>> GetAllReadBooksAsync(long userId)
    {
        return await _bookRepository.GetBooksByStatusAsync(userId, BookStatus.Read);
    }

    public async Task<List<Book>> GetAllToReadBooksAsync(long userId)
    {
        return await _bookRepository.GetBooksByStatusAsync(userId, BookStatus.ToRead);
    }
}
