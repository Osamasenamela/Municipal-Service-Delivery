using Microsoft.EntityFrameworkCore;
using Municipal_Service_Delivery.Models;

namespace Municipal_Service_Delivery.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<ServiceRequest> ServiceRequests { get; set; }
        public DbSet<ServiceRequestImage> ServiceRequestImages { get; set; }
        public DbSet<ServiceRequestComment> ServiceRequestComments { get; set; }
        public DbSet<MunicipalBudget> MunicipalBudgets { get; set; }
        public DbSet<BudgetTransaction> BudgetTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure ServiceRequest relationships
            modelBuilder.Entity<ServiceRequest>()
                .HasMany(sr => sr.Images)
                .WithOne(sri => sri.ServiceRequest)
                .HasForeignKey(sri => sri.ServiceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ServiceRequest>()
                .HasMany(sr => sr.Comments)
                .WithOne(src => src.ServiceRequest)
                .HasForeignKey(src => src.ServiceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Budget relationships
            modelBuilder.Entity<MunicipalBudget>()
                .HasMany(mb => mb.Transactions)
                .WithOne(bt => bt.Budget)
                .HasForeignKey(bt => bt.BudgetId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BudgetTransaction>()
                .HasOne(bt => bt.ServiceRequest)
                .WithMany()
                .HasForeignKey(bt => bt.ServiceRequestId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure indexes for better performance
            modelBuilder.Entity<ServiceRequest>()
                .HasIndex(sr => sr.Status);

            modelBuilder.Entity<ServiceRequest>()
                .HasIndex(sr => sr.Type);

            modelBuilder.Entity<ServiceRequest>()
                .HasIndex(sr => sr.CreatedDate);

            modelBuilder.Entity<MunicipalBudget>()
                .HasIndex(mb => mb.FiscalYear);

            modelBuilder.Entity<MunicipalBudget>()
                .HasIndex(mb => mb.Department);
        }
    }
}
