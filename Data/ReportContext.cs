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
		
		
		// Product Grouping
		public DbSet<Report.Models.ProductGroup> ProductGroupContext { get; set; } = default!;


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
			
			// Product Group
			modelBuilder.Entity<ProductGroup>().ToTable("tbProductGroupMaster");
			
			
			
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
						
						

			
			
			// TimeStamp for Seeding
			DateTime seedingTime = DateTime.Now;
			
			// Seeding
			modelBuilder.Entity<uomMapping>().HasData(
				new uomMapping {ID = 1, SAP_UOM = "22", SAP_Description="Sack", USER_UOM="22", edited_by="Admin@Bravura", Last_Modified=seedingTime}, 											// 1
				new uomMapping {ID = 2, SAP_UOM = "5B", SAP_Description="Batch", USER_UOM="5B", edited_by="Admin@Bravura", Last_Modified=seedingTime}, 											// 2
				new uomMapping {ID = 3, SAP_UOM = "A39", SAP_Description="Cubic meter per kilogram", USER_UOM="A39", edited_by="Admin@Bravura", Last_Modified=seedingTime}, 					// 3
				new uomMapping {ID = 4,SAP_UOM = "AB", SAP_Description="Pack", USER_UOM="AB", edited_by="Admin@Bravura", Last_Modified=seedingTime}, 											// 4
				new uomMapping {ID = 5,SAP_UOM = "ACT", SAP_Description="Activity", USER_UOM="ACT", edited_by="Admin@Bravura", Last_Modified=seedingTime}, 									// 5
				new uomMapping {ID = 6,SAP_UOM = "ANN", SAP_Description="Year", USER_UOM="ANN", edited_by="Admin@Bravura", Last_Modified=seedingTime}, 										// 6
				new uomMapping {ID = 7,SAP_UOM = "AU", SAP_Description="Unit", USER_UOM="AU", edited_by="Admin@Bravura", Last_Modified=seedingTime}, 											// 7
				new uomMapping {ID = 8,SAP_UOM = "CCT", SAP_Description="Carrying capacity in metric ton", USER_UOM="CCT", edited_by="Admin@Bravura", Last_Modified=seedingTime}, 				// 8
				new uomMapping {ID = 9,SAP_UOM = "CEN", SAP_Description="Hundred", USER_UOM="CEN", edited_by="Admin@Bravura", Last_Modified=seedingTime}, 										// 9
				new uomMapping {ID = 10,SAP_UOM = "CTM", SAP_Description="Metric carat", USER_UOM="CTM", edited_by="Admin@Bravura", Last_Modified=seedingTime}, 								// 10
				new uomMapping {ID = 11,SAP_UOM = "D30", SAP_Description="Terajoule", USER_UOM="D30", edited_by="Admin@Bravura", Last_Modified=seedingTime}, 									// 11
				new uomMapping {ID = 12,SAP_UOM = "D50", SAP_Description="Volt per meter", USER_UOM="D50", edited_by="Admin@Bravura", Last_Modified=seedingTime}, 								// 12
				new uomMapping {ID = 13,SAP_UOM = "DAY", SAP_Description="Day(s)", USER_UOM="DAY", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 13
				new uomMapping {ID = 14,SAP_UOM = "DPC", SAP_Description="Pieces", USER_UOM="DPC", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 14
				new uomMapping {ID = 15,SAP_UOM = "DZN", SAP_Description="Dozen", USER_UOM="DZN", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 15
				new uomMapping {ID = 16,SAP_UOM = "E49", SAP_Description="Working day(s)", USER_UOM="E49", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 16
				new uomMapping {ID = 17,SAP_UOM = "EA", SAP_Description="Each", USER_UOM="EA", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 17
				new uomMapping {ID = 18,SAP_UOM = "FTQ", SAP_Description="Cubic foot", USER_UOM="FTQ", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 18
				new uomMapping {ID = 19,SAP_UOM = "GB", SAP_Description="Gallon", USER_UOM="GB", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 19
				new uomMapping {ID = 20,SAP_UOM = "GFI", SAP_Description="Gram of fissile isotope", USER_UOM="GFI", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 20
				new uomMapping {ID = 21, SAP_UOM = "GRM", SAP_Description="Gram", USER_UOM="GRM", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 21
				new uomMapping {ID = 22,SAP_UOM = "GT", SAP_Description="Gross ton", USER_UOM="GT", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 22
				new uomMapping {ID = 23,SAP_UOM = "HUR", SAP_Description="Hour(s)", USER_UOM="HUR", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 23
				new uomMapping {ID = 24,SAP_UOM = "JOU", SAP_Description="Joule", USER_UOM="JOU", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 24
				new uomMapping {ID = 25,SAP_UOM = "K6", SAP_Description="Kiloliter", USER_UOM="K6", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 25
				new uomMapping {ID = 26,SAP_UOM = "KCC", SAP_Description="Kilogram of choline chloride", USER_UOM="KCC", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 26
				new uomMapping {ID = 27,SAP_UOM = "KDW", SAP_Description="Kilogram drained net weight", USER_UOM="KDW", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 27
				new uomMapping {ID = 28,SAP_UOM = "KGM", SAP_Description="Kilogram", USER_UOM="KG", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 28
				new uomMapping {ID = 29,SAP_UOM = "KHY", SAP_Description="Kilogram of hydrogen peroxide", USER_UOM="KHY", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 29
				new uomMapping {ID = 30,SAP_UOM = "KMA", SAP_Description="Kilogram of methylamine", USER_UOM="KMA", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 30
				new uomMapping {ID = 31,SAP_UOM = "KMT", SAP_Description="Kilometer", USER_UOM="KMT", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 31
				new uomMapping {ID = 32,SAP_UOM = "KNI", SAP_Description="Kilogram of nitrogen", USER_UOM="KNI", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 32
				new uomMapping {ID = 33,SAP_UOM = "KPH", SAP_Description="Kilogram of caustic potash", USER_UOM="KPH", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 33
				new uomMapping {ID = 34,SAP_UOM = "KPO", SAP_Description="Kilogram of potassium oxide", USER_UOM="KPO", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 34
				new uomMapping {ID = 35,SAP_UOM = "KPP", SAP_Description="Kilogram of phosphoric anhydride", USER_UOM="KPP", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 35
				new uomMapping {ID = 36,SAP_UOM = "KSD", SAP_Description="Kilogram of substance 90 % dry", USER_UOM="KSD", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 36
				new uomMapping {ID = 37,SAP_UOM = "KSH", SAP_Description="Kilogram of caustic soda", USER_UOM="KSH", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 37
				new uomMapping {ID = 38,SAP_UOM = "KUR", SAP_Description="Kilogram of uranium", USER_UOM="KUR", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 38
				new uomMapping {ID = 39,SAP_UOM = "LPA", SAP_Description="Liter of pure alcohol", USER_UOM="LPA", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 39
				new uomMapping {ID = 40,SAP_UOM = "LTR", SAP_Description="Liter", USER_UOM="LTR", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 40
				new uomMapping {ID = 41,SAP_UOM = "MIL", SAP_Description="Thousand", USER_UOM="MIL", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 41
				new uomMapping {ID = 42,SAP_UOM = "MIN", SAP_Description="Minute [unit of time]", USER_UOM="MIN", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 42
				new uomMapping {ID = 43,SAP_UOM = "MON", SAP_Description="Month", USER_UOM="MON", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 43
				new uomMapping {ID = 44,SAP_UOM = "MTK", SAP_Description="Square meter", USER_UOM="MTK", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 44
				new uomMapping {ID = 45,SAP_UOM = "MTQ", SAP_Description="Cubic meter", USER_UOM="MTQ", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 45
				new uomMapping {ID = 46,SAP_UOM = "MTR", SAP_Description="Meter", USER_UOM="MTR", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 46
				new uomMapping {ID = 47,SAP_UOM = "MWH", SAP_Description="Megawatt hour (1000 kW.h)", USER_UOM="MWH", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 47
				new uomMapping {ID = 48,SAP_UOM = "NCL", SAP_Description="Sack", USER_UOM="NCL", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 48
				new uomMapping {ID = 49,SAP_UOM = "P1", SAP_Description="Percent", USER_UOM="P1", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 49
				new uomMapping {ID = 50,SAP_UOM = "PR", SAP_Description="Pair", USER_UOM="PR", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 50
				new uomMapping {ID = 51,SAP_UOM = "R9", SAP_Description="Thousand cubic meter", USER_UOM="R9", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 51
				new uomMapping {ID = 52,SAP_UOM = "SEC", SAP_Description="Second [unit of time]", USER_UOM="SEC", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 52
				new uomMapping {ID = 53,SAP_UOM = "SET", SAP_Description="Set", USER_UOM="SET", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 53
				new uomMapping {ID = 54,SAP_UOM = "SMI", SAP_Description="Mile (statute mile)", USER_UOM="SMI", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 54
				new uomMapping {ID = 55,SAP_UOM = "TNE", SAP_Description="Ton (metric ton)", USER_UOM="TNE", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 55
				new uomMapping {ID = 56,SAP_UOM = "WEE", SAP_Description="Week", USER_UOM="WEE", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 56
				new uomMapping {ID = 57,SAP_UOM = "XBO", SAP_Description="Bottle", USER_UOM="XBO", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 57
				new uomMapping {ID = 58,SAP_UOM = "XBR", SAP_Description="Bar", USER_UOM="XBR", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 58
				new uomMapping {ID = 59,SAP_UOM = "XBX", SAP_Description="Box", USER_UOM="XBX", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 59
				new uomMapping {ID = 60,SAP_UOM = "XCR", SAP_Description="Crate", USER_UOM="XCR", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 60
				new uomMapping {ID = 61,SAP_UOM = "XCX", SAP_Description="Can", USER_UOM="XCX", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 61
				new uomMapping {ID = 62,SAP_UOM = "XDR", SAP_Description="Drum", USER_UOM="XDR", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 62
				new uomMapping {ID = 63,SAP_UOM = "XLT", SAP_Description="Lot", USER_UOM="XLT", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 63
				new uomMapping {ID = 64,SAP_UOM = "XPE", SAP_Description="Dus", USER_UOM="XPE", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 64
				new uomMapping {ID = 65,SAP_UOM = "XPL", SAP_Description="Pail", USER_UOM="XPL", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 65
				new uomMapping {ID = 66,SAP_UOM = "XPX", SAP_Description="Pallet", USER_UOM="XPX", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 66
				new uomMapping {ID = 67,SAP_UOM = "XRO", SAP_Description="Roll", USER_UOM="XRO", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 67
				new uomMapping {ID = 68,SAP_UOM = "XST", SAP_Description="Sheet", USER_UOM="XST", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 68
				new uomMapping {ID = 69,SAP_UOM = "XTN", SAP_Description="Tin", USER_UOM="XTN", edited_by="Admin@Bravura", Last_Modified=seedingTime}, // 69
				new uomMapping {ID = 70,SAP_UOM = "XTU", SAP_Description="Tube", USER_UOM="XTU", edited_by="Admin@Bravura", Last_Modified=seedingTime} // 70
			);
			
			
			
			// Add Properties to SAP_UOM -> Unique
			//modelBuilder.Entity<uomMapping>(entity => 
				
			//	entity.Property(e => e.SAP_UOM).IsUnique();
			
			//);
			 //modelBuilder.Entity<uomMapping>.HasIndex(u => u.SAP_UOM).IsUnique();
			
			
        }
    }
}
