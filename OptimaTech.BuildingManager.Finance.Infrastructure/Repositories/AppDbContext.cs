using Microsoft.EntityFrameworkCore;
using OptimaTech.BuildingManager.Finance.Application.Models;
using OptimaTech.BuildingManager.Finance.Core.Entities;

namespace OptimaTech.BuildingManager.Finance.Infrastructure.Repositories
{
    public class AppDbContext : DbContext
    {
        public DbSet<TenantApplicationModel> Tenants { get; set; }
        public DbSet<CurrencyApplicationModel> Currencies { get; set; }
        public DbSet<TaxTypeApplicationModel> TaxTypes { get; set; }
        public DbSet<TransactionTypeApplicationModel> TransactionTypes { get; set; }
        public DbSet<PaymentMethodApplicationModel> PaymentMethods { get; set; }
        public DbSet<CashBookTypeApplicationModel> CashBookTypes { get; set; }
        public DbSet<InvoiceTypeApplicationModel> InvoiceTypes { get; set; }
        public DbSet<ResidentStatusApplicationModel> ResidentStatuses { get; set; }
        public DbSet<RelationshipStatusApplicationModel> RelationshipStatuses { get; set; }
        public DbSet<DebtorTypeApplicationModel> DebtorTypes { get; set; }
        public DbSet<CreditorTypeApplicationModel> CreditorTypes { get; set; }
        public DbSet<DebtorApplicationModel> Debtors { get; set; }
        public DbSet<CreditorApplicationModel> Creditors { get; set; }
        public DbSet<BankAccountApplicationModel> BankAccounts { get; set; }
        public DbSet<InvoiceApplicationModel> Invoices { get; set; }
        public DbSet<InvoicePaymentApplicationModel> InvoicePayments { get; set; }
        public DbSet<DebitNoteApplicationModel> DebitNotes { get; set; }
        public DbSet<BankAccountCreditorApplicationModel> BankAccountCreditors { get; set; }
        public DbSet<BankAccountDebtorApplicationModel> BankAccountDebtors { get; set; }
        public DbSet<TransactionApplicationModel> Transactions { get; set; }
        public DbSet<TaxTransactionApplicationModel> TaxTransactions { get; set; }
        public DbSet<CashBookApplicationModel> CashBooks { get; set; }

        public DbSet<ReceiptApplicationModel> receipts { get; set; }
        public DbSet<ReceiptPaymentApplicationModel>receiptPayments { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configure the PostgreSQL connection string
            optionsBuilder.UseNpgsql("Host=localhost;Database=OptimaTechBuildingManagerFinanceDB;Username=postgres;Password=mikroskop");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TenantApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_Tenant_Code").IsUnique();
            });

