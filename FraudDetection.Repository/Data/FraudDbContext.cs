using FraudDetection.Core.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FraudDetection.Repository.Data
{
    public class FraudDbContext : DbContext
    {
        public FraudDbContext(DbContextOptions<FraudDbContext> options):base(options) { }

        public DbSet<ApplicationData> Applications { get; set; }
        public DbSet<ApplicationData> FraudulentApplications { get; set; }
        public DbSet<FraudRule> FraudRules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure entity relationships and constraints
            modelBuilder.Entity<ApplicationData>();
            modelBuilder.Entity<ApplicationData>();
            modelBuilder.Entity<FraudRule>();
        }

    }
}
