
// Better for testing
public interface IReviewService
{
    Task<List<ReviewResponse>> GetAllAsync(ReviewFilter? Filter);
    Task<ReviewResponse?> GetByIdAsync(long id);
    Task<CreateReviewResult> CreateAsync(CreateReviewRequest request, long userId);
    Task<ReviewResponse?> UpdateAsync(long userId, long id, UpdateReviewRequest request);
    Task<bool> DeleteAsync(long userId, long id, bool isAdmin);

}


public class ReviewService : IReviewService
{
    private readonly IReviewRepository _repository;
    private readonly IAuthRepository _authRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IUserBookRepository _userBookRepository;
    public ReviewService(IReviewRepository repository, IAuthRepository authRepository, IBookRepository bookRepository, IUserBookRepository userBookRepository)
    {
        this._repository = repository;
        this._authRepository = authRepository;
        this._bookRepository = bookRepository;
        this._userBookRepository = userBookRepository;
    }

    public async Task<CreateReviewResult> CreateAsync(CreateReviewRequest request, long userId)
    {
        var user = await _authRepository.GetUserByIdAsync(userId);
        if (user is null) return new(CreateReviewStatus.UserNotFound);
        if (user is not null && user.IsBlocked) return new(CreateReviewStatus.UserBlocked);

        var book = await _bookRepository.GetBookByIdAsync(request.BookId);
        if (book is null) return new(CreateReviewStatus.BookNotFound);

        var review = await _repository.GetReviewByBookIdAndUserIdAsync(request.BookId, userId);
        if (review is not null) return new(CreateReviewStatus.AlreadyReviewed);

        if (!await _userBookRepository.isBookOnUser(user!.Id, book.Id))
        {
            await _userBookRepository.SetBookStatusAsync(user!.Id, book.Id, BookStatus.Read);
        }

        var newReview = request.ToEntity(userId);
        await _repository.AddAsync(newReview);


        var response = await _repository.GetReviewResponseByIdAsync(newReview.Id);
        return new(CreateReviewStatus.Created, response!);
    }

    public async Task<List<ReviewResponse>> GetAllAsync(ReviewFilter? filter)
    {
        if (filter is null)
        {
            return await _repository.GetAllReviewResponseAsync();
        }
        else
        {
            var reviews = await _repository.GetAllReviewResponseAsync();
            var newReviews = new List<ReviewResponse>();
            foreach (var review in reviews)
            {
                if (filter.Matches(review))
                {
                    newReviews.Add(review);
                }
            }
            return newReviews;
        }
    }

    public Task<ReviewResponse?> GetByIdAsync(long id)
    {
        return _repository.GetReviewResponseByIdAsync(id);
    }

    public async Task<ReviewResponse?> UpdateAsync(long userId, long id, UpdateReviewRequest request)
    {
        var review = await _repository.GetByIdAsync(id);

        if (review is null || review.UserId != userId) return null;

        review.wasEdited = true;
        request.ApplyTo(review);
        await _repository.SaveAsync();

        return await _repository.GetReviewResponseByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(long userId, long id, bool isAdmin = false)
    {
        var review = await _repository.GetByIdAsync(id);
        if (review is null) return false;
        if (review.UserId != userId && !isAdmin) return false;

        review.IsDeleted = true;
        await _repository.SaveAsync();
        return true;
    }
}
