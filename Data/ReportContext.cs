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
		public DbSet<Report.Models.Company> Company { get; set; } = default!;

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

            modelBuilder.Entity<uomMapping>().ToTable("uomMapping");
			
			modelBuilder.Entity<Company>().ToTable("tbCompany");
			
			// Add Properties to SAP_UOM -> Unique
			//modelBuilder.Entity<uomMapping>(entity => 
				
			//	entity.Property(e => e.SAP_UOM).IsUnique();
			
			//);
			 //modelBuilder.Entity<uomMapping>.HasIndex(u => u.SAP_UOM).IsUnique();
			
			
        }
    }
}
