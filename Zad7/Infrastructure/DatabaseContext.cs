using Microsoft.EntityFrameworkCore;
using Zad7.Models;

namespace Zad7.Infrastructure;

public class DatabaseContext(DbContextOptions opt) : DbContext(opt)
{
    public DbSet<PC> PCs { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Procesor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Karta graficzna" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Pamięć operacyjna" }
        );

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer { Id = 1, Abbreviation = "INTEL", FullName = "Intel Corporation", FoundationDate = new DateOnly(1970, 1, 1) },
            new ComponentManufacturer { Id = 2, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateOnly(1971, 5, 5) },
            new ComponentManufacturer { Id = 3, Abbreviation = "NVIDIA", FullName = "Nvidia Corporation", FoundationDate = new DateOnly(1990, 9, 9) }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component { Code = "INT-i7", Name = "Intel Core i7-10700KF CPU", Description = "Moj procek", ComponentManufacturersId = 1, ComponentTypesId = 1 },
            new Component { Code = "AMD-R5", Name = "AMD Ryzen 5 7600X", Description = "Jakis z internetu", ComponentManufacturersId = 2, ComponentTypesId = 1 },
            new Component { Code = "NV-RTX26S", Name = "NVIDIA GeForce RTX 2060 SUPER", Description = "Moja karta graficzna", ComponentManufacturersId = 3, ComponentTypesId = 2 }
        );

        modelBuilder.Entity<PC>().HasData(
            new PC { Id = 1, Name = "PC-PIOTREK", Weight = 15.5f, Warranty = 24, CreatedAt = new DateTime(2020, 12, 12), Stock = 1 },
            new PC { Id = 2, Name = "PC-TEST", Weight = 18.2f, Warranty = 36, CreatedAt = new DateTime(2026, 5, 13), Stock = 2 },
            new PC { Id = 3, Name = "PC-S33722 test migracji", Weight = 8.0f, Warranty = 12, CreatedAt = new DateTime(2024, 10, 10), Stock = 15 }
        );

        modelBuilder.Entity<PCComponent>().HasData(
            new PCComponent { PCId = 1, ComponentCode = "INT-i7", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "NV-RTX26S", Amount = 1 },
            new PCComponent { PCId = 2, ComponentCode = "AMD-R5", Amount = 1 },
            new PCComponent { PCId = 2, ComponentCode = "NV-RTX26S", Amount = 1 },
            new PCComponent { PCId = 3, ComponentCode = "INT-i7", Amount = 1 }
        );
    }
}