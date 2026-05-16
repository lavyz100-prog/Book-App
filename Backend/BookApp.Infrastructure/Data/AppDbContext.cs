using BookApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookApp.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Book> Books { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<ReadingProgress> ReadingProgresses { get; set; }
    public DbSet<Bookmark> Bookmarks { get; set; }
}