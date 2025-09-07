using EFCoreDemo01.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreDemo01.Contexts
{
    public class CompanyDbContext : DbContext
    {
        public CompanyDbContext() : base()
        {
            
        }
        // connection string 
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(" server=.; database=CompanyDbG01; trusted_connection=true; TrustServerCertificate=true; ");
        }

        public DbSet<Employee> Employees { get; set; }

       
    }
}
