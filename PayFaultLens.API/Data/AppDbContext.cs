using Microsoft.EntityFrameworkCore;
using PayFaultLens.API.Models;

namespace PayFaultLens.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<PaymentIncident> PaymentIncidents
        {
            get;
            set;
        } = null!;

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var incident = modelBuilder.Entity<PaymentIncident>();

            incident.ToTable("PaymentIncidents");

            incident.Property<int>("Id")
                .ValueGeneratedOnAdd();

            incident.HasKey("Id");

            incident.HasIndex(x => x.TransactionId);
        }
    }
}
// End of AppDbContext.cs