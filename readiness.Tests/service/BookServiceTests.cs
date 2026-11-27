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
    // Given a moderator has a valid JWT token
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
    
    //Given a moderator has a valid JWT token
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
}
