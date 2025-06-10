using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Presentation;
using Microsoft.EntityFrameworkCore;
using Report.Models;
using TaxIdnProject.Models;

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

		// Inspection -> COA
		public DbSet<Report.Models.Inspection> InspectionContext { get; set; } = default!;
		public DbSet<Report.Models.InspectionFinding> InspectionFindingContext { get; set; } = default!;
		public DbSet<Report.Models.tbInspectionMaster> InspectionMasterContext { get; set; } = default!;
		public DbSet<Report.Models.CertificateOfAnalysisArchive> COAArchieveContext { get; set; } = default!;

		//public DbSet<Report.Models.COANumberArchive> CoaNumberContext { get; set; } = default!;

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
		public DbSet<Report.Models.P_DeliveryNote> P_DeliveryNoteContext { get; set; } = default;
        public DbSet<Report.Models.P_DeliveryNoteItem> P_DeliveryNoteItemContext { get; set; } = default;

		//PeriodLock
		public DbSet<Report.Models.PeriodLock> PeriodLockContext {  get; set; } = default;

        // Product Grouping
        public DbSet<Report.Models.ProductGroup> ProductGroupContext { get; set; } = default!;

		// PNL
		public DbSet<Report.Models.PNLReportData> PNLReportContext {get;set;} = default!;
		public DbSet<Report.Models.PNLCoaMaster> PNLCoaContext { get; set; } = default!;
		// END PNL

		// RawMat & Finished Goods

		public DbSet<Report.Models.RawMaterialReportData> RawMaterialReportDataContext { get; set; } = default!;

		public DbSet<GoodsReportData> FinishedGoodsContext {get; set;} = default!;

		public DbSet<Report.Models.RawMaterialMaster> RawMaterialMaster { get; set; } = default!;
        // RawMat & Finished Goods END

        // Admin Expense
        public DbSet<Report.Models.AdminReportData> AdminReportDataContext { get; set; } = default!;

		public DbSet<Report.Models.BalanceSheetReportData> BalanceSheetContext { get; set; } = default!;
		private DbSet<Report.Models.Credential> CredentialContext { get; set; } = default!;

		//Outward Bank Transfer
		public DbSet<Report.Models.OutwardBank> OutwardBankContext { get; set; } = default!;
		public DbSet<Report.Models.OutwardBankItem> OutwardBankItemContext { get; set; } = default!;
		public DbSet<F_DeliveryNote> F_DeliveryNoteContext { get; set; } = default;
		public DbSet<F_CustInvoice> F_CustInvoiceContext { get; set; } = default;


		public DbSet<Credential> GetCredentialContext {get {return this.CredentialContext;}}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

			// Cred
			modelBuilder.Entity<Credential>().ToTable("tbCredential");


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

            modelBuilder.Entity<RawMaterialMaster>().ToTable("tbRawMaterialMaster");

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

			modelBuilder.Entity<P_DeliveryNote>()
				.Property(p=> p.CurrTime)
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

			modelBuilder.Entity<P_DeliveryNote>().ToTable("P_DeliveryNote");
			modelBuilder.Entity<P_DeliveryNoteItem>().ToTable("P_DeliveryNoteItem");
	
			// // Enforce Unique
			// modelBuilder.Entity<P_Customer>()
						// .HasIndex(e => e.RawID)
						// .IsUnique();

			
			// COA -> Inspection
			modelBuilder.Entity<Inspection>().ToTable("Inspection");
			modelBuilder.Entity<InspectionFinding>().ToTable("InspectionFinding");
			modelBuilder.Entity<tbInspectionMaster>().ToTable("tbInspectionMaster");
            modelBuilder.Entity<CertificateOfAnalysisArchive>().ToTable("tbCOA_Archive");
            //modelBuilder.Entity<COANumberArchive>().ToTable("tbInspectionCOA_Archive");

            // PNL
            modelBuilder.Entity<PNLReportData>().ToTable("tbPNLReport");
			modelBuilder.Entity<PNLCoaMaster>().ToTable("tbPNLCoaMaster");

			// Raw Material && Finished Goods
			modelBuilder.Entity<RawMaterialReportData>().ToTable("tbRawMaterialReportData");
			modelBuilder.Entity<GoodsReportData>().ToTable("tbFinishedGoodsData");
			// Administration Expense
			modelBuilder.Entity<AdminReportData>().ToTable("tbAdminExpenseData");

			//PeriodLock
			modelBuilder.Entity<PeriodLock>().ToTable("tbPeriodLock");

			//Outward Bank Transfer
			modelBuilder.Entity<OutwardBank>().ToTable("tbOutwardBank");
			modelBuilder.Entity<OutwardBankItem>().ToTable("tbOutwardBankItem");
            modelBuilder.Entity<F_DeliveryNote>().ToTable("tbF_DeliveryNote");
            modelBuilder.Entity<F_CustInvoice>().ToTable("tbF_Invoice");
            // BalanceSheet Report Data
            modelBuilder.Entity<BalanceSheetReportData>().ToTable("tbBalanceSheetData");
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
			
			modelBuilder.Entity<Company>().HasData(
				new Company {CompanyCode = "STM00",
							 CompanyName = "PT. STANDARD TOYO POLYMER",
							 Address1 = "Plaza Bank Index Lantai 7",
							 Address2 = "Jl. M.H. Thamrin No.57",
							 City = "Jakarta Pusat",
							 Country = "Indonesia",
							 PostCode = "10350",
							 Phone = "(62-21) 390 3132",
							 Fax = "(62-21) 390 3132",
							 Email = null,
							 Web = "WWW.STATOMER.COM",
							 NPWP = "01.002.674.8-052.00",
							 BranchAddress1 = "Jl. Raya Merak Km. 118",
							 BranchAddress2 = "Kel. Gerem, Kec. Gerogol",
							 BranchCity = "Kota Cilegon",
							 BranchCountry = "Banten",
							 BranchPostCode = "42438",
							 BranchPhone = "(62 54) 571 221",
							 BranchFax = "(62 54) 571 221"
							}
			);
			
			modelBuilder.Entity<Signature>().HasData(
				new Signature {id = 1, Name_Signature = "KAZUNARI WATANABE", Signature_Type = "Invoice"},
				new Signature {id = 2, Name_Signature = "Ervan", Signature_Type = "Delivery Note - Menyetujui"},
				new Signature {id = 3, Name_Signature = "M.Abdurohman", Signature_Type = "Delivery Note - Hormat Kammi"}
			
			);
			
			modelBuilder.Entity<Combo>().HasData(
				new Combo {ComboCode = "71001", ComboName = "CashPaymentType", ComboDisplay = "Cash", FgActive = "y"},
				new Combo {ComboCode = "71002", ComboName = "CashPaymentType", ComboDisplay = "Cash Before Delivery", FgActive = "y"},
				new Combo {ComboCode = "71003", ComboName = "CashPaymentType", ComboDisplay = "Immediately", FgActive = "y"}
			);
			
			modelBuilder.Entity<PayType>().HasData(
				new PayType {PayCode = "TBMZI", PayName = "Transfer Mizuho Bank (IDR)", CurrCode = "IDR", Bank = "BMZI", NoRekening = "3002020150", NamaRekening = "PT. Standard Toyo Polymer", BankBranch = "Bank Mizuho Indonesia", BankAddr = "Gedung Menara Astra, Lantai 53, Jl. Jend. Sudirman Kav. 5-6, Jakarta 10220", FgNotes = "", UserID = "Yedi", UserDate = DateTime.Parse("2024-10-21 00:00:00")}, 
				new PayType {PayCode = "TBMZU", PayName = "Transfer Mizuho Bank (USD)", CurrCode = "USD", Bank = "BMZI", NoRekening = "3002020201", NamaRekening = "PT. Standard Toyo Polymer", BankBranch = "Bank Mizuho Indonesia", BankAddr = "Gedung Menara Astra, Lantai 53, Jl. Jend. Sudirman Kav. 5-6, Jakarta 10220", FgNotes = "", UserID = "Yedi", UserDate = DateTime.Parse("2024-10-21 00:00:00")}, 
				new PayType {PayCode = "TBNII", PayName = "Transfer BNI Bank (IDR)", CurrCode = "IDR", Bank = "BBNI", NoRekening = "54681", NamaRekening = "PT. Standard Toyo Polymer", BankBranch = "Bank Negara Indonesia (BNI)", BankAddr = "Cabang Thamrin Plaza Bank Index Ground Floor Jl. MH. Thamrin No. 57 Jakarta", FgNotes = "", UserID = "Yedi", UserDate = DateTime.Parse("2024-10-21 00:00:00")}, 
				new PayType {PayCode = "TBNIU", PayName = "Transfer BNI Bank (USD)", CurrCode = "USD", Bank = "BBNI", NoRekening = "56361", NamaRekening = "PT. Standard Toyo Polymer", BankBranch = "Bank Negara Indonesia (BNI)", BankAddr = "Cabang Thamrin Plaza Bank Index Ground Floor Jl. MH. Thamrin No. 57 Jakarta", FgNotes = "", UserID = "Yedi", UserDate = DateTime.Parse("2024-10-21 00:00:00")}, 
				new PayType {PayCode = "TMUFI", PayName = "Transfer MUFG Bank (IDR)", CurrCode = "IDR", Bank = "MUFG", NoRekening = "5100063786", NamaRekening = "PT. Standard Toyo Polymer", BankBranch = "MUFG Bank Ltd", BankAddr = "Mid Plaza Building 1-3Th Floor, Jl. Jend. Sudirman Kav. 10-11", FgNotes = "", UserID = "Yedi", UserDate = DateTime.Parse("2024-10-21 00:00:00")}, 
				new PayType {PayCode = "TMUFU", PayName = "Transfer MUFG Bank (USD)", CurrCode = "USD", Bank = "MUFG", NoRekening = "5300297153", NamaRekening = "PT. Standard Toyo Polymer", BankBranch = "MUFG Bank Ltd", BankAddr = "Mid Plaza Building 1-3Th Floor, Jl. Jend. Sudirman Kav. 10-11", FgNotes = "", UserID = "Yedi", UserDate = DateTime.Parse("2024-10-21 00:00:00")}, 
				new PayType {PayCode = "TTPNI", PayName = "Transfer BTPN Bank (IDR)", CurrCode = "IDR", Bank = "BTPN", NoRekening = "1011553301", NamaRekening = "PT. Standard Toyo Polymer", BankBranch = "Bank BTPN", BankAddr = "Menara BTPN, 29th Floor, CBD Mega Kuningan, Jl.Dr.Ide Anak Agung Gde Agung Kav 5.5-5.6 Jakarta", FgNotes = "", UserID = "Yedi", UserDate = DateTime.Parse("2024-10-21 00:00:00")}, 
				new PayType {PayCode = "TTPNU", PayName = "Transfer BTPN Bank (USD)", CurrCode = "USD", Bank = "BTPN", NoRekening = "1011553302", NamaRekening = "PT. Standard Toyo Polymer", BankBranch = "Bank BTPN", BankAddr = "Menara BTPN, 29th Floor, CBD Mega Kuningan, Jl.Dr.Ide Anak Agung Gde Agung Kav 5.5-5.6 Jakarta", FgNotes = "", UserID = "Yedi", UserDate = DateTime.Parse("2024-10-21 00:00:00")} 
			);
			
			modelBuilder.Entity<ProductGroup>().HasData(
				new ProductGroup { ID = 1, MaterialID = "PR-1000", MaterialGroup = "PR-1000", MaterialDesc = "PVC PR-1000", ProductCat = "Import", Group= "Non STM Resin - Import", fgActive = "y"}, 
				new ProductGroup { ID = 2, MaterialID = "PR-1000-JMB", MaterialGroup = "PR-1000", MaterialDesc = "PVC PR-1000", ProductCat = "Import", Group = "Non STM Resin - Import", fgActive = "y"}, 
				new ProductGroup { ID = 3, MaterialID = "PR-1000-WRP", MaterialGroup = "PR-1000", MaterialDesc = "PVC PR-1000", ProductCat = "Import", Group = "Non STM Resin - Import", fgActive = "y"}, 
				new ProductGroup { ID = 4, MaterialID = "PR-1000R", MaterialGroup = "PR-1000", MaterialDesc = "PVC PR-1000R", ProductCat = "Import", Group = "Non STM Resin - Import", fgActive = "y"}, 
				new ProductGroup { ID = 5, MaterialID = "PR-1000S", MaterialGroup = "PR-1000S", MaterialDesc = "PVC PR-1000S", ProductCat = "Import", Group = "Non STM Resin - Import", fgActive = "y"}, 
				new ProductGroup { ID = 6, MaterialID = "PR-1000S-JMB", MaterialGroup = "PR-1000S", MaterialDesc = "PVC PR-1000", ProductCat = "Import", Group = "Non STM Resin - Import", fgActive = "y"}, 
				new ProductGroup { ID = 7, MaterialID = "PR-1000S-WRP", MaterialGroup = "PR-1000S", MaterialDesc = "PVC PR-1000S", ProductCat = "Import", Group = "Non STM Resin - Import", fgActive = "y"}, 
				new ProductGroup { ID = 8, MaterialID = "PR-1300", MaterialGroup = "PR-1300", MaterialDesc = "PVC PR-1300", ProductCat = "Import", Group = "Non STM Resin - Import", fgActive = "y"}, 
				new ProductGroup { ID = 9, MaterialID = "PR-700", MaterialGroup = "PR-700", MaterialDesc = "PVC PR-700", ProductCat = "Import", Group = "Non STM Resin - Import", fgActive = "y"}, 
				new ProductGroup { ID = 10, MaterialID = "S57-JMB", MaterialGroup = "STM-57", MaterialDesc = "PVC RESIN STM-57", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 11, MaterialID = "S57-OOS", MaterialGroup = "STM-57", MaterialDesc = "PVC RESIN STM-57 Off Spec", ProductCat = "Local", Group = "STM Resin Off Spec", fgActive = "y"}, 
				new ProductGroup { ID = 12, MaterialID = "S57-WRP", MaterialGroup = "STM-57", MaterialDesc = "PVC RESIN STM-57", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 13, MaterialID = "S57-WVN", MaterialGroup = "STM-57", MaterialDesc = "PVC RESIN STM-57", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 14, MaterialID = "S65-OOS", MaterialGroup = "STM-65", MaterialDesc = "PVC RESIN STM-65 Off Spec", ProductCat = "Local", Group = "STM Resin Off Spec", fgActive = "y"}, 
				new ProductGroup { ID = 15, MaterialID = "S65G-JMB", MaterialGroup = "STM-65", MaterialDesc = "PVC RESIN STM-65", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 16, MaterialID = "S65G-OOS", MaterialGroup = "STM-65", MaterialDesc = "PVC RESIN STM-65 Off Spec", ProductCat = "Local", Group = "STM Resin Off Spec", fgActive = "y"}, 
				new ProductGroup { ID = 17, MaterialID = "S65G-WRP", MaterialGroup = "STM-65", MaterialDesc = "PVC RESIN STM-65", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 18, MaterialID = "S65G-WVN", MaterialGroup = "STM-65", MaterialDesc = "PVC RESIN STM-65", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 19, MaterialID = "S65P-JMB", MaterialGroup = "STM-65", MaterialDesc = "PVC RESIN STM-65", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 20, MaterialID = "S65P-OOS", MaterialGroup = "STM-65", MaterialDesc = "PVC RESIN STM-65 Off Spec", ProductCat = "Local", Group = "STM Resin Off Spec", fgActive = "y"}, 
				new ProductGroup { ID = 21, MaterialID = "S65P-WRP", MaterialGroup = "STM-65", MaterialDesc = "PVC RESIN STM-65", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 22, MaterialID = "S65P-WVN", MaterialGroup = "STM-65", MaterialDesc = "PVC RESIN STM-65", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 23, MaterialID = "S65S-JMB", MaterialGroup = "STM-65S", MaterialDesc = "PVC RESIN STM-65 S", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 24, MaterialID = "S65S-OOS", MaterialGroup = "STM-65S", MaterialDesc = "PVC RESIN STM-65 S Off Spec", ProductCat = "Local", Group = "STM Resin Off Spec", fgActive = "y"}, 
				new ProductGroup { ID = 25, MaterialID = "S65S-WRP", MaterialGroup = "STM-65S", MaterialDesc = "PVC RESIN STM-65 S", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 26, MaterialID = "S65S-WVN", MaterialGroup = "STM-65S", MaterialDesc = "PVC RESIN STM-65 S", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 27, MaterialID = "S70-JMB", MaterialGroup = "STM-70", MaterialDesc = "PVC RESIN STM-70", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 28, MaterialID = "S70-OOS", MaterialGroup = "STM-70", MaterialDesc = "PVC RESIN STM-70 Off Spec", ProductCat = "Local", Group = "STM Resin Off Spec", fgActive = "y"}, 
				new ProductGroup { ID = 29, MaterialID = "S70-WRP", MaterialGroup = "STM-70", MaterialDesc = "PVC RESIN STM-70", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 30, MaterialID = "S70-WVN", MaterialGroup = "STM-70", MaterialDesc = "PVC RESIN STM-70", ProductCat = "Local", Group = "STM Resin", fgActive = "y"}, 
				new ProductGroup { ID = 31, MaterialID = "SP-660", MaterialGroup = "SP-660", MaterialDesc = "PVC SP-660", ProductCat = "Trading", Group = "Non STM Resin - Trading", fgActive = "y"}, 
				new ProductGroup { ID = 32, MaterialID = "TH-1000", MaterialGroup = "TH-1000", MaterialDesc = "PVC TH-1000", ProductCat = "Import", Group = "Non STM Resin - Import", fgActive = "y"}, 
				new ProductGroup { ID = 33, MaterialID = "TH-1000R", MaterialGroup = "TH-1000", MaterialDesc = "PVC TH-1000R", ProductCat = "Import", Group = "Non STM Resin - Import", fgActive = "y"}, 
				new ProductGroup { ID = 34, MaterialID = "TH-1000S", MaterialGroup = "TH-1000S", MaterialDesc = "PVC TH-1000S", ProductCat = "Import", Group = "Non STM Resin - Import", fgActive = "y"}, 
				new ProductGroup { ID = 35, MaterialID = "TH-1300", MaterialGroup = "TH-1300", MaterialDesc = "PVC TH-1300", ProductCat = "Import", Group = "Non STM Resin - Import", fgActive = "y"}, 
				new ProductGroup { ID = 36, MaterialID = "TH-800", MaterialGroup = "TH-800", MaterialDesc = "PVC TH-800", ProductCat = "Import", Group = "Non STM Resin - Import", fgActive = "y"}
			);
			
			modelBuilder.Entity<TermDt>().HasData(
				new TermDt { TermCode = "20NM", Period = 1, TypeRange = "week", XRange = 1, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z001", Period = 1, TypeRange = "day", XRange = 14, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z002", Period = 1, TypeRange = "day", XRange = 150, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z003", Period = 1, TypeRange = "day", XRange = 1, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z004", Period = 1, TypeRange = "day", XRange = 180, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z005", Period = 1, TypeRange = "week", XRange = 1, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z006", Period = 1, TypeRange = "day", XRange = 21, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z007", Period = 1, TypeRange = "month", XRange = 2, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z008", Period = 1, TypeRange = "month", XRange = 2, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z009", Period = 1, TypeRange = "day", XRange = 30, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z010", Period = 1, TypeRange = "day", XRange = 3, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z011", Period = 1, TypeRange = "month", XRange = 3, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z012", Period = 1, TypeRange = "month", XRange = 3, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z013", Period = 1, TypeRange = "day", XRange = 45, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z014", Period = 1, TypeRange = "day", XRange = 5, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z015", Period = 1, TypeRange = "day", XRange = 60, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z016", Period = 1, TypeRange = "day", XRange = 7, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z017", Period = 1, TypeRange = "day", XRange = 90, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z018", Period = 1, TypeRange = "day", XRange = 1, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z019", Period = 1, TypeRange = "day", XRange = 0, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z020", Period = 1, TypeRange = "day", XRange = 0, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z021", Period = 1, TypeRange = "day", XRange = 10, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z022", Period = 1, TypeRange = "day", XRange = 30, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z023", Period = 1, TypeRange = "day", XRange = 5, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z024", Period = 1, TypeRange = "day", XRange = 5, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z025", Period = 1, TypeRange = "day", XRange = 5, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z026", Period = 1, TypeRange = "day", XRange = 30, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z027", Period = 1, TypeRange = "day", XRange = 45, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z028", Period = 1, TypeRange = "day", XRange = 60, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z029", Period = 1, TypeRange = "day", XRange = 60, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z030", Period = 1, TypeRange = "day", XRange = 60, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z031", Period = 1, TypeRange = "day", XRange = 1, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}, 
				new TermDt { TermCode = "Z032", Period = 1, TypeRange = "day", XRange = 1, Percentage = (decimal?)100.00, PPn = (decimal?)100.00}
			);
			
			modelBuilder.Entity<TermHd>().HasData(
				new TermHd { TermCode = "20NM", TermName = "Date of 20 Next Month", TypeRange = "week", XPeriod = 1, XRange = 1, Condition = "End of Month", AddDay = 20, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-21 00:00:00")}, 
				new TermHd { TermCode = "Z001", TermName = "14 Days", TypeRange = "day", XPeriod = 1, XRange = 14, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z002", TermName = "150 Hari setelah tanggal Surat Jalan Terakhir", TypeRange = "day", XPeriod = 1, XRange = 150, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z003", TermName = "Date Of 15 Next Month", TypeRange = "day", XPeriod = 1, XRange = 1, Condition = "End of Month", AddDay = 15, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z004", TermName = "180 Hari Dari Tanggal Surat Jalan", TypeRange = "day", XPeriod = 1, XRange = 180, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z005", TermName = "Date Of 20 Next Month", TypeRange = "week", XPeriod = 1, XRange = 1, Condition = "End of Month", AddDay = 20, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z006", TermName = "21 Days", TypeRange = "day", XPeriod = 1, XRange = 21, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z007", TermName = "2 Months", TypeRange = "month", XPeriod = 1, XRange = 2, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z008", TermName = "2 Months Ending", TypeRange = "month", XPeriod = 1, XRange = 2, Condition = "End of Month", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z009", TermName = "30 Days", TypeRange = "day", XPeriod = 1, XRange = 30, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z010", TermName = "3 Days", TypeRange = "day", XPeriod = 1, XRange = 3, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z011", TermName = "3 Months Ending", TypeRange = "month", XPeriod = 1, XRange = 3, Condition = "End of Month", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z012", TermName = "3 Months", TypeRange = "month", XPeriod = 1, XRange = 3, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z013", TermName = "45 Days", TypeRange = "day", XPeriod = 1, XRange = 45, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z014", TermName = "5 Days", TypeRange = "day", XPeriod = 1, XRange = 5, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z015", TermName = "60 Days", TypeRange = "day", XPeriod = 1, XRange = 60, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z016", TermName = "7 Days", TypeRange = "day", XPeriod = 1, XRange = 7, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z017", TermName = "90 Days", TypeRange = "day", XPeriod = 1, XRange = 90, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z018", TermName = "Cash Before Delivery", TypeRange = "day", XPeriod = 1, XRange = 1, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z019", TermName = "Cash As PO Note", TypeRange = "day", XPeriod = 1, XRange = 0, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z020", TermName = "Cash", TypeRange = "day", XPeriod = 1, XRange = 0, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z021", TermName = "T/T Remittance 10 Days After B/L Date", TypeRange = "day", XPeriod = 1, XRange = 10, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z022", TermName = "T/T 30 Days After B/L Date", TypeRange = "day", XPeriod = 1, XRange = 30, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z023", TermName = "T.T. Remittance At 5 Days After B/L Date", TypeRange = "day", XPeriod = 1, XRange = 5, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z024", TermName = "T.T. Remittance In 5 Days After Receipt Of S/Docs.", TypeRange = "day", XPeriod = 1, XRange = 5, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z025", TermName = "LC At Sight", TypeRange = "day", XPeriod = 1, XRange = 5, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z026", TermName = "LC 30 Days", TypeRange = "day", XPeriod = 1, XRange = 30, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z027", TermName = "LC 45 Days", TypeRange = "day", XPeriod = 1, XRange = 45, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z028", TermName = "60 Hari Dari Tgl Surat Jalan Terakhir", TypeRange = "day", XPeriod = 1, XRange = 60, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z029", TermName = "60 Hari Setelah Tanggal Terakhir Surat Jalan", TypeRange = "day", XPeriod = 1, XRange = 60, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z030", TermName = "LC 60 Days", TypeRange = "day", XPeriod = 1, XRange = 60, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z031", TermName = "T/T Before Shipment", TypeRange = "day", XPeriod = 1, XRange = 1, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}, 
				new TermHd { TermCode = "Z032", TermName = "T/T Remittance", TypeRange = "day", XPeriod = 1, XRange = 1, Condition = "Same With Range", AddDay = 0, UserID = "Yedi", UserDate = DateTime.Parse("2024-10-30 13:00:14")}
			);
			
			
			// Add Properties to SAP_UOM -> Unique
			//modelBuilder.Entity<uomMapping>(entity => 
				
			//	entity.Property(e => e.SAP_UOM).IsUnique();
			
			//);
			 //modelBuilder.Entity<uomMapping>.HasIndex(u => u.SAP_UOM).IsUnique();
			
			
        }
    }
}
