using System.Collections.Generic;
using System.Threading.Tasks;
using readiness.model;
using readiness.repository;

namespace readiness.service;

public class UserBookService
{

    private readonly UserBookRepository _bookRepository;

    public BookService(UserBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    // --- ALTERAR ESTADO ---

    public async Task SetBookStatusAsync(long userId, long bookId, ReadingStatus status)
    {
        await _bookRepository.SetBookStatusAsync(userId, bookId, status);
    }

    public async Task RemoveBookStatusAsync(long userId, long bookId, ReadingStatus status)
    {
        await _bookRepository.RemoveBookStatusAsync(userId, bookId, status);
    }

    // --- CONSULTAS (GETs) ---

    public async Task<List<Book>> GetAllWishesAsync(long userId)
    {
        return await _bookRepository.GetBooksByStatusAsync(userId, ReadingStatus.Wish);
    }

    public async Task<List<Book>> GetAllReadBooksAsync(long userId)
    {
        return await _bookRepository.GetBooksByStatusAsync(userId, ReadingStatus.Read);
    }

    public async Task<List<Book>> GetAllToReadBooksAsync(long userId)
    {
        return await _bookRepository.GetBooksByStatusAsync(userId, ReadingStatus.ToRead);
    }
}