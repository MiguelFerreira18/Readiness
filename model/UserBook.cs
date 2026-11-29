using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class UserBook
{

    [Key]
    public long Id { get; set; }


    [Required]
    public long UserId { get; set; }


    [ForeignKey("UserId")]
    public virtual User User { get; set; } = null!;

    [Required]
    public long BookId { get; set; }

    [ForeignKey("BookId")]
    public virtual Book Book { get; set; } = null!;


    [Required]
    public BookStatus Status { get; set; }
}
