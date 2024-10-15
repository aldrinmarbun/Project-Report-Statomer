using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Report.Models;

namespace Report.Data
{
    public class ReportContext : DbContext
    {
        public ReportContext()
        {
        }

        public ReportContext (DbContextOptions<ReportContext> options) : base(options)
        {
        }

        public DbSet<Report.Models.PLContainer> PLContainer { get; set; } = default!;
        public DbSet<Report.Models.SalesContainer> SalesContainer{ get; set; } = default!;
        public DbSet<Report.Models.GroupMapping> GroupMapping { get; set; } = default!;
        public DbSet<Report.Models.CustMaster> CustMaster { get; set; } = default!;
        public DbSet<Report.Models.CustInvoice> CustInvoice { get; set; } = default;
        public DbSet<Report.Models.CustInvoiceItem> CustInvoiceItem { get; set; } = default;
        public DbSet<Report.Models.Signature> Signature {  get; set; } = default!;
        public DbSet<Report.Models.Invoice_Header> Invoice_Header { get; set; } = default!;
        public DbSet<Report.Models.Invoice_Bank> Invoice_Bank { get; set; } = default;
        public DbSet<Report.Models.DeliveryNote> DeliveryNote { get; set; } = default!;
        public DbSet<Report.Models.DeliveryNoteItem> DeliveryNoteItem {  get; set; } = default!;
        public DbSet<Report.Models.DeliveryNoteMaterialDetail> DeliveryNoteMaterialDetail { get; set; } = default!;
        public DbSet<Report.Models.uomMapping> uomMapping { get; set; } = default!;
		public DbSet<Report.Models.SalesItem> SalesItem { get; set; } = default!;
		
		// Toyo Info
		public DbSet<Report.Models.Company> Company { get; set; } = default!;
		
		// User Management
		public DbSet<Report.Models.User> UserContext { get; set; } = default!;
		public DbSet<Report.Models.Bank> BankContext { get; set; } = default!;		
		public DbSet<Report.Models.PayType> PayTypeContext { get; set; } = default!;
		
		public DbSet<Report.Models.TermHd> TermHdContext { get; set; } = default!;
		public DbSet<Report.Models.TermDt> TermDtContext { get; set; } = default!;
		
		public DbSet<Report.Models.Combo> ComboContext { get; set; } = default!;
		
		// Processed Data 
		public DbSet<Report.Models.P_Customer> P_CustomerContext { get; set; } = default!;
		public DbSet<Report.Models.P_CustInvoice> P_InvoiceContext { get; set; } = default;
		public DbSet<Report.Models.P_CustInvoiceItem> P_InvoiceItemContext { get; set; } = default;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PLContainer>().ToTable("PLContainer");

            modelBuilder.Entity<SalesContainer>().ToTable("SalesContainer");

            modelBuilder.Entity<SalesContainer>(entity =>
            {
                entity.Property(e => e.ExRate)
                    .HasColumnType("decimal(18, 14)");

                entity.Property(e => e.TaxRate)
                    .HasColumnType("decimal(18, 14)");

                //entity.Property(e => e.TotalAmountUSD)
                //    .HasColumnType("decimal(18, 2)");

                //entity.Property(e => e.TotalAmountIDR)
                //    .HasColumnType("decimal(18, 2)");

                //entity.Property(e => e.AverageTotalAmount)
                //    .HasColumnType("decimal(18, 14)");

                // Configure other properties as needed
            });
			
			modelBuilder.Entity<SalesItem>().ToTable("SalesItem");

            modelBuilder.Entity<GroupMapping>().ToTable("GroupMapping");

            modelBuilder.Entity<CustMaster>().ToTable("CustMaster");

            modelBuilder.Entity<CustInvoice>().ToTable("CustInvoice");

            modelBuilder.Entity<CustInvoiceItem>().ToTable("CustInvoiceItem");

            modelBuilder.Entity<Signature>().ToTable("Signature");

            modelBuilder.Entity<Invoice_Header>().ToTable("Invoice_Header");

            modelBuilder.Entity<Invoice_Bank>().ToTable("Invoice_Bank");

            modelBuilder.Entity<DeliveryNote>().ToTable("DeliveryNote");

            modelBuilder.Entity<DeliveryNoteItem>().ToTable("DeliveryNoteItem");

            modelBuilder.Entity<DeliveryNoteMaterialDetail>().ToTable("DeliveryNoteMaterialDetail");


			// Processed Data
            modelBuilder.Entity<uomMapping>().ToTable("uomMapping");
			modelBuilder.Entity<Company>().ToTable("tbCompany");
			modelBuilder.Entity<User>().ToTable("tbUsers");
			
			modelBuilder.Entity<Bank>().ToTable("tbBank");
			modelBuilder.Entity<PayType>().ToTable("tbPayType");
			
			modelBuilder.Entity<TermHd>().ToTable("tbTermHd");
			modelBuilder.Entity<TermDt>().ToTable("tbTermDt");
			modelBuilder.Entity<Combo>().ToTable("tbCombo");
			
			
			
			// Setting Date_Modified
			modelBuilder.Entity<Company>()
				.Property(p=> p.DateModified)
				.HasComputedColumnSql("getutcdate()")
				.ValueGeneratedOnAddOrUpdate();
				
			modelBuilder.Entity<User>()
				.Property(p=> p.DateModified)
				.HasComputedColumnSql("getutcdate()")
				.ValueGeneratedOnAddOrUpdate();
				
			modelBuilder.Entity<Bank>()
				.Property(p=> p.DateModified)
				.HasComputedColumnSql("getutcdate()")
				.ValueGeneratedOnAddOrUpdate();
				
			modelBuilder.Entity<PayType>()
				.Property(p=> p.DateModified)
				.HasComputedColumnSql("getutcdate()")
				.ValueGeneratedOnAddOrUpdate();
				
			modelBuilder.Entity<TermHd>()
				.Property(p=> p.DateModified)
				.HasComputedColumnSql("getutcdate()")
				.ValueGeneratedOnAddOrUpdate();
				
			modelBuilder.Entity<TermDt>()
				.Property(p=> p.DateModified)
				.HasComputedColumnSql("getutcdate()")
				.ValueGeneratedOnAddOrUpdate();
			
			
			
			
			
			// Compute On Add Colum ValueGeneratedOnAdd
			
			// modelBuilder.Entity<CustMaster>()
					// .Property(p => p.localLastChange)
					// .HasComputedColumnSql("getutcdate()")
					// .ValueGeneratedOnAdd();
			
			
			// Processed Data 
			modelBuilder.Entity<P_Customer>().ToTable("P_CustMaster");
			modelBuilder.Entity<P_CustInvoice>().ToTable("P_CustInvoice");
			modelBuilder.Entity<P_CustInvoiceItem>().ToTable("P_CustInvoiceItem");
	
			// Enforce Unique
			modelBuilder.Entity<P_Customer>()
						.HasIndex(e => e.RawID)
						.IsUnique();
						
						

			
			
			
			
			
			// Add Properties to SAP_UOM -> Unique
			//modelBuilder.Entity<uomMapping>(entity => 
				
			//	entity.Property(e => e.SAP_UOM).IsUnique();
			
			//);
			 //modelBuilder.Entity<uomMapping>.HasIndex(u => u.SAP_UOM).IsUnique();
			
			
        }
    }
}
