using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1
{
    internal class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            //Connection String
            optionsBuilder.UseSqlServer("Server=.;Database=ASP14_assignment1;Trusted_Connection=True;TrustServerCertificate=True;");

        }
    }
}
