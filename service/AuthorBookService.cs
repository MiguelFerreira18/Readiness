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
        long bookId)
    {

        if (!await _repository.BookExistsAsync(bookId))
        {
            return AssignAuthorResult.BookNotFound;
        }

        var user = await _repository.GetUserByIdAsync(
            userId);

        if (user is null)
        {
            return AssignAuthorResult.UserNotFound;
        }

        //TODO: Switch to Admin after merge
        if (user.Role == Role.Moderator)
        {
            return AssignAuthorResult.AdministratorCannotBeAssigned;
        }

        var bookAssignment = await _repository.GetByBookIdAsync(
            bookId);

        if (bookAssignment is not null && bookAssignment.UserId == userId)
        {
            return AssignAuthorResult.AlreadyAssigned;
        }

        try
        {
            await _repository.AssignAsync(user, bookId);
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
