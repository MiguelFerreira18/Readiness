using Microsoft.EntityFrameworkCore;
using readiness.model;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {

    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    //public DbSet<Category> Categories => Set<Category>(); Entity was removed
    public DbSet<BookCategory> BookCategories => Set<BookCategory>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<UserBook> UserBooks => Set<UserBook>();
    public DbSet<AuthorBook> AuthorBooks => Set<AuthorBook>();

    public DbSet<RevokedToken> RevokedTokens => Set<RevokedToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
        .Property(u => u.Role)
        .HasConversion<string>()
        .HasMaxLength(20);

        modelBuilder.Entity<User>()
        .Property(u => u.Email)
        .HasMaxLength(254);

        modelBuilder.Entity<User>()
        .Property(u => u.PasswordHash)
        .HasMaxLength(256);

        modelBuilder.Entity<User>()
        .HasIndex(u => u.Email)
        .IsUnique();

        modelBuilder.Entity<Review>()
        .HasQueryFilter(r => !r.IsDeleted);

        modelBuilder.Entity<AuthorBook>()
        .HasIndex(authorBook => authorBook.UserId)
        .IsUnique();

        modelBuilder.Entity<AuthorBook>()
        .HasIndex(authorBook => authorBook.BookId)
        .IsUnique();
        // modelBuilder.Entity<Category>().HasData(
        //     new Category { Id = 1, Type =  CategoryType.Fantasy },
        //     new Category { Id = 2, Type = CategoryType.SciFi },
        //     new Category { Id = 3, Type = CategoryType.Romance },
        //     new Category { Id = 4, Type = CategoryType.Classic },
        //     new Category { Id = 5, Type = CategoryType.Adventure },
        //     new Category { Id = 6, Type = CategoryType.Historic },
        //     new Category { Id = 7, Type = CategoryType.Manga },
        //     new Category { Id = 8, Type = CategoryType.Comic }
        // );
    }
}
