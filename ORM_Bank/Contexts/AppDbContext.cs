using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ORM_Bank.Models;

namespace ORM_Bank.Contexts
{
    internal class AppDbContext:DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConnectionStrings.ConnectionString);
            base.OnConfiguring(optionsBuilder);
        }
        public DbSet<CreditType> CreditTypes { get; set; }
        public DbSet<Credit> Credits { get; set; }

    }
}
