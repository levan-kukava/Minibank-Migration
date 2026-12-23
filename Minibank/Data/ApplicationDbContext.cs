using Microsoft.EntityFrameworkCore;
using MiniBank.Models;

namespace MiniBank.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Card> Cards => Set<Card>();
        public DbSet<Loan> Loans => Set<Loan>();
        public DbSet<Transaction> Transactions => Set<Transaction>();
    }
}