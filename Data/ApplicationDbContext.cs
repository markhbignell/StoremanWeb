using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Storeman.Models;

namespace Storeman.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ContactPerson> ContactPeople { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<SystemNode> SystemNodes { get; set; }
        public DbSet<Component> Components { get; set; }
        public DbSet<SystemNodeComponent> SystemNodeComponents { get; set; }
        public DbSet<SupplierQuote> SupplierQuotes { get; set; }
        public DbSet<SupplierQuoteLine> SupplierQuoteLines { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Component>()
                .Property(c => c.Cost)
                .HasPrecision(18, 2);

            builder.Entity<Project>()
                .Property(p => p.CurrentCost)
                .HasPrecision(18, 2);
            builder.Entity<SystemNodeComponent>()
                .Property(snc => snc.CostAtUse)
                .HasPrecision(18, 2);
            builder.Entity<SupplierQuoteLine>()
                .HasOne(q => q.SystemNodeComponent)
                .WithMany()
                .HasForeignKey(q => q.SystemNodeComponentId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<SupplierQuoteLine>()
                .Property(q => q.UnitCost)
                .HasPrecision(18, 2);
        }
    }
}