            modelBuilder.Entity<InvoiceTypeApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description);
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_InvoiceType_Code").IsUnique();
            });

            modelBuilder.Entity<CurrencyApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description);
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_Currency_Code").IsUnique();
            });

            modelBuilder.Entity<TaxTypeApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_TaxType_Code").IsUnique();
            });

            modelBuilder.Entity<TransactionTypeApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_TransactionType_Code").IsUnique();
            });

            modelBuilder.Entity<PaymentMethodApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_PaymentMethod_Code").IsUnique();
            });

            modelBuilder.Entity<CashBookTypeApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_CashBookType_Code").IsUnique();
            });

            modelBuilder.Entity<InvoiceTypeApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description);
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_InvoiceType_Code").IsUnique();
            });

            modelBuilder.Entity<DebtorTypeApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description);
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_DebtorType_Code").IsUnique();
            });

            modelBuilder.Entity<ResidentStatusApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description);
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_ResidentStatus_Code").IsUnique();
            });

            modelBuilder.Entity<RelationshipStatusApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description);
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_RelationshipStatus_Code").IsUnique();
            });

            modelBuilder.Entity<CreditorTypeApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description);
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_CreditorType_Code").IsUnique();
            });

            modelBuilder.Entity<DebtorApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.HasOne(e => e.RelationshipStatus)
                    .WithMany().HasForeignKey(e => e.RelationshipStatusId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.HasOne(e => e.DebtorType)
                    .WithMany().HasForeignKey(e => e.DebtorTypeId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.HasOne(e => e.ResidentStatus)
                    .WithMany().HasForeignKey(e => e.ResidentStatusId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.Property(e => e.NIK).HasMaxLength(16);
                entity.Property(e => e.NPWP).HasMaxLength(16);
                entity.Property(e => e.Address);
                entity.Property(e => e.Village);
                entity.Property(e => e.District);
                entity.Property(e => e.City);
                entity.Property(e => e.Province);
                entity.Property(e => e.OfficePhone);
                entity.Property(e => e.Email);
                entity.Property(e => e.MobilePhone).HasMaxLength(16);
                entity.Property(e => e.BirthDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.BirthPlace);
                entity.Property(e => e.Occupation);
                entity.Property(d => d.Religion).HasConversion<int>().IsRequired();
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_Debtor_Code").IsUnique();
            });

            modelBuilder.Entity<CreditorApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.HasOne(e => e.CreditorType)
                    .WithMany().HasForeignKey(e => e.CreditorTypeId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.Property(e => e.NPWP).HasMaxLength(16);
                entity.Property(e => e.Address);
                entity.Property(e => e.Village);
                entity.Property(e => e.District);
                entity.Property(e => e.City);
                entity.Property(e => e.Province);
                entity.Property(e => e.PICName);
                entity.Property(e => e.OfficePhone);
                entity.Property(e => e.Email);
                entity.Property(e => e.MobilePhone).HasMaxLength(16);
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_Creditor_Code").IsUnique();
            });

            modelBuilder.Entity<BankAccountApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.HasOne(e => e.Currency)
                    .WithMany().HasForeignKey(e => e.CurrencyId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.Property(e => e.AccountNumber).IsRequired();
                entity.Property(e => e.BankName).IsRequired();
                entity.Property(e => e.BankBranchName).IsRequired();
                entity.Property(e => e.AccountType).IsRequired();
                entity.Property(e => e.OwnerType).IsRequired();
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_BankAccount_Code").IsUnique();
            });

            modelBuilder.Entity<InvoiceApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.VoucherNumber).IsRequired();
                entity.Property(e => e.InvoiceDate).HasColumnType("timestamp without time zone");
                entity.HasOne(e => e.Creditor)
                    .WithMany().HasForeignKey(e => e.CreditorId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.HasOne(e => e.InvoiceType)
                    .WithMany().HasForeignKey(e => e.InvoiceTypeId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.Property(e => e.Description);
                entity.Property(e => e.ReferenceNumber);
                entity.Property(e => e.ReferenceDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.BankName);
                entity.Property(e => e.AccountNumber);
                entity.Property(e => e.GiroNumber);
                entity.Property(e => e.TaxTransactionId);
                entity.Property(e => e.ExchangeRate);
                entity.Property(e => e.JournalId);
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_Invoice_Code").IsUnique();
            });

            modelBuilder.Entity<InvoicePaymentApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.HasOne(e => e.Invoice)
                    .WithMany().HasForeignKey(e => e.InvoiceId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.HasOne(e => e.PaymentMethod)
                    .WithMany().HasForeignKey(e => e.PaymentMethodId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.Property(e => e.PaymentVoucherNumber).IsRequired();
                entity.Property(e => e.PaymentDate).IsRequired();
                entity.Property(e => e.PaymentAmount).IsRequired();
                entity.Property(e => e.JournalId);
                entity.Property(e => e.TransactionId);
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_InvoicePayment_Code").IsUnique();
            });

            modelBuilder.Entity<DebitNoteApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.HasOne(e => e.InvoicePayment)
                    .WithMany().HasForeignKey(e => e.InvoicePaymentId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.Property(e => e.IssuedDate).IsRequired();
                entity.Property(e => e.Amount).IsRequired();
                entity.Property(e => e.Description);
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_DebitNote_Code").IsUnique();
            });

            modelBuilder.Entity<BankAccountCreditorApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Creditor)
                    .WithMany().HasForeignKey(e => e.CreditorId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.HasOne(e => e.BankAccount)
                    .WithMany().HasForeignKey(e => e.BankAccountId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
            });

            modelBuilder.Entity<BankAccountDebtorApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Debtor)
                    .WithMany().HasForeignKey(e => e.DebtorId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
                entity.HasOne(e => e.BankAccount)
                    .WithMany().HasForeignKey(e => e.BankAccountId)
                    .OnDelete(DeleteBehavior.Restrict).IsRequired();
            });
            
            modelBuilder.Entity<TransactionApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Description);
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_Transaction_Code").IsUnique();
            });
            
            modelBuilder.Entity<TaxTransactionApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_TaxTransaction_Code").IsUnique();
                entity.HasOne(e => e.Tax)
                    .WithMany().HasForeignKey(e => e.TaxId)
                    .OnDelete(DeleteBehavior.Cascade).IsRequired();
            });
            
            modelBuilder.Entity<CashBookApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_CashBook_Code").IsUnique();
                entity.HasOne(e => e.CashBookType)
                    .WithMany().HasForeignKey(e => e.CashBookTypeId)
                    .OnDelete(DeleteBehavior.Cascade).IsRequired();
                entity.HasOne(e => e.Currency)
                    .WithMany().HasForeignKey(e => e.CurrencyId)
                    .OnDelete(DeleteBehavior.Cascade).IsRequired();
            });
            modelBuilder.Entity<ReceiptApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Debtorid).IsRequired();
                entity.Property(e => e.ReceiptNumber).IsRequired();
                entity.Property(e => e.ReferenceNumber).IsRequired();
                entity.Property(e => e.Amount).IsRequired();
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_Receipt_Code").IsUnique();
            });

            modelBuilder.Entity<ReceiptPaymentApplicationModel>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Code).IsRequired();
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.ReceiptId).IsRequired();
                entity.Property(e => e.TransactionTypeId).IsRequired();
                entity.Property(e => e.PaymentMethodId).IsRequired();
                entity.Property(e => e.PaymentVoucherNumber).IsRequired();
                entity.Property(e => e.PaymentDate).IsRequired();
                entity.Property(e => e.Deleted).IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.CreatedUserId);
                entity.Property(e => e.UpdatedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.UpdatedUserId);
                entity.Property(e => e.DeletedDate).HasColumnType("timestamp without time zone");
                entity.Property(e => e.DeletedUserId);
                entity.HasIndex(o => o.Code).HasDatabaseName("IX_ReceiptPayment_Code").IsUnique();
            });

        }
    }
}