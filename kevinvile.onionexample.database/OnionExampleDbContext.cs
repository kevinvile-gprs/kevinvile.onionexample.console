using kevinvile.onionexample.domain;
using Microsoft.EntityFrameworkCore;

namespace kevinvile.onionexample.database;


//Note (kevin): This is internal to not leak the db context outside of the database project
internal class OnionExampleDbContext : DbContext
{
    public DbSet<Job> Jobs { get; set; } = null!;
    public DbSet<Customer> Customers { get; set; } = null!;

    public OnionExampleDbContext(DbContextOptions<OnionExampleDbContext> options)
        : base(options)
    {
    }
}
