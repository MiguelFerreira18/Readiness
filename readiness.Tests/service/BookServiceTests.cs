using readiness.service;
using Moq;
using Xunit;

public class BookServiceTests
{
    private readonly Mock<IBookRepository> _repo = new();
    private readonly BookService _sut;

    public BookServiceTests() => _sut = new BookService(_repo.Object);
    
    private static CreateBookRequest CreateABookRequest() =>
        new(
            Name: "The tree of knowledge",
            Summary: "This is a good book",
            Publisher: "Great book publisher",
            YearOfRelease: 1958,
            NumberOfPage: 850,
            Isbn: 1010101101L,
            [CategoryType.Classic.ToString(), CategoryType.Romance.ToString()]
        );

    private static List<Book> GetBooksInDB()
    {
        return new() 
        {
            new Book 
            { 
                Id = 1, 
                Name = "Book One", 
                Publisher = "Pub A", 
                Isbn = 1111111111,
                YearOfRelease = 2001,
                NumberOfPage = 300,
                Categories = new List<BookCategory> 
                {
                    new BookCategory { Id = 1, Category = CategoryType.Fantasy } 
                }
            },
            new Book 
            { 
                Id = 2, 
                Name = "Book Two", 
                Publisher = "Pub B", 
                Isbn = 2222222222,
                YearOfRelease = 2002,
                NumberOfPage = 350,
                Categories = new List<BookCategory> 
                {
                    new BookCategory { Id = 2, Category = CategoryType.SciFi } 
                }
            },
            new Book 
            { 
                Id = 3, 
                Name = "Dune", 
                Publisher = "Chilton Books", 
                Isbn = 9780441172719,
                YearOfRelease = 1965,
                NumberOfPage = 412,
                Categories = new List<BookCategory> 
                {
                    new BookCategory { Id = 3, Category = CategoryType.Fantasy }
                }
            },
            new Book 
            { 
                Id = 4, 
                Name = "The Hobbit", 
                Publisher = "George Allen & Unwin", 
                Isbn = 9780261102217,
                YearOfRelease = 1937,
                NumberOfPage = 310,
                Categories = new List<BookCategory> 
                {
                    new BookCategory { Id = 4, Category = CategoryType.Fantasy }
                }
            },
            new Book 
            { 
                Id = 5, 
                Name = "Murder on the Orient Express", 
                Publisher = "Collins Crime Club", 
                Isbn = 9780007119318,
                YearOfRelease = 1934,
                NumberOfPage = 256,
                Categories = new List<BookCategory> 
                {
                    new BookCategory { Id = 5, Category = CategoryType.Manga }
                }
            }
        };
    }
    // Given an Administrator has a valid JWT token
    // When he tries to add a valid book with valid information
    // Then the system adds the new book
    [Fact]
    public async Task CreateAsync_UserIsAdmin_NoExistingBook_AddsAndReturnsResponse()
    {

        CreateBookRequest request = CreateABookRequest();
        long userId = 1L;
        long generatedBookId = 10L;
        var expectedResponse = new BookResponse(
            Id: generatedBookId,
            Name: request.Name,
            Summary: request.Summary,
            Publisher: request.Publisher,
            YearOfRelease: request.YearOfRelease,
            NumberOfPage: request.NumberOfPage,
            Isbn: request.Isbn,
            Categories: request.Categories
        );       
         _repo.Setup(r => r.ExistsByIsbnAsync(It.IsAny<long>()))
            .ReturnsAsync(false); 
        _repo.Setup(r => r.GetBookByIdAsync(It.IsAny<long>()))
            .ReturnsAsync(expectedResponse);
        
        BookResponse response = await _sut.CreateAsync(request.ToEntity(), userId);

        Assert.Same(expectedResponse, response);
        _repo.Verify(r => r.AddAsync(It.IsAny<Book>()), Times.Once);
    }
    
    //Given a Administrator has a valid JWT token
    //When he tries to add a book with an already existing ISBN on the db 
    //Then the system refuses the book
    [Fact]
    public async Task CreateAsync_UserIsAdmin_AlreadyAddedBook()
    {
        var request = CreateABookRequest();
        long userId = 1L;
		_repo.Setup(r => r.ExistsByIsbnAsync(It.IsAny<long>()))
           .ReturnsAsync(true);
   
	    var result = await _sut.CreateAsync(request.ToEntity(), userId);

        Assert.Null(result);
        _repo.Verify(r => r.AddAsync(It.IsAny<Book>()), Times.Never);
    }
    
    [Fact]
    public async Task GetAllBooks()
    {
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(GetBooksInDB);
        List<BookResponse> response = await _sut.GetAllAsync();
        _repo.Verify(r => r.GetAllAsync(), Times.Once);
        Assert.Equivalent(response, GetBooksInDB().Select(book => book.ToResponse()).ToList());
    }
    
    [Fact]    
    public async Task GetBookById()
    {
        int Id = 1;
        _repo.Setup(r => r.GetBookByIdAsync(Id)).ReturnsAsync(GetBooksInDB()[Id-1].ToResponse());
        BookResponse response = await _sut.GetByIdAsync(Id);
        Assert.NotNull(response);
        _repo.Verify(r => r.GetBookByIdAsync(Id), Times.Once);
        Assert.Equivalent(response, GetBooksInDB().FirstOrDefault().ToResponse());
    }
    
    [Fact]    
    public async Task Update()
    {
        Book bookToUpdate = GetBooksInDB().LastOrDefault();
        Assert.NotNull(bookToUpdate);
        string NewName = "I have hacked the Book name";
        bookToUpdate.Name = NewName;
        
        _repo.Setup(r => r.UpdateAsync(It.IsAny<Book>())).ReturnsAsync(bookToUpdate);
        BookResponse response = await _sut.UpdateAsync(bookToUpdate);
        Assert.NotNull(response);
        
        _repo.Verify(r => r.UpdateAsync(It.Is<Book>(b => b.Name == NewName)), Times.Once);
        Assert.Equivalent(response, bookToUpdate.ToResponse());
    }
}
