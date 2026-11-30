using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using readiness.model;

public class AuthorBookService
{
    private readonly AuthorBookRepository _repository;

    public AuthorBookService(AuthorBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<ClaimAuthorResult> ClaimAsync(
        long userId,
        long bookId,
        CancellationToken cancellationToken)
    {
        if (!await _repository.BookExistsAsync(bookId, cancellationToken))
        {
            return ClaimAuthorResult.BookNotFound;
        }

        var existingClaim = await _repository.GetByBookIdAsync(
            bookId,
            cancellationToken);

        if (existingClaim is not null)
        {
            return existingClaim.UserId == userId
                ? ClaimAuthorResult.AlreadyClaimedBySameUser
                : ClaimAuthorResult.BookAlreadyClaimed;
        }

        if (await _repository.UserHasClaimAsync(userId, cancellationToken))
        {
            return ClaimAuthorResult.UserAlreadyHasAnotherBook;
        }

        try
        {
            await _repository.AddAsync(
                new AuthorBook
                {
                    UserId = userId,
                    BookId = bookId
                },
                cancellationToken);

            return ClaimAuthorResult.Claimed;
        }
        catch (DbUpdateException exception) when (IsDuplicateKey(exception))
        {
            var bookClaim = await _repository.GetByBookIdAsync(
                bookId,
                cancellationToken);

            if (bookClaim?.UserId == userId)
            {
                return ClaimAuthorResult.AlreadyClaimedBySameUser;
            }

            if (bookClaim is not null)
            {
                return ClaimAuthorResult.BookAlreadyClaimed;
            }

            if (await _repository.UserHasClaimAsync(userId, cancellationToken))
            {
                return ClaimAuthorResult.UserAlreadyHasAnotherBook;
            }

            throw;
        }
    }

    private static bool IsDuplicateKey(DbUpdateException exception) =>
        exception.InnerException is MySqlException { Number: 1062 };
}