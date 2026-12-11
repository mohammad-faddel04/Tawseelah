using Microsoft.EntityFrameworkCore;
using Tawseelah.Domain.Entities;
namespace Tawseelah.Infrastructure.Persistence;
public sealed class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
        
    
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<Rider> Riders => Set<Rider>();
    public DbSet<Ride> Rides => Set<Ride>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleCategory> VehicleCategories => Set<VehicleCategory>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ARCHITECTURE NOTE (SOLID: Open-Closed Principle)
        // Instead of manually registering every entity configuration (e.g., new DriverConfiguration()), 
        // this line uses Reflection to scan the Infrastructure assembly and apply them automatically.
        // This keeps the DbContext "closed for modification, but open for extension."
        // When I add a new Domain Aggregate in the future, I just create its Configuration file, 
        // and this line will find it. I never have to modify this file again.
        // that help me with Money value object that i can do the configtration in the same assembly
        // and it will be applied automatically without any modification in this file.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        
        base.OnModelCreating(modelBuilder);
    }
}