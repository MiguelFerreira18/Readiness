using System.ComponentModel.DataAnnotations;

public record UserBookRequest(
    [Required] long BookId,
    [Required]BookStatus Status
    );
