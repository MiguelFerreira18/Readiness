public record BookSearchResponseDto(
    long Id,
    string Name,
    string? Publisher,
    int YearOfRelease,
    long Isbn,
    bool IsClaimed);