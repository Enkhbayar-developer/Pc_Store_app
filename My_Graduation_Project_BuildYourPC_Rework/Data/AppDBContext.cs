using System.Reflection.Emit;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using My_Graduation_Project_BuildYourPC_Rework.Models;

namespace My_Graduation_Project_BuildYourPC_Rework.Data
{
    public class AppDBContext : IdentityDbContext<Users>
    {
        public AppDBContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Products> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<ShippingAddress> ShippingAddresses { get; set; }
        public DbSet<PaymentInformation> PaymentInformation { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var Administrator = new IdentityRole("Administrator");
            Administrator.NormalizedName = "Administrator";

            var Client = new IdentityRole("Client");
            Client.NormalizedName = "Client";

            builder.Entity<IdentityRole>().HasData(Administrator, Client);

            // Order configuration
            builder.Entity<Order>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.OrderDate).IsRequired();
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");
                //entity.Property(e => e.Status).IsRequired();

                // Relationship with OrderItems
                entity.HasMany(e => e.OrderItems)
                      .WithOne()
                      .HasForeignKey(e => e.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Relationship with ShippingAddress
                entity.HasOne(e => e.ShippingAddress)
                      .WithOne()
                      .HasForeignKey<ShippingAddress>(e => e.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Relationship with PaymentInformation
                entity.HasOne(e => e.PaymentInformation)
                      .WithOne()
                      .HasForeignKey<PaymentInformation>(e => e.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // OrderItem configuration
            builder.Entity<OrderItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.ProductName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Quantity).IsRequired();
            });

            // ShippingAddress configuration
            builder.Entity<ShippingAddress>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
                entity.Property(e => e.AddressLine1).IsRequired().HasMaxLength(100);
                entity.Property(e => e.AddressLine2).HasMaxLength(100);
                entity.Property(e => e.City).IsRequired().HasMaxLength(50);
                entity.Property(e => e.State).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PostalCode).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Country).IsRequired().HasMaxLength(50);
            });

            // PaymentInformation configuration
            builder.Entity<PaymentInformation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CardHolder).IsRequired().HasMaxLength(100);
                entity.Property(e => e.LastFourDigits).IsRequired().HasMaxLength(4);
                entity.Property(e => e.PaymentMethod).IsRequired().HasMaxLength(50);
                entity.Property(e => e.AmountPaid).HasColumnType("decimal(18,2)");
                entity.Property(e => e.TransactionId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PaymentDate).IsRequired();
            });

            builder.Entity<OrderDetails>(entity =>
            {
                entity.HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            });
                
        }
    }
}
