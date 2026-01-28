
// File: Data/UserDbContext.cs
using Fathima.Model; // if your User model is in Fathima.Models
using Microsoft.EntityFrameworkCore;

namespace Fathima.Data
{
    public class UserDbContext : DbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = default!;
    }
}

