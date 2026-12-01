using System.ComponentModel.DataAnnotations;

public sealed record AssignAuthorRequestDto(
    [Range(1, long.MaxValue)] long UserId,
    [Range(1, long.MaxValue)] long BookId);