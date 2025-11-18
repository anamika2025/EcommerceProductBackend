using EcommerceProductCatalog.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace EcommerceProductCatalog.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }

    }
}
