using Day02.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Day02.DAL.AppDbContext
{
    public class AppDbContext:DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Day02_MoEssam;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        public DbSet<Employee> Employees { get; set; }

    }
}
