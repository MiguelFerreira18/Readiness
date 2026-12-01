
using Moq;
using Xunit;

public class ReviewServiceTests
{
    private readonly Mock<IReviewRepository> _repo = new();
    private readonly Mock<IAuthRepository> _authRepo = new();
    private readonly Mock<IBookRepository> _bookRepository = new();
    private readonly Mock<IUserBookRepository> _userBookRepository = new();

    private readonly ReviewService _sut;

    public ReviewServiceTests() => _sut = new ReviewService(_repo.Object, _authRepo.Object, _bookRepository.Object, _userBookRepository.Object);

    private static CreateReviewRequest ACreateRequest(
        long bookId = 10,
        string? text = "Great book",
        int star = 5,
        float timeToRead = 1.5f) =>
        new(bookId, text, star, timeToRead);

    private static UpdateReviewRequest AnUpdateRequest(
        string text = "Updated text",
        int star = 4,
        float timeToRead = 2f) =>
        new(text, star, timeToRead);

    private static ReviewResponse AResponse(
        long id = 1,
        string? text = "Great book",
        int star = 5,
        long bookId = 10,
        float timeToRead = 1.5f,
        string userName = "user",
        DateTime? dateOfReview = null) =>
        new(id, text, star, bookId, timeToRead, userName, dateOfReview ?? new DateTime(2026, 1, 1));

    private static ReviewFilter AFilter(
        float? TimeToReadStart = 1f,
        float? TimeToReadFinish = 3f,
        DateTime? DateOfReviewStart = null,
        DateTime? DateOfReviewFinish = null,
        int? StarStart = 1,
        int? StartFinish = 5
    ) => new(TimeToReadStart, TimeToReadFinish, DateOfReviewStart, DateOfReviewFinish, StarStart, StartFinish);
    private static BookResponse ABookResponse(
        long id = 10,
        string name = "simarillion",
        string? summary = "Middle earth book",
        string publisher = "Tolkien",
        int yearOfRelease = 1999,
        int numberOfPage = 500,
        long isbn = 1030394586,
        List<String>? categories = null) =>
        new(id, name, summary, publisher, yearOfRelease, numberOfPage, isbn, categories);

