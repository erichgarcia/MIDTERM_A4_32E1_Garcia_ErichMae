using Microsoft.EntityFrameworkCore;
using RandomQuoteApi.Models;

namespace RandomQuoteApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<Category> Categories => Set<Category>();
}