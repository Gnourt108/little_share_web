using little_share_api.Models;
using Microsoft.EntityFrameworkCore;

namespace little_share_api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<CampaignRole> CampaignRoles { get; set; }
        public DbSet<CampaignRegistration> CampaignRegistrations { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<Reward> Rewards { get; set; }
        public DbSet<RewardExchange> RewardExchanges { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<ReportExpense> ReportExpenses { get; set; }
        public DbSet<ReportImage> ReportImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<CampaignRegistration>()
                .HasOne(cr => cr.User)
                .WithMany(u => u.CampaignRegistrations)
                .HasForeignKey(cr => cr.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Donation>()
               .HasOne(d => d.User)
               .WithMany(u => u.Donations)
               .HasForeignKey(d => d.UserId)
               .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<RewardExchange>()
                .HasOne(re => re.User)
                .WithMany(u => u.RewardExchanges)
                .HasForeignKey(re => re.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Campaign>()
                .HasOne(c => c.Organization)
                .WithMany()
                .HasForeignKey(c => c.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ReportExpense>()
               .HasOne(re => re.Report)
               .WithMany(r => r.Expenses)
               .HasForeignKey(re => re.ReportId)
               .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ReportImage>()
               .HasOne(ri => ri.Report)
               .WithMany(r => r.Images)
               .HasForeignKey(ri => ri.ReportId)
               .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Report>()
                .Property(r => r.TotalExpense)
                .HasPrecision(18, 2); 
            modelBuilder.Entity<ReportExpense>()
                .Property(re => re.Amount)
                .HasPrecision(18, 2);
        }
    }
}