    [Fact]
    public async Task CreateAsync_UserAlreadyReviewdBook_ReturnsNullAndDoesNotAdd()
    {
        long bookId = 10L;
        var request = ACreateRequest(bookId: bookId);
        GivenExistingUserAndBook(userId: 1L, bookId);
        _repo.Setup(r => r.GetReviewByBookIdAndUserIdAsync(bookId, 1L))
            .ReturnsAsync(new Review { Id = 50L, UserId = 1L });

        var result = await _sut.CreateAsync(request, userId: 1L);

        Assert.Equal(CreateReviewStatus.AlreadyReviewed, result.Status);
        Assert.Null(result.Review);
        _repo.Verify(r => r.AddAsync(It.IsAny<Review>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_NoExistingReview_AddsAndReturnsResponse()
    {
        long bookId = 10L;
        var request = ACreateRequest(bookId: bookId);
        var response = AResponse();

        GivenExistingUserAndBook(userId: 1L, bookId: bookId);
        _repo.Setup(r => r.GetReviewByBookIdAndUserIdAsync(bookId, 1L))
            .ReturnsAsync((Review?)null);
        _repo.Setup(r => r.GetReviewResponseByIdAsync(It.IsAny<long>()))
            .ReturnsAsync(response);

        var result = await _sut.CreateAsync(request, userId: 1L);

        Assert.Equal(CreateReviewStatus.Created, result.Status);
        Assert.Same(response, result.Review);
        _repo.Verify(r => r.AddAsync(It.Is<Review>(x => x.UserId == 1L)), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsWhatRepositoryReturns()
    {
        var response = new List<ReviewResponse>{
            AResponse(),
            AResponse(id: 2L, star:3),
            AResponse(id: 3L, userName: "other")
        };
        _repo.Setup(r => r.GetAllReviewResponseAsync())
        .ReturnsAsync(response);

        var result = await _sut.GetAllAsync(null);

        Assert.Same(response, result);
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_WithAllOpenFilters_ReturnsFilteredRepository()
    {
        var response = new List<ReviewResponse>{
            AResponse(),
            AResponse(id: 2L, star:3),
            AResponse(id: 3L, userName: "other")
        };
        var filter = AFilter();
        _repo.Setup(r => r.GetAllReviewResponseAsync())
        .ReturnsAsync(response);

        var result = await _sut.GetAllAsync(filter);

        Assert.Equal(response, result);
        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_WithinTimeToReadStart_ReturnsListWithOneElement()
    {
        var response = new List<ReviewResponse>{
            AResponse(),
            AResponse(id: 2L, star:3),
            AResponse(id: 3L, userName: "other", timeToRead: 29f),
            AResponse(id: 4L, timeToRead: 35f)
        };
        var expectedResponse = new List<ReviewResponse> {
            response[3]
        };
        var filter = AFilter(30, null, null, null, null, null);
        _repo.Setup(r => r.GetAllReviewResponseAsync())
        .ReturnsAsync(response);

        var result = await _sut.GetAllAsync(filter);

        Assert.NotSame(response, result);
        Assert.Equal(expectedResponse, result);
        Assert.Equal(expectedResponse.Count, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_WithinTimeToReadFinish_ReturnsListWithThreeElements()
    {
        var response = new List<ReviewResponse>{
            AResponse(),
            AResponse(id: 2L, star:3),
            AResponse(id: 3L, userName: "other", timeToRead: 29f),
            AResponse(id: 4L, timeToRead: 35f)
        };
        var expectedResponse = new List<ReviewResponse> {
            response[0],
            response[1],
            response[2]
        };
        var filter = AFilter(null, 30, null, null, null, null);
        _repo.Setup(r => r.GetAllReviewResponseAsync())
        .ReturnsAsync(response);

        var result = await _sut.GetAllAsync(filter);

        Assert.NotSame(response, result);
        Assert.Equal(expectedResponse, result);
        Assert.Equal(expectedResponse.Count, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_withinDateOfReviewStart_ReturnsListWithThreeElements()
    {
        var response = new List<ReviewResponse>{
            AResponse(),
            AResponse(id: 2L, star:3),
            AResponse(id: 3L, userName: "other", dateOfReview: new DateTime(2026,02,1)),
            AResponse(id: 4L, dateOfReview: new DateTime(2026,03,31))
        };
        var expectedResponse = new List<ReviewResponse> {
            response[2],
            response[3],
        };
        var filter = AFilter(null, null, new DateTime(2026, 01, 31), null, null, null);
        _repo.Setup(r => r.GetAllReviewResponseAsync())
        .ReturnsAsync(response);

        var result = await _sut.GetAllAsync(filter);

        Assert.NotSame(response, result);
        Assert.Equal(expectedResponse, result);
        Assert.Equal(expectedResponse.Count, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_withinDateOfReviewFinish_ReturnsListWithThreeElements()
    {
        var response = new List<ReviewResponse>{
            AResponse(),
            AResponse(id: 2L, star:3),
            AResponse(id: 3L, userName: "other", dateOfReview: new DateTime(2026,02,1)),
            AResponse(id: 4L, dateOfReview: new DateTime(2026,03,31))
        };
        var expectedResponse = new List<ReviewResponse> {
            response[0],
            response[1],
            response[2]
        };
        var filter = AFilter(null, null, null, new DateTime(2026, 03, 15), null, null);
        _repo.Setup(r => r.GetAllReviewResponseAsync())
        .ReturnsAsync(response);

        var result = await _sut.GetAllAsync(filter);

        Assert.NotSame(response, result);
        Assert.Equal(expectedResponse, result);
        Assert.Equal(expectedResponse.Count, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_WithinStarStart_ReturnsListWithThreeElements()
    {
        var response = new List<ReviewResponse>{
            AResponse(),
            AResponse(id: 2L, star:3),
            AResponse(id: 3L, userName: "other"),
            AResponse(id: 4L, star: 1),
            AResponse(id: 5L, star: 2),
            AResponse(id: 6L, star: 3),
            AResponse(id: 7L, star: 4)
        };
        var expectedResponse = new List<ReviewResponse> {
            response[0],
            response[1],
            response[2],
            response[5],
            response[6]
        };
        var filter = AFilter(null, null, null, null, 3, null);
        _repo.Setup(r => r.GetAllReviewResponseAsync())
        .ReturnsAsync(response);

        var result = await _sut.GetAllAsync(filter);

        Assert.NotSame(response, result);
        Assert.Equal(expectedResponse, result);
        Assert.Equal(expectedResponse.Count, result.Count);
    }

    [Fact]
    public async Task GetAllAsync_WithinStarFinish_ReturnsListWithFourElements()
    {
        var response = new List<ReviewResponse>{
            AResponse(),
            AResponse(id: 2L, star:3),
            AResponse(id: 3L, userName: "other"),
            AResponse(id: 4L, star: 1),
            AResponse(id: 5L, star: 2),
            AResponse(id: 6L, star: 3),
            AResponse(id: 7L, star: 4)
        };
        var expectedResponse = new List<ReviewResponse> {
            response[1],
            response[3],
            response[4],
            response[5],
        };
        var filter = AFilter(null, null, null, null, null, 3);
        _repo.Setup(r => r.GetAllReviewResponseAsync())
        .ReturnsAsync(response);

        var result = await _sut.GetAllAsync(filter);

        Assert.NotSame(response, result);
        Assert.Equal(expectedResponse, result);
        Assert.Equal(expectedResponse.Count, result.Count);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsWhatRepositoryReturns()
    {
        long reviewId = 10L;
        var response = AResponse(id: reviewId);
        _repo.Setup(r => r.GetReviewResponseByIdAsync(reviewId))
        .ReturnsAsync(response);

        var result = await _sut.GetByIdAsync(reviewId);

        Assert.Same(response, result);
    }

    [Fact]
    public async Task UpdateAsync_ReviewBelongToAnotherUser_ReturnsNullAndDoesNotSave()
    {
        var request = AnUpdateRequest();
        long reviewId = 10L;
        long userId = 1L;

        _repo.Setup(r => r.GetByIdAsync(reviewId))
        .ReturnsAsync(new Review { Id = reviewId, UserId = 2L });

        var result = await _sut.UpdateAsync(userId, reviewId, request);

        Assert.Null(result);
        _repo.Verify(r => r.SaveAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ReviewNotFound_ReturnsNullAndDoesNotSave()
    {
        var request = AnUpdateRequest();
        long reviewId = 10L;
        long userId = 1L;

        _repo.Setup(r => r.GetByIdAsync(reviewId))
        .ReturnsAsync((Review?)null);

        var result = await _sut.UpdateAsync(userId, reviewId, request);

        Assert.Null(result);
        _repo.Verify(r => r.SaveAsync(), Times.Never);
    }


    [Fact]
    public async Task UpdateAsync_Owner_SavesAndReturnsResponse()
    {
        var request = AnUpdateRequest();
        var response = AResponse();
        long reviewId = 1L;
        long userId = 1L;

        _repo.Setup(r => r.GetByIdAsync(reviewId))
        .ReturnsAsync(new Review { Id = reviewId, UserId = userId });
        _repo.Setup(r => r.GetReviewResponseByIdAsync(reviewId))
        .ReturnsAsync(response);

        var result = await _sut.UpdateAsync(userId, reviewId, request);

        Assert.Same(response, result);
        _repo.Verify(r => r.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReviewNotFound_ReturnsFalseAndDoesNotSave()
    {
        long reviewId = 1L;
        long userId = 1L;

        _repo.Setup(r => r.GetByIdAsync(reviewId))
        .ReturnsAsync((Review?)null);

        var result = await _sut.DeleteAsync(userId, reviewId, false);

        Assert.False(result);
        _repo.Verify(r => r.SaveAsync(), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_NotOwnerAndNotAdmin_ReturnsFalseAndDoesNotSave()
    {
        long reviewId = 1L;
        long userId = 1L;
        var review = new Review { Id = reviewId, UserId = 3L };

        _repo.Setup(r => r.GetByIdAsync(reviewId))
        .ReturnsAsync(review);

        var result = await _sut.DeleteAsync(userId, reviewId, false);

        Assert.False(result);
        Assert.False(review.IsDeleted);
        _repo.Verify(r => r.SaveAsync(), Times.Never);
    }



    [Fact]
    public async Task DeleteAsync_NotOwnerButAdmin_ReturnsTrueAndDeletes()
    {
        long reviewId = 1L;
        long userId = 1L;
        var review = new Review { Id = reviewId, UserId = 50L };

        _repo.Setup(r => r.GetByIdAsync(reviewId))
        .ReturnsAsync(review);

        var result = await _sut.DeleteAsync(userId, reviewId, true);

        Assert.True(result);
        Assert.True(review.IsDeleted);
        _repo.Verify(r => r.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_OwnerButNotAdmin_ReturnsTrueAndDeletes()
    {
        long reviewId = 1L;
        long userId = 1L;
        var review = new Review { Id = reviewId, UserId = 1L };

        _repo.Setup(r => r.GetByIdAsync(reviewId))
        .ReturnsAsync(review);

        var result = await _sut.DeleteAsync(userId, reviewId, false);

        Assert.True(result);
        Assert.True(review.IsDeleted);
        _repo.Verify(r => r.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_UserBlocked_ReturnsUserBlockedAndDoesNotAdd()
    {
        _authRepo.Setup(r => r.GetUserByIdAsync(1L))
            .ReturnsAsync(new User { Id = 1L, IsBlocked = true });

        var result = await _sut.CreateAsync(ACreateRequest(), userId: 1L);

        Assert.Equal(CreateReviewStatus.UserBlocked, result.Status);
        Assert.Null(result.Review);
        _repo.Verify(r => r.AddAsync(It.IsAny<Review>()), Times.Never);
    }

    private void GivenExistingUserAndBook(long userId = 1L, long bookId = 10L)
    {
        _authRepo.Setup(r => r.GetUserByIdAsync(userId))
            .ReturnsAsync(new User { Id = userId, IsBlocked = false });
        _bookRepository.Setup(r => r.GetBookByIdAsync(bookId))
            .ReturnsAsync(ABookResponse(categories: new List<string> { "Fantasy" }));
    }
}
