using Microsoft.EntityFrameworkCore;
using StudentCQRSMediatrDemo.Models;
using System.Collections.Generic;

namespace StudentCQRSMediatrDemo.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Student> Students => Set<Student>();
    }
}
