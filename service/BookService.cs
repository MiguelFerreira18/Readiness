public class BookService
{
    private readonly BookRepository _repository;

    public BookService(BookRepository repository)
    {
        _repository = repository;
    }

    public Task<List<BookSearchResponseDto>> SearchAsync(
        string query,
        CancellationToken cancellationToken)
    {
        return _repository.SearchAsync(query, cancellationToken);
    }
}