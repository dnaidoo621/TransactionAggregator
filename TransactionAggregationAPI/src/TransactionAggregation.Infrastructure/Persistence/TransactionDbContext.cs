using Microsoft.EntityFrameworkCore;
using TransactionAggregation.Domain.Entities;

namespace TransactionAggregation.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core DbContext for transaction data
/// Configured for PostgreSQL with production-grade settings
/// </summary>
public sealed class TransactionDbContext : DbContext
{
    public TransactionDbContext(DbContextOptions<TransactionDbContext> options)
        : base(options)
    {
    }

    public DbSet<Transaction> Transactions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Transaction entity
        modelBuilder.Entity<Transaction>(entity =>
        {
            // Table name
            entity.ToTable("transactions");

            // Primary key
            entity.HasKey(t => t.TransactionId);
            entity.Property(t => t.TransactionId)
                .HasMaxLength(100)
                .IsRequired();

            // Indexes for performance (critical for banking queries)
            entity.HasIndex(t => t.CustomerId)
                .HasDatabaseName("ix_transactions_customer_id");

            entity.HasIndex(t => t.TransactionDate)
                .HasDatabaseName("ix_transactions_transaction_date");

            entity.HasIndex(t => new { t.CustomerId, t.TransactionDate })
                .HasDatabaseName("ix_transactions_customer_date");

            entity.HasIndex(t => t.Category)
                .HasDatabaseName("ix_transactions_category");

            entity.HasIndex(t => t.DataSource)
                .HasDatabaseName("ix_transactions_data_source");

            // Customer ID
            entity.Property(t => t.CustomerId)
                .HasMaxLength(50)
                .IsRequired();

            // Amount - CRITICAL for financial accuracy
            entity.Property(t => t.Amount)
                .HasColumnType("decimal(18,2)")  // 18 digits, 2 decimal places
                .IsRequired();

            // Currency
            entity.Property(t => t.Currency)
                .HasMaxLength(3)  // ISO 4217 (ZAR, USD, EUR)
                .IsRequired()
                .HasDefaultValue("ZAR");

            // Transaction Type (enum stored as string for readability)
            entity.Property(t => t.TransactionType)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            // Category (enum stored as string)
            entity.Property(t => t.Category)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            // Merchant Name
            entity.Property(t => t.MerchantName)
                .HasMaxLength(200);

            // Merchant Code (MCC)
            entity.Property(t => t.MerchantCode)
                .HasMaxLength(10);

            // Description
            entity.Property(t => t.Description)
                .HasMaxLength(500)
                .IsRequired();

            // Transaction Date
            entity.Property(t => t.TransactionDate)
                .IsRequired();

            // Posting Date
            entity.Property(t => t.PostingDate)
                .IsRequired();

            // Data Source (enum stored as string)
            entity.Property(t => t.DataSource)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            // Balance After
            entity.Property(t => t.BalanceAfter)
                .HasColumnType("decimal(18,2)");

            // Reference Number
            entity.Property(t => t.ReferenceNumber)
                .HasMaxLength(100);

            // Audit timestamps
            entity.Property(t => t.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(t => t.UpdatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}