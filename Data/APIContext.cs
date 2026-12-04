using Eletronic_Api.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Eletronic_Api.Data
{
    public class APIContext : DbContext
    {

        public APIContext(DbContextOptions<APIContext> options) : base(options) { }

        public DbSet<Customers> Customers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Vendor> Vendors { get; set; }

        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseDetail> PurchaseDetails { get; set; }
        // public DbSet<AppUser> AppUsers { get; set; }
        //    public DbSet<OtpStore> OtpStores { get; set; }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductUnit> ProductUnits { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Userpermission> UserPermissions { get; set; }
        public DbSet<Staff> staffs { get; set; }
        public DbSet<SalaryDetail> SalaryDetails { get; set; }
        public DbSet<OpeningCash> OpeningCashes { get; set; }
        public DbSet<CashSession> CashSessions { get; set; }
        public DbSet<LoginSession> LoginSessions { get; set; }
        public DbSet<LoginActivity> LoginActivities { get; set; }

        public DbSet<Sale> Sale { get; set; }
        public DbSet<SaleDetail> SaleDetails { get; set; }
        public DbSet<PromotionTarget> PromotionTargets { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<User>()
                .HasOne(u => u.Staff)
                .WithOne(s => s.User)
                .HasForeignKey<User>(u => u.UserID)
                .OnDelete(DeleteBehavior.Restrict);


            // Promotion → PromotionTargets (One To Many)
            modelBuilder.Entity<PromotionTarget>()
                .HasOne(pt => pt.Promotion)
                .WithMany(p => p.PromotionTargets)
                .HasForeignKey(pt => pt.PromotionID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Product>()
              .HasOne(i => i.Category)
              .WithMany(c => c.Items)
              .HasForeignKey(i => i.CategoryID)
              .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Product>()
                .HasOne(i => i.Brand)
                .WithMany(b => b.Items)
                .HasForeignKey(i => i.BrandID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductUnit>()
                .HasOne(unit => unit.Product)
                .WithMany(product => product.ProductUnits)
                .HasForeignKey(unit => unit.ProductID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProductUnit>()
                .HasIndex(unit => new { unit.ProductID, unit.UnitName })
                .IsUnique();
            modelBuilder.Entity<Purchase>()
              .HasOne(i => i.Vendor)
              .WithMany(p => p.Purchases)
              .HasForeignKey(i => i.VendorID)
              .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Purchase>()
                .HasOne(i => i.Staff)
                .WithMany(b => b.Purchases)
                .HasForeignKey(i => i.StaffID)
                .OnDelete(DeleteBehavior.Restrict);



            modelBuilder.Entity<Userpermission>()
                .HasOne(up => up.Users)
                .WithMany(u => u.UserPermissions)
                .HasForeignKey(up => up.UserID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SaleDetail>()
                .HasOne(od => od.Product)
                .WithMany(i => i.OrderDetails)
                .HasForeignKey(od => od.ProductID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<SaleDetail>()
                .HasOne(od => od.Sale)
                .WithMany(o => o.SaleDetails)
                .HasForeignKey(od => od.SaleID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Sale>()
                .HasOne(o => o.Customers)
                .WithMany(a => a.Sales)
                .HasForeignKey(o => o.CustomerID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Sale>()
                .HasOne(o => o.Staff)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.StuffID)
                .OnDelete(DeleteBehavior.Restrict);

            // ⚠️ CRITICAL: This global query filter excludes soft-deleted records by default
            //// Use .IgnoreQueryFilters() in queries where you need to access deleted records
            //modelBuilder.Entity<Sale>()
            //    .HasQueryFilter(s => !s.IsDeleted);

            //purchase 
            modelBuilder.Entity<PurchaseDetail>()
               .HasOne(od => od.Product)
               .WithMany(i => i.PurchaseDetails)
               .HasForeignKey(od => od.ProductID)
               .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<PurchaseDetail>()
                .HasOne(od => od.Purchase)
                .WithMany(o => o.PurchaseDetails)
                .HasForeignKey(od => od.PurchaseID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Purchase>()
                .HasOne(o => o.Vendor)
                .WithMany(a => a.Purchases)
                .HasForeignKey(o => o.VendorID)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<Purchase>()
                .HasOne(o => o.Staff)
                .WithMany(s => s.Purchases)
                .HasForeignKey(o => o.StaffID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OpeningCash>()
                .HasOne(o => o.Employee)
                .WithMany()
                .HasForeignKey(o => o.EmployeeID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<CashSession>()
                .HasOne(c => c.OpeningCash)
                .WithMany(o => o.CashSession)
                .HasForeignKey(c => c.OpeningCashID)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<LoginActivity>()
                .HasOne(la => la.LoginSession)
                .WithMany(ls => ls.Activities)
                .HasForeignKey(la => la.LoginSessionID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<SalaryDetail>(entity =>
            {
                entity.ToTable("salarydetail");
                entity.HasKey(s => s.SalaryDetailID);
                entity.HasOne(s => s.Employee)
                      .WithMany()
                      .HasForeignKey(s => s.EmployeeID)
                      .OnDelete(DeleteBehavior.Cascade);
            });

        }
    }
}
