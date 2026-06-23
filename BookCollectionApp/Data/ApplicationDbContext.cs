using BookCollectionApp.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookCollectionApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options
    ) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
}