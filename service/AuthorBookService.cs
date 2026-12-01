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

    public async Task<AssignAuthorResult> AssignAsync(
        long userId,
        long bookId,
        CancellationToken cancellationToken)
    {
        if (!await _repository.BookExistsAsync(bookId, cancellationToken))
        {
            return AssignAuthorResult.BookNotFound;
        }

        var user = await _repository.GetUserByIdAsync(
            userId,
            cancellationToken);

        if (user is null)
        {
            return AssignAuthorResult.UserNotFound;
        }

        var bookAssignment = await _repository.GetByBookIdAsync(
            bookId,
            cancellationToken);

        if (bookAssignment is not null)
        {
            return bookAssignment.UserId == userId
                ? AssignAuthorResult.AlreadyAssigned
                : AssignAuthorResult.BookAlreadyAssigned;
        }

        var userAssignment = await _repository.GetByUserIdAsync(
            userId,
            cancellationToken);

        if (userAssignment is not null)
        {
            return AssignAuthorResult.UserAlreadyHasAnotherBook;
        }

        if (user.Role == Role.Moderator)
        {
            return AssignAuthorResult.AdministratorCannotBeAssigned;
        }

        try
        {
            await _repository.AssignAsync(user, bookId, cancellationToken);
            return AssignAuthorResult.Assigned;
        }
        catch (DbUpdateException exception) when (IsDuplicateKey(exception))
        {
            return AssignAuthorResult.AssignmentConflict;
        }
    }

    private static bool IsDuplicateKey(DbUpdateException exception) =>
        exception.InnerException is MySqlException { Number: 1062 };
}