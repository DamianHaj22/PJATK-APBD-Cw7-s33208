using Microsoft.EntityFrameworkCore;
using cw7.Models;

namespace cw7.Contexts;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<PC> PCs { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PC>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Name).HasMaxLength(50).IsRequired();
            e.Property(p => p.Weight).HasColumnType("float(5)").IsRequired();
            e.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired();
        });

        modelBuilder.Entity<ComponentType>(e =>
        {
            e.HasKey(ct => ct.Id);
            e.Property(ct => ct.Abbreviation).HasMaxLength(30).IsRequired();
            e.Property(ct => ct.Name).HasMaxLength(150).IsRequired();
        });

        modelBuilder.Entity<ComponentManufacturer>(e =>
        {
            e.HasKey(cm => cm.Id);
            e.Property(cm => cm.Abbreviation).HasMaxLength(30).IsRequired();
            e.Property(cm => cm.FullName).HasMaxLength(300).IsRequired();
            e.Property(cm => cm.FoundationDate).HasColumnType("date").IsRequired();
        });

        modelBuilder.Entity<Component>(e =>
        {
            e.HasKey(c => c.Code);
            e.Property(c => c.Code).HasColumnType("char(10)").HasMaxLength(10).IsRequired();
            e.Property(c => c.Name).HasMaxLength(300).IsRequired();
            e.Property(c => c.Description).HasColumnType("nvarchar(max)");

            e.HasOne(c => c.ComponentType)
             .WithMany(ct => ct.Components)
             .HasForeignKey(c => c.ComponentTypeId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(c => c.ComponentManufacturer)
             .WithMany(cm => cm.Components)
             .HasForeignKey(c => c.ComponentManufacturerId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PCComponent>(e =>
        {
            e.HasKey(pcc => new { pcc.PCId, pcc.ComponentCode });
            
            e.Property(pcc => pcc.ComponentCode).HasColumnType("char(10)").HasMaxLength(10).IsRequired();

            e.HasOne(pcc => pcc.PC)
             .WithMany(p => p.PCComponents)
             .HasForeignKey(pcc => pcc.PCId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(pcc => pcc.Component)
             .WithMany(c => c.PCComponents)
             .HasForeignKey(pcc => pcc.ComponentCode)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Processor" },
            new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
            new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Memory" }
        );

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer { Id = 1, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateTime(1969, 5, 1) },
            new ComponentManufacturer { Id = 2, Abbreviation = "NV", FullName = "NVIDIA Corporation", FoundationDate = new DateTime(1993, 4, 5) },
            new ComponentManufacturer { Id = 3, Abbreviation = "COR", FullName = "Corsair Gaming Inc.", FoundationDate = new DateTime(1994, 1, 1) }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component { Code = "CPU0000001", Name = "Ryzen 7 7800X3D", Description = "8-core gaming processor", ComponentManufacturerId = 1, ComponentTypeId = 1 },
            new Component { Code = "GPU0000001", Name = "RTX 4080 Super", Description = "High-end gaming graphics card", ComponentManufacturerId = 2, ComponentTypeId = 2 },
            new Component { Code = "RAM0000001", Name = "Corsair Vengeance DDR5 16GB", Description = "DDR5 RAM module 16GB", ComponentManufacturerId = 3, ComponentTypeId = 3 }
        );

        modelBuilder.Entity<PC>().HasData(
            new PC { Id = 1, Name = "Gaming Beast X", Weight = 12.5, Warranty = 36, CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0), Stock = 5 },
            new PC { Id = 2, Name = "Office Mini Pro", Weight = 4.2, Warranty = 24, CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0), Stock = 12 },
            new PC { Id = 3, Name = "Home Media Center", Weight = 6.0, Warranty = 24, CreatedAt = new DateTime(2026, 5, 10, 10, 0, 0), Stock = 8 }
        );

        modelBuilder.Entity<PCComponent>().HasData(
            new PCComponent { PCId = 1, ComponentCode = "CPU0000001", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "GPU0000001", Amount = 1 },
            new PCComponent { PCId = 1, ComponentCode = "RAM0000001", Amount = 2 },
            new PCComponent { PCId = 2, ComponentCode = "CPU0000001", Amount = 1 },
            new PCComponent { PCId = 3, ComponentCode = "RAM0000001", Amount = 1 }
        );
    }
}