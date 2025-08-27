using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols;
using SmartBusinessTestTask.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBusinessTestTask.Infrastructure
{
    public class SmartBusinessTestTaskDbContext : DbContext
    {
        private readonly IConfiguration _configuration;

        public SmartBusinessTestTaskDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public DbSet<ProductionFacility> ProductionFacilities { get; set; }
        public DbSet<ProcessEquipmentType> ProcessEquipmentTypes { get; set; }
        public DbSet<EquipmentPlacementContract> EquipmentPlacementContracts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProductionFacility>()
                .HasKey(pf => pf.Code);

            modelBuilder.Entity<ProductionFacility>()
                .HasMany(pf => pf.Contracts)
                .WithOne(epc => epc.ProductionFacility)
                .HasForeignKey(epc => epc.ProductionFacilityCode);

            modelBuilder.Entity<ProductionFacility>()
                .HasData(
                    new ProductionFacility() { Code = "FAC001", Name = "Main Factory A", StandardArea = 500 },
                    new ProductionFacility() { Code = "FAC002", Name = "Auxiliary Plant B", StandardArea = 300 },
                    new ProductionFacility() { Code = "FAC003", Name = "Warehouse C", StandardArea = 800 }
                );

            modelBuilder.Entity<ProcessEquipmentType>()
                .HasKey(pet => pet.Code);

            modelBuilder.Entity<ProcessEquipmentType>()
                .HasMany(pet => pet.Contracts)
                .WithOne(epc => epc.ProcessEquipmentType)
                .HasForeignKey(epc => epc.ProcessEquipmentTypeCode);

            modelBuilder.Entity<ProcessEquipmentType>()
                .HasData(
                    new ProcessEquipmentType() { Code = "EQP001", Name = "CNC Machine", Area = 50 },
                    new ProcessEquipmentType() { Code = "EQP002", Name = "3D Printer", Area = 20 },
                    new ProcessEquipmentType() { Code = "EQP003", Name = "Assembly Robot", Area = 100 },
                    new ProcessEquipmentType() { Code = "EQP004", Name = "Laser Cutter", Area = 70 }
                );
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_configuration.GetConnectionString("AzureDb"));
        }
    }
}
