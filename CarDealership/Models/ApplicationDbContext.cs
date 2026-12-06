using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CarDealership.Models;

namespace CarDealership.Models
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        // Any other tables (DbSets) for your dealership will go here later
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Salesperson> Salespersons { get; set; }
        public DbSet<Technician> Technicians { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Part> Parts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderLine> OrderLines { get; set; }
        public DbSet<UserAccount> UserAccounts { get; set; }
        public DbSet<Admin> Admins { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure composite key for OrderLine (Many-to-Many relationship between Order & Parts)
            modelBuilder.Entity<OrderLine>(entity =>
            {
                entity.HasKey(ol => new { ol.OrderID, ol.PartsID });

                entity.HasOne(ol => ol.Order)
                    .WithMany(o => o.OrderLines)
                    .HasForeignKey(ol => ol.OrderID);

                entity.HasOne(ol => ol.Part)
                    .WithMany(p => p.OrderLines)
                    .HasForeignKey(ol => ol.PartsID);

                modelBuilder.Entity<Admin>()
                    .HasOne(a => a.UserAccount)
                    .WithOne(u => u.Admin)
                    .HasForeignKey<Admin>(a => a.AccountID);
            });
        }
    }
}