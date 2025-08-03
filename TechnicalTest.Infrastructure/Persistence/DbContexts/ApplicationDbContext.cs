using Microsoft.EntityFrameworkCore;
using TechnicalTest.Application.Features.Bills;
using TechnicalTest.Application.Interfaces; // <<== THÊM USING NÀY
using TechnicalTest.Domain.Entities;

namespace TechnicalTest.Infrastructure.Persistence.DbContexts;

// ApplicationDbContext giờ đây implement interface từ Application layer
public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Bill> Bills { get; set; }
    public DbSet<BillTransaction> BillTransactions { get; set; }
    public DbSet<BillTransactionTax> BillTransactionTaxes { get; set; }
    public DbSet<BillPaymentDetail> BillPaymentDetails { get; set; }
    public DbSet<Vendor> Vendors { get; set; }
    public DbSet<Company> Companies { get; set; }
    public DbSet<HeadTransaction> HeadTransactions { get; set; }
    public DbSet<ProductService> ProductServices { get; set; }
    public DbSet<PurchaseCounter> PurchaseCounters { get; set; }
    public DbSet<RecurringBillMap> RecurringBillMaps { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Toàn bộ nội dung của OnModelCreating giữ nguyên như cũ
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Bill>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Guid).IsUnique();
            entity.HasIndex(e => new { e.CompanyId, e.Status, e.IsArchive });

            entity.Property(e => e.Price).HasColumnType("decimal(18,4)");
            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(18,4)");
            entity.Property(e => e.Currency).HasMaxLength(3);

            entity.HasOne(b => b.Vendor)
                  .WithMany()
                  .HasForeignKey(b => b.HeadTransactionVendorId)
                  .HasPrincipalKey(v => v.HeadTransactionId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Company).WithMany().HasForeignKey(b => b.CompanyId);
        });

        modelBuilder.Entity<BillTransaction>(entity =>
        {
            entity.Property(e => e.Price).HasColumnType("decimal(18,4)");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18,4)");
            entity.HasOne(bt => bt.Product).WithMany().HasForeignKey(bt => bt.ProductId);
        });

        modelBuilder.Entity<BillTransactionTax>(entity =>
        {
            entity.Property(e => e.Rate).HasColumnType("decimal(18,4)");
        });

        modelBuilder.Entity<Vendor>(entity =>
        {
            entity.HasIndex(e => e.HeadTransactionId).IsUnique();
        });

        modelBuilder.Entity<RecurringBillMap>(entity => { entity.ToTable("RecurringBillMaps"); });
    }
}