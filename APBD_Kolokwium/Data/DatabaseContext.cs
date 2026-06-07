using APBD_Kolokwium.Entities;
using Microsoft.EntityFrameworkCore;

namespace APBD_Kolokwium.Data;

public class DatabaseContext : DbContext
{
    public DbSet<WashingMachine> WashingMachines { get; set; }
    public DbSet<WashProgram> WashPrograms { get; set; }
    public DbSet<AvailableProgram> AvailablePrograms { get; set; }
    public DbSet<PurchaseHistory> PurchaseHistories { get; set; }
    public DbSet<Customer> Customers { get; set; }

    protected DatabaseContext()
    {
    }

    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WashProgram>().HasData(
            new WashProgram { ProgramId = 1, Name = "Quick Wash", DurationMinutes = 21, TemperatureCelsius = 37 },
            new WashProgram { ProgramId = 2, Name = "Cotton Cycle", DurationMinutes = 143, TemperatureCelsius = 43 },
            new WashProgram { ProgramId = 3, Name = "Synthetic", DurationMinutes = 169, TemperatureCelsius = 60 }
        );

        modelBuilder.Entity<WashingMachine>().HasData(
            new WashingMachine { WashingMachineId = 1, MaxWeight = 21.37m, SerialNumber = "WM2025/S1234/67" },
            new WashingMachine { WashingMachineId = 2, MaxWeight = 6.70m, SerialNumber = "WM2026/S123/69" },
            new WashingMachine { WashingMachineId = 3, MaxWeight = 12.12m, SerialNumber = "WM2038/S321/99" }
        );

        modelBuilder.Entity<AvailableProgram>().HasData(
            new AvailableProgram { AvailableProgramId = 1, WashingMachineId = 1, ProgramId = 1, Price = 12.34m },
            new AvailableProgram { AvailableProgramId = 2, WashingMachineId = 2, ProgramId = 1, Price = 23.45m },
            new AvailableProgram { AvailableProgramId = 3, WashingMachineId = 2, ProgramId = 2, Price = 34.56m },
            new AvailableProgram { AvailableProgramId = 4, WashingMachineId = 3, ProgramId = 1, Price = 13.14m },
            new AvailableProgram { AvailableProgramId = 5, WashingMachineId = 3, ProgramId = 2, Price = 24.35m },
            new AvailableProgram { AvailableProgramId = 6, WashingMachineId = 3, ProgramId = 3, Price = 99.99m }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, FirstName = "Adam", LastName = "Kalinowski", PhoneNumber = "+48666123999" },
            new Customer { CustomerId = 2, FirstName = "Ada", LastName = "Kalinowska", PhoneNumber = "+48676767670" },
            new Customer { CustomerId = 3, FirstName = "Kali", LastName = "Adamowski" }
        );

        modelBuilder.Entity<PurchaseHistory>().HasData(
            new PurchaseHistory
            {
                AvailableProgramId = 3, CustomerId = 1, PurchaseDate = new DateTime(2097, 1, 1, 2, 0, 0), Rating = 4
            },
            new PurchaseHistory
            {
                AvailableProgramId = 1, CustomerId = 1, PurchaseDate = new DateTime(2098, 2, 2, 4, 0, 0)
            },
            new PurchaseHistory
            {
                AvailableProgramId = 2, CustomerId = 3, PurchaseDate = new DateTime(2099, 3, 4, 8, 0, 0), Rating = 2
            },
            new PurchaseHistory
            {
                AvailableProgramId = 6, CustomerId = 2, PurchaseDate = new DateTime(2100, 4, 8, 16, 0, 0), Rating = 5
            }
        );
    }
}