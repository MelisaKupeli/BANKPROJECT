using Microsoft.EntityFrameworkCore;
namespace BankDAL
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            async Task SeedData()
            {
                if (!Customers.Any())
                {
                    var customers = new List<Customer>
            {
                new Customer { Name = "John Doe", DateOfBirth = new DateTime(1980, 5, 10), Balance = 100.50m },
                new Customer { Name = "Jane Smith", DateOfBirth = new DateTime(1992, 3, 15), Balance = 200.75m },
                new Customer { Name = "Alice Johnson", DateOfBirth = new DateTime(1985, 7, 22), Balance = 150.00m },
                new Customer { Name = "Bob Brown", DateOfBirth = new DateTime(1990, 12, 1), Balance = 300.25m }
            };

                    await Customers.AddRangeAsync(customers);
                    await SaveChangesAsync(); 
                }

            }
        }
    }
}

