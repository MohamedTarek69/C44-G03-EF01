using Microsoft.EntityFrameworkCore;
using Session_01.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session_01.Contexts
{
    internal class CompanyG01DbContext : DbContext
    {
        public CompanyG01DbContext() : base()
        {

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer("Data Source = DESKTOP-JF6NGA5;Initial Catalog = CompanyDB1;Integraded Security = true");
            optionsBuilder.UseSqlServer("Server = DESKTOP-JF6NGA5;Database = CompanyG03DB;Trusted_Connection = True;TrustServerCertificate= true");
        }

        public DbSet<Emploee> Employees { get; set; }
        //public DbSet<Department> Departments { get; set; }
        //public DbSet<Project> Projects { get; set; }
        //public DbSet<Product> Products { get; set; }

        }
}
