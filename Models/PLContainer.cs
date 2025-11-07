using DocumentFormat.OpenXml.Office.CoverPageProps;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.ObjectModelRemoting;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Permissions;

namespace Report.Models
{
    public class PLContainer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public string? ObjectID { get; set; }
        public string? ChartOfAccountsItemCode { get; set; }
        public string? ChartOfAccountsItemCodeText { get; set; }
        public string? Currency { get; set; }
        public float? LocalCurrencyAmount { get; set; }
    }

    public class SalesContainer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public string? JournalID { get; set; }
        public string? ObjectID { get; set; }
        public string? SetofBooks { get; set; }

        // Not Ysed
		public string? Item_FormattedID { get; set; }
		public bool? CancellationDocumentIndicator {get; set;}
        public string? TypeCode { get; set; }
        public string? TypeCodeText { get; set; }
        public DateTime? PostingDate { get; set; }
        public decimal? ExRate { get; set; }
        public decimal? TaxRate { get; set; }
        public string? ObjectNodeTypeCodeText { get; set; }
        public string? AccountingClosingStepCodeText { get; set; }
        public string? CompanyUUID { get; set; }
        public string? FiscalYearID { get; set; }
        public string? FiscalYearID1 { get; set; }
        public string? ID2 { get; set; }
        public string? Note { get; set; }
        public DateTime? OriginalEntryDocumentDate { get; set; }
        public string? OriginalEntryDocumentLegalID { get; set; }
        public string? OriginalEntryDocumentLegalIDTypeCode { get; set; }
        public string? OriginalEntryDocumentLegalIDTypeCodeText { get; set; }
        public string? OriginalEntryDocumentPartnerID { get; set; }
        public DateTime? CreationDateTime { get; set; }
        public string? CreationIdentityUUID { get; set; }
        public string? LastChangeIdentityUUID { get; set; }
        public DateTime? LastChangeDateTime { get; set; }
        public string? UUID { get; set; }
        public string? OriginalEntryDocumentCreationIdentityUUID { get; set; }


		// //BPTN = Business Partner Tax Number
		// public string? BPTN_ObjectID { get; set; }
		// public string? BPTN_TaxIdentificationNumberTypeCode { get; set; }
		// public string? BPTN_TaxIdentificationNumberTypeCodeText { get; set; }
		// public string? BPTN_CountryCode { get; set; }
		// public string? BPTN_CountryCodeText { get; set; }
		// public string? BPTN_PartyTaxID { get; set; }
		// //Address Snapshot
		// public string? AS_ObjectID { get; set; }
		// public string? AS_UUID { get; set; }
		// public string? AS_ObjectNodeTypeCode { get; set; }
		// public string? AS_ObjectNodeTypeCodeText { get; set; }
		// public string? AS_ObjectTypeCode { get; set; }
		// public string? AS_ObjectTypeCodeText { get; set; }
		// public string? AS_UUID10 { get; set; }
		// public DateTime? AS_EndDateTime { get; set; }
		// public DateTime? AS_StartDateTime { get; set; }
		// public string? AS_CorrespondenceLanguageCode { get; set; }
		// public string? AS_CorrespondenceLanguageCodeText { get; set; }
		// public string? AS_FormattedNumberDescription { get; set; }
		// public string? AS_NormalisedNumberDescription { get; set; }
		// public string? AS_NormalisedURI { get; set; }
		// public string? AS_URI { get; set; }
		// public string? AS_FormattedNumberDescription1 { get; set; }
		// public string? AS_NormalisedNumberDescription1 { get; set; }
		// public string? AS_FormattedNumberDescription2 { get; set; }
		// public string? AS_URI1 { get; set; }
		// public string? ASname_ObjectID { get; set; }
		// public string? ASname_ParentObjectID { get; set; }
		// public string? ASname_FormattedName { get; set; }
		// public string? ASname_languageCode { get; set; }
		// public string? ASname_languageCodeText { get; set; }
		// public string? ASaddress_ObjectID { get; set; }
		// public string? ASaddress_ParentObjectID { get; set; }
		// public string? ASaddress_FormattedPostalAddressDescription { get; set; }
		// public string? AStelephone_ObjectID { get; set; }
		// public string? AStelephone_ParentObjectID { get; set; }
		// public string? AStelephone_FormattedNumberDescription { get; set; }
		// public string? AStelephone_NormalisedNumberDescription { get; set; }
		// public string? ASemail_ObjectID { get; set; }
		// public string? ASemail_ParentObjectID { get; set; }
		// public string? ASemail_URI { get; set; }
		// public string? ASemail_NormalisedURI { get; set; }
		// public string? BPCommon_ObjectID { get; set; }
		// public string? BPCommon_BusinessPartnerName { get; set; }
		// public string? BPCommon_BusinessPartnerFormattedName { get; set; }
		// public string? ItemGroup { get; set; }
		// public decimal? AmountUSD { get; set; }
		// public decimal? AmountIDR { get; set; }
		// public decimal? VAT { get; set; }
		// public decimal? TotalAmountUSD { get; set; }
		// public decimal? TotalAmountIDR { get; set; }
		// public decimal? AverageTotalAmount { get; set; }
	}

	public class SalesItem {
		
		[Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
		public string? ObjectID { get; set; }
		public string? ParentObjectID { get; set; }
		
		// Optional ??
		public string? ChartOfAccountsCode { get; set; }
		public string? ChartOfAccountsCodeText { get; set; }

		public string? ChartOfAccountsItemCode { get; set; }
		public string? ChartOfAccountsItemCodeText { get; set; }

		public string? ObjectTypeCode { get; set; }
		public string? ObjectTypeCodeText { get; set; }
		
		public decimal? ValuationQuantity { get; set; }
		
		public string? unitCode { get; set; }
		public string? unitCodeText { get; set; }
		
		public decimal? LineItemCurrencyAmount { get; set; }
		public string? currencyCode { get; set; }
		public string? currencyCodeText { get; set; }
		public decimal? AmountUSD { get; set; }
		public decimal? TotalAmountUSD { get; set; }
		public decimal? VAT { get; set; }
		public decimal? AverageTotalAmount { get; set; }
		
		public decimal? LocalCurrencyAmount { get; set; }
		
		public string? InternalID { get; set; }
		public string? Description { get; set; }
		public string? ItemGroup {get; set;}
		
		public string? DebitCreditCode { get; set; }
		public string? DebitCreditCodeText { get; set; }
		
		
	}
    public class GroupMapping
    {
        public int Id { get; set; }
        public string ItemDescription { get; set; }
        public string GroupType { get; set; }

    }

    public class CustMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public string? ObjectID { get; set; }
        public string? UUID { get; set; }
        public string? InternalID { get; set; }
        public string? Bank_Code {  get; set; }
        public string? CategoryCode { get; set; }
        public string? CategoryCodeText { get; set; }
        public string? LifeCycleStatusCode { get; set; }
        public string? LifeCycleStatusCodeText { get; set; }
        public string? ABCClassificationCode { get; set; }
        public string? ABCClassificationCodeText { get; set; }
        public string? IndustrialSectorCode { get; set; }
        public string? IndustrialSectorCodeText { get; set; }
        public string? NielsenID { get; set; }
        public string? NielsenIDText { get; set; }
        public string? OrderBlockingReasonCode { get; set; }
        public string? OrderBlockingReasonCodeText { get; set; }
        public string? FulfilmentBlockingReasonCode { get; set; }
        public string? FulfilmentBlockingReasonCodeText { get; set; }
        public string? InvoicingBlockingReasonCode { get; set; }
        public string? InvoicingBlockingReasonCodeText { get; set; }
        public string? BusinessPartnerFormattedName { get; set; }
        public string? SortingFormattedName { get; set; }
        public string? ContactAllowedCode { get; set; }
        public string? ContactAllowedCodeText { get; set; }
        public string? LegalCompetenceIndicator { get; set; }
        public string? CompanyLegalFormCode { get; set; }
        public string? CompanyLegalFormCodeText { get; set; }
        public string? OrganisationFirstLineName { get; set; }
        public string? OrganisationSecondLineName { get; set; }
        public string? PersonFormOfAddressCode { get; set; }
        public string? PersonFormOfAddressCodeText { get; set; }
        public string? PersonAcademicTitleCode { get; set; }
        public string? PersonAcademicTitleCodeText { get; set; }
        public string? PersonGivenName { get; set; }
        public string? PersonMiddleName { get; set; }
        public string? PersonFamilyName { get; set; }
        public string? PersonBirthName { get; set; }
        public string? PersonNickName { get; set; }
        public string? PersonGenderCode { get; set; }
        public string? PersonGenderCodeText { get; set; }
        public DateTime? PersonBirthDate { get; set; }
        public string? PersonProfessionCode { get; set; }
        public string? PersonProfessionCodeText { get; set; }
        public string? PersonCommunicationLanguageCode { get; set; }
        public string? PersonCommunicationLanguageCodeText { get; set; }
        public DateTime? CreationDateTime { get; set; }
        public DateTime? LastchangeDate { get; set; }
        public string? VerbalCommunicationLanguageCode { get; set; }
        public string? VerbalCommunicationLanguageCodeText { get; set; }
        public string? BusinessPartnerName { get; set; }
        public string? role_ObjectID { get; set; }
        public string? role_ParentObjectID { get; set; }
        public string? role_BusinessCharacterCode { get; set; }
        public string? role_BusinessCharacterCodeText { get; set; }
        public string? role_BusinessObjectTypeCode { get; set; }
        public string? role_BusinessObjectTypeCodeText { get; set; }
        public string? role_RoleCode { get; set; }
        public string? role_RoleCodeText { get; set; }
        //af = address info
        public string? ai_ObjectID { get; set; }
        public string? ai_ParentObjectID { get; set; }
        public string? ai_UUID { get; set; }
        public string? aiCustomer_ObjectID { get; set; }
        public string? aiCustomer_UUID { get; set; }
        public string? aiCustomer_InternalID { get; set; }
        public string? aiCustomer_CategoryCode { get; set; }
        public string? aiCustomer_CategoryCodeText { get; set; }
        public string? aiCustomer_LifeCycleStatusCode { get; set; }
        public string? aiCustomer_LifeCycleStatusCodeText { get; set; }
        public string? aiCustomer_ABCClassificationCode { get; set; }
        public string? aiCustomer_ABCClassificationCodeText { get; set; }
        public string? aiCustomer_IndustrialSectorCode { get; set; }
        public string? aiCustomer_IndustrialSectorCodeText { get; set; }
        public string? aiCustomer_NielsenID { get; set; }
        public string? aiCustomer_NielsenIDText { get; set; }
        public string? aiCustomer_OrderBlockingReasonCode { get; set; }
        public string? aiCustomer_OrderBlockingReasonCodeText { get; set; }
        public string? aiCustomer_FulfilmentBlockingReasonCode { get; set; }
        public string? aiCustomer_FulfilmentBlockingReasonCodeText { get; set; }
        public string? aiCustomer_FormattedPartnerNameCustomer {  get; set; }
        public string? aiCustomer_InvoicingBlockingReasonCode { get; set; }
        public string? aiCustomer_InvoicingBlockingReasonCodeText { get; set; }
        public string? aiCustomer_BusinessPartnerFormattedName { get; set; }
        public string? aiCustomer_SortingFormattedName { get; set; }
        public string? aiCustomer_ContactAllowedCode { get; set; }
        public string? aiCustomer_ContactAllowedCodeText { get; set; }
        public string? aiCustomer_LegalCompetenceIndicator { get; set; }
        public string? aiCustomer_CompanyLegalFormCode { get; set; }
        public string? aiCustomer_CompanyLegalFormCodeText { get; set; }
        public string? aiCustomer_OrganisationFirstLineName { get; set; }
        public string? aiCustomer_OrganisationSecondLineName { get; set; }
        public string? aiCustomer_PersonFormOfAddressCode { get; set; }
        public string? aiCustomer_PersonFormOfAddressCodeText { get; set; }
        public string? aiCustomer_PersonAcademicTitleCode { get; set; }
        public string? aiCustomer_PersonAcademicTitleCodeText { get; set; }
        public string? aiCustomer_PersonGivenName { get; set; }
        public string? aiCustomer_PersonMiddleName { get; set; }
        public string? aiCustomer_PersonFamilyName { get; set; }
        public string? aiCustomer_PersonBirthName { get; set; }
        public string? aiCustomer_PersonNickName { get; set; }
        public string? aiCustomer_PersonGenderCode { get; set; }
        public string? aiCustomer_PersonGenderCodeText { get; set; }
        public string? aiCustomer_PersonBirthDate { get; set; }
        public string? aiCustomer_PersonProfessionCode { get; set; }
        public string? aiCustomer_PersonProfessionCodeText { get; set; }
        public string? aiCustomer_PersonCommunicationLanguageCode { get; set; }
        public string? aiCustomer_PersonCommunicationLanguageCodeText { get; set; }
        public DateTime? aiCustomer_CreationDateTime { get; set; }
        public DateTime? aiCustomer_LastChangeDateTime { get; set; }
        public string? aiAddressUsage_ObjectID { get; set; }
        public string? aiAddressUsage_ParentObjectID { get; set; }
        public string? aiAddressUsage_AddressUsageCode { get; set; }
        public string? aiAddressUsage_AddressUsageCodeText { get; set; }
        public string? aiPostalAddress_ObjectID { get; set; }
        public string? aiPostalAddress_ParentObjectID { get; set; }
        public string? aiPostalAddress_CountryCode { get; set; }
        public string? aiPostalAddress_CountryCodeText { get; set; }
        public string? aiPostalAddress_CareOfName { get; set; }
        public string? aiPostalAddress_StreetPostalCode { get; set; }
        public string? aiPostalAddress_StreetPrefixName { get; set; }
        public string? aiPostalAddress_StreetName { get; set; }
        public string? aiPostalAddress_StreetSuffixName { get; set; }
		public string? aiPostalAddress_AdditionalStreetSuffixName { get; set; }
        public string? aiPostalAddress_HouseID { get; set; }
        public string? aiPostalAddress_CityName { get; set; }
        public string? aiPostalAddress_DifferentCityName { get; set; }
        public string? aiPostalAddress_RegionCode { get; set; }
        public string? aiPostalAddress_RegionCodeText { get; set; }
        public string? aiPostalAddress_CountyName { get; set; }
        public string? aiPostalAddress_DistrictName { get; set; }
        public string? aiPostalAddress_TaxJurisdictionCode { get; set; }
        public string? aiPostalAddress_TaxJurisdictionCodeText { get; set; }
        public string? aiPostalAddress_TimeZoneCode { get; set; }
        public string? aiPostalAddress_TimeZoneCodeText { get; set; }
        public string? aiPostalAddress_CompanyPostalCode { get; set; }
        public string? aiPostalAddress_POBoxID { get; set; }
        public string? aiPostalAddress_POBoxPostalCode { get; set; }
        public string? aiPostalAddress_POBoxDeviatingCountryCode { get; set; }
        public string? aiPostalAddress_POBoxDeviatingCountryCodeText { get; set; }
        public string? aiPostalAddress_POBoxDeviatingRegionCode { get; set; }
        public string? aiPostalAddress_POBoxDeviatingRegionCodeText { get; set; }
        public string? aiPostalAddress_POBoxDeviatingCityName { get; set; }
        public string? aiConventionalPhone_ObjectID { get; set; }
        public string? aiConventionalPhone_ParentObjectID { get; set; }
        public string? aiConventionalPhone_FormattedNumberDescription { get; set; }
        public string? aiConventionalPhone_NormalisedNumberDescription { get; set; }
        public string? aiMobilePhone_ObjectID { get; set; }
        public string? aiMobilePhone_ParentObjectID { get; set; }
        public string? aiMobilePhone_FormattedNumberDescription { get; set; }
        public string? aiMobilePhone_NormalisedNumberDescription { get; set; }
        public string? aiFacsimile_ObjectID { get; set; }
        public string? aiFacsimile_ParentObjectID { get; set; }
        public string? aiFacsimile_FormattedNumberDescription { get; set; }
        public string? aiFacsimile_NormalisedNumberDescription { get; set; }
        public string? aiEmail_ObjectID { get; set; }
        public string? aiEmail_ParentObjectID { get; set; }
        public string? aiEmail_NormalisedURI { get; set; }
        public string? aiEmail_URI { get; set; }
        //AS = Address SnapShot
        public string? AS_StreetName {  get; set; }
        public string? AS_StreetSuffixName {  get; set; }
        public string? AS_ADSStreetSuffixName { get; set; }
        public string? AS_PostalCode {  get; set; }
        //tn = Tax Number
        public string? tn_ObjectID { get; set; }
        public string? tn_ParentObjectID { get; set; }
        public string? tn_CountryCode { get; set; }
        public string? tn_CountryCodeText { get; set; }
        public string? tn_TaxNumberTypeCode { get; set; }
        public string? tn_TaxNumberTypeCodeText { get; set; }
        public string? tn_TaxNumberID { get; set; }
        //bd = Bank Details
        public string? bd_ObjectID { get; set; }
        public string? bd_ParentObjectID { get; set; }
        public string? bd_ID { get; set; }
        public string? bd_BankInternalID { get; set; }
        public string? bd_BankAccountID { get; set; }
        public string? bd_BankAccountIDCheckDigitValue { get; set; }
        public string? bd_BankAccountTypeCode { get; set; }
        public string? bd_BankAccountTypeCodeText { get; set; }
        public string? bd_BankAccountHolderName { get; set; }
        public string? bd_BankAccountStandardID { get; set; }
        public DateTime? bd_StartDate { get; set; }
        public DateTime? bd_EndDate { get; set; }
        public string? bd_BankDirectoryEntryUUID { get; set; }
        public string? bd_BankGroupCode { get; set; }
        public string? bd_BankGroupCodeText { get; set; }
        public string? bd_BankFormattedName { get; set; }
        public string? bd_BankStandardID { get; set; }
        public string? bd_BankCityName { get; set; }
        public string? bd_BankCountryCode { get; set; }
        public string? bd_BankCountryCodeText { get; set; }
        public string? bdBankIden_ObjectID { get; set; }
        public string? bdBankIden_BankRoutingID { get; set; }
        public string? bdBankIden_BankRoutingIDTypeCode { get; set; }
        public string? bdBankIden_BankRoutingIDTypeCodeText { get; set; }
        //sa = sales arrangement
        public string? sa_ObjectID { get; set; }
        public string? sa_CashDiscountTermsCode { get; set; }
        public string? sa_CashDiscountTermsCodeText { get; set; }
        public string? common_ObjectID { get; set; }
        public string? common_ParentObjectID { get; set; }
        public string? common_VerbalCommunicationLanguageCode { get; set; }
        public string? common_VerbalCommunicationLanguageCodeText { get; set; }
        public string? common_ContactAllowedCode { get; set; }
        public string? common_ContactAllowedCodeText { get; set; }
        public string? common_BusinessPartnerFormattedName { get; set; }
        public string? common_SortingFormattedName { get; set; }
        public string? common_BusinessPartnerName { get; set; }
        public string? common_LegalCompetenceIndicator { get; set; }
        public string? common_ScriptCode { get; set; }
        public string? common_ScriptCodeText { get; set; }
        public string? common_FormOfAddressCode { get; set; }
        public string? common_FormOfAddressCodeText { get; set; }
        public string? common_NickName { get; set; }
        public string? common_NameFormatCountryCode { get; set; }
        public string? common_NameFormatCountryCodeText { get; set; }
        public string? common_MiddleName { get; set; }
        public string? common_GivenName { get; set; }
        public string? common_FamilyName { get; set; }
        public string? common_BirthName { get; set; }
        public string? common_AcademicTitleCode { get; set; }
        public string? common_AcademicTitleCodeText { get; set; }
        public DateTime? common_BirthDate { get; set; }
        public string? common_GenderCode { get; set; }
        public string? common_GenderCodeText { get; set; }
        public string? common_CompanyLegalFormCode { get; set; }
        public string? common_CompanyLegalFormCodeText { get; set; }
        public string? common_SecondLineName { get; set; }
        public string? common_FirstLineName { get; set; }
		
		
		// processDateTime
		// TimeStamp when the data have been processed 
		// Moving this data from rawTable to processedTable
		// the corresponding table
		// used to chec whether it have changed
		// Default value is DateTime.MinValue // 01-01-0001 00:00:00
		//
		
		// Never null when processed through the app
		// Will be changed on Ingestion // Processing Function
		
		public DateTime? processDateTime { get; set; }
		
		
		// localLastChange
		// Timestamp that signify when the data fetched from SAP
		// Used to check versioning on this table [raw Table] and processed Table
		// Default value is DateTime.Now  // ??.Now
		// On Add it Will automatically update
		// On update it will be updated on 
		public DateTime? localLastChange { get; set; }
		
		
    }
	
	// CustMaster Processed
	// Class P_Customer is Processed Customer data
	// Living in P_CustomerInfo
	public class P_Customer { 
		// [Column(TypeName = "varchar(5)")]
		
		[Key]
		[Column(TypeName = "int")]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int ID { get; set; }
		
		
		// FK -> to the Raw CustMaster Table
		// SHould be unchanged but can still be inserted
		//[Required]
		//[Column(TypeName = "int")]
		//public int RawID { get; set; }
		
		[Required]
		[Column(TypeName = "varchar(32)")]
		public string CompanyCode { get; set; }
		
		[Column(TypeName = "varchar(128)")]
		public string? CompanyName { get; set; }
		
		[Column(TypeName = "varchar(64)")]
		public string? NPWP { get; set; }
		
		[Column(TypeName = "int")]
		public int? FgActive { get; set; }
		
		[Column(TypeName = "varchar(256)")]
		public string? Address { get; set; }
		[Column(TypeName = "varchar(256)")]
		public string? Address2 { get; set; }
		[Column(TypeName = "varchar(256)")]
		public string? Address3 { get; set; }
		
		[Column(TypeName = "varchar(32)")]
		public string? PhoneNumber1 { get; set; }
		
		[Column(TypeName = "varchar(32)")]
		public string? PhoneNumber2 { get; set; }
		
		[Column(TypeName = "varchar(128)")]
		public string? Email { get; set; }
		
		[Column(TypeName = "varchar(16)")]
		public string? DiscountTerm { get; set; }		
		
		[Column(TypeName = "varchar(32)")]
		public string? DiscountText { get; set; }

        [Column(TypeName = "varchar(128)")]
        public string? BankCode { get; set; }
        [Column(TypeName = "varchar(128)")]
        public string? BankName { get; set; }


        [Column(TypeName = "varchar(1)")]
        public string? isOverwritable { get; set; }
        // Behaviour : null, y ->  can be overwritten on sync       :: [if null -> will changed to y on next fetch]
        //             n       ->  can not be overwritten on sync   

        public DateTime? CreationDate { get; set; }
		public DateTime? DateModified { get; set; }
		
		public DateTime? processDateTime { get; set; }
		
	}

    public class P_DeliveryNote
    {
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; } // Primary Key

        [Required]
        [StringLength(8)]
        public string DeliverNoteID { get; set; } // Required with max length 8
        public DateTime? CreationDateTime {  get; set; }

        [Column(TypeName = "nvarchar(128)")]
        public string BillToName { get; set; } 
        public string? BillToAddress_FirstLine { get; set; } // NVARCHAR(MAX)

        public string? BillToAddress_SecondLine { get; set; } // NVARCHAR(MAX)

        public string? BillToAddress_ThirdLine { get; set; } // NVARCHAR(MAX)

        [Column(TypeName = "nvarchar(128)")]
        public string ShipToName { get; set; } 
        public string? ShipToAddress_FirstLine { get; set; } // NVARCHAR(MAX)

        public string? ShipToAddress_SecondLine { get; set; } // NVARCHAR(MAX)

        public string? ShipToAddress_ThirdLine { get; set; } // NVARCHAR(MAX)

        [StringLength(32)]
        public string? PickupOrderNo { get; set; } // Max length 8

        [StringLength(32)]
        public string? PurchaseOrderNo { get; set; } // Max length 8

        public DateTime? ShippingPeriod { get; set; } // Nullable datetime

        public DateTime? ArrivalPeriod { get; set; } // Nullable datetime

        [StringLength(128)]
        public string? Angkutan { get; set; } // Max length 128

        [StringLength(64)]
        public string? KendaraanNo { get; set; } // Max length 15

        [StringLength(128)]
        public string? ContainerNo { get; set; } // Max length 15

        [StringLength(128)]
        public string? SealNo { get; set; } // Max length 15

        [Column(TypeName = "int")]
        public int? fgPrint { get; set; }

        public string? PengemudiName {  get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime? CurrTime { get; set; } // Default GETDATE()
    }

    public class P_DeliveryNoteItem
    {
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(8)")]
        public string? LineItemID { get; set; }

        [Column(TypeName = "nvarchar(8)")]
        public string? DeliveryNoteID { get; set; }

        [Column(TypeName = "nvarchar(128)")]
        public string? Description { get; set; }

        [Column(TypeName = "nvarchar(32)")]
        public string? IdentifiedStockID { get; set; }

        [Column(TypeName = "decimal(18,8)")]
        public decimal QuantitySak { get; set; }

        [Column(TypeName = "decimal(18,8)")]
        public decimal QuantityKg { get; set; }

        [Column(TypeName = "nvarchar(MAX)")]
        public string? ItemNote { get; set; }
    }

    public class CustInvoice
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public string? ObjectID { get; set; }
        public DateTime? Date { get; set; }
        public string? InvID { get; set; }
        public string? ReferenceBusinessTransactionDocumentID { get; set; }
        public string? ProcessingTypeCode { get; set; }
        public string? ProcessingTypeCodeText { get; set; }
        public string? TypeCode { get; set; }
        public string? TypeCodeText { get; set; }
        public string? CancellationDocumentIndicator { get; set; }
        public DateTime? DeviatingPostingDate { get; set; }
        public DateTime? CreationDateTime { get; set; }
        public string? ConsistencyStatusCode { get; set; }
        public string? ConsistencyStatusCodeText { get; set; }
        public string? ReleaseStatusCode { get; set; }
        public string? ReleaseStatusCodeText { get; set; }
        public string? ApprovalStatusCode { get; set; }
        public string? ApprovalStatusCodeText { get; set; }
        public decimal? TotalGrossAmount { get; set; }
        public string? TotalGrossAmountCurrencyCode { get; set; }
        public string? TotalGrossAmountCurrencyCodeText { get; set; }
        public decimal? TotalNetAmount { get; set; }
        public string? TotalNetAmountCurrencyCode { get; set; }
        public string? TotalNetAmountCurrencyCodeText { get; set; }
        public decimal? TotalTaxAmount { get; set; }
        public string? TotalTaxAmountCurrencyCode { get; set; }
        public string? TotalTaxAmountCurrencyCodeText { get; set; }
        public string? TextExistsIndicator { get; set; }
        public string? UUID { get; set; }
        public string? LegalID { get; set; }
        public string? AccountsReceivableDueItemTypeCode { get; set; }
        public string? AccountsReceivableDueItemTypeCodeText { get; set; }
        public DateTime? LastChangeDateTime { get; set; }
        public string? TransferLocationName { get; set; }
        public string? ClassificationCode { get; set; }
        public string? ClassificationCodeText { get; set; }
        public string? CurrencyCode { get; set; }
        public string? CurrencyCodeText { get; set; }
        //pc = Payment Control 
        public string? pc_ObjectID {  get; set; }
        public string? pc_ParentObjectID {  get; set; }
        public string? pc_PaymentReferenceID {  get; set; }
        public string? pc_PaymentReferenceTypeCode {  get; set; }
        public string? pc_PaymentReferenceTypeCodeText {  get; set; }
        public string? pc_PaymentFormCode {  get; set; }
        public string? pc_PaymentFormCodeText {  get; set; }
        //bp = Buyer Party
        public string? bp_ObjectID { get; set; }
        public string? bp_ParentObjectID { get; set; }
        public string? bp_PartyID { get; set; }
        public string? bp_FormattedName { get; set; }
        public string? bp_FormattedPostalAddressDescription { get; set; }
        //ip = Involved Party
        public string? ip_ObjectID { get; set; }
        public string? ip_ParentObjectID { get; set; }
        public string? ip_PartyID { get; set; }
        public string? ip_PartyTypeCode { get; set; }
        public string? ip_PartyTypeCodeText { get; set; }
        public string? ip_RoleCode { get; set; }
        public string? ip_RoleCodeText { get; set; }
        public string? ip_FormattedName { get; set; }
        public string? ip_FormattedPostalAddressDescription { get; set; }
        public string? ip2_ObjectID { get; set; }
        public string? ip2_ParentObjectID { get; set; }
        public string? ip2_PartyID { get; set; }
        public string? ip2_PartyTypeCode { get; set; }
        public string? ip2_PartyTypeCodeText { get; set; }
        public string? ip2_RoleCode { get; set; }
        public string? ip2_RoleCodeText { get; set; }
        public string? ip2_FormattedName { get; set; }
        public string? ip2_FormattedPostalAddressDescription { get; set; }
        public string? ip3_ObjectID { get; set; }
        public string? ip3_ParentObjectID { get; set; }
        public string? ip3_PartyID { get; set; }
        public string? ip3_PartyTypeCode { get; set; }
        public string? ip3_PartyTypeCodeText { get; set; }
        public string? ip3_RoleCode { get; set; }
        public string? ip3_RoleCodeText { get; set; }
        public string? ip3_FormattedName { get; set; }
        public string? ip3_FormattedPostalAddressDescription { get; set; }
        public string? ip4_ObjectID { get; set; }
        public string? ip4_ParentObjectID { get; set; }
        public string? ip4_PartyID { get; set; }
        public string? ip4_PartyTypeCode { get; set; }
        public string? ip4_PartyTypeCodeText { get; set; }
        public string? ip4_RoleCode { get; set; }
        public string? ip4_RoleCodeText { get; set; }
        public string? ip4_FormattedName { get; set; }
        public string? ip4_FormattedPostalAddressDescription { get; set; }
        //cdt = Cash Discount Term
        public string? cdt_ObjectID { get; set; }
        public string? cdt_ParentObjectID { get; set; }
        public string? cdt_PaymentTermsCode { get; set; }
        public string? cdt_PaymentTermsCodeText { get; set; }
        public DateTime? cdt_FullPaymentEndDate { get; set; }
        public DateTime? cdt_PaymentBaselineDate { get; set; }
        //patc = Price and Tax Calculation
        public string? patc_ObjectID { get; set; }
        public string? patc_ParentObjectID { get; set; }
        public string? patc_CurrencyCode { get; set; }
        public string? patc_CurrencyCodeText { get; set; }
        public string? patc_PricingProcedureCode { get; set; }
        public string? patc_PricingProcedureCodeText { get; set; }
        //bfp = Bill from Party
        public string? bfp_ObjectID { get; set; }
        public string? bfp_ParentObjectID { get; set; }
        public string? bfp_PartyTypeCode { get; set; }
        public string? bfp_PartyTypeCodeText { get; set; }
        public string? bfp_PartyID { get; set; }
        public string? bfp_PartyUUID { get; set; }
        public string? bfp_RoleCategoryCode { get; set; }
        public string? bfp_RoleCategoryCodeText { get; set; }
        public string? bfp_RoleCode { get; set; }
        public string? bfp_RoleCodeText { get; set; }
        public string? bfp_AddressHostTypeCode { get; set; }
        public string? bfp_AddressHostTypeCodeText { get; set; }
        public string? bfp_AddressHostUUID { get; set; }
        //btp = Bill to Party
        public string? btp_ObjectID { get; set; }
        public string? btp_ParentObjectID { get; set; }
        public string? btp_PartyUUID { get; set; }
        public string? btp_RoleCategoryCode { get; set; }
        public string? btp_RoleCategoryCodeText { get; set; }
        public string? btp_RoleCode { get; set; }
        public string? btp_RoleCodeText { get; set; }
        public string? btp_PartyTypeCode { get; set; }
        public string? btp_PartyTypeCodeText { get; set; }
        public string? btp_PartyID { get; set; }
        public string? btp_AddressHostUUID { get; set; }
        public string? btp_AddressHostTypeCode { get; set; }
        public string? btp_AddressHostTypeCodeText { get; set; }
        //OCIR = OriginCustomerInvoiceReference
        public string? ocir_ObjectID { get; set; }
        public string? ocir_ParentObjectID { get; set; }
        public string? ocir_BTDRRoleCode { get; set; }
        public string? ocir_BTDRRoleCodeText { get; set; }
        public string? ocir_ID { get; set; }
        public string? ocir_ItemID { get; set; }
        public string? ocir_ItemTypeCode { get; set; }
        public string? ocir_ItemTypeCodeText { get; set; }
        public string? ocir_TypeCode { get; set; }
        public string? ocir_TypeCodeText { get; set; }
        public string? ocir_ItemUUID { get; set; }
        public string? ocir_UUID { get; set; }
        public string? ocir_ID1 { get; set; }
        //TRUP = Tax Reporting Unit Party
        public string? trup_ObjectID { get; set; }
        public string? trup_ParentObjectID { get; set; }
        public string? trup_PartyTypeCode { get; set; }
        public string? trup_PartyTypeCodeText { get; set; }
        public string? trup_PartyID { get; set; }
        public string? trup_PartyUUID { get; set; }
        public string? trup_RoleCategoryCode { get; set; }
        public string? trup_RoleCategoryCodeText { get; set; }
        public string? trup_RoleCode { get; set; }
        public string? trup_RoleCodeText { get; set; }
        public string? trup_AddressHostTypeCode { get; set; }
        public string? trup_AddressHostTypeCodeText { get; set; }
        public string? trup_AddressHostUUID { get; set; }
        //Text Collection
        public string? text_ObjectID { get; set; }
        public string? text_ParentObjectID { get; set; }
        public string? text_Content { get; set; }
        public string? text_TypeCode { get; set; }
        public string? text_TypeCodeText { get; set; }
		
		// Exchange Rate
		[Column(TypeName = "decimal(32,25)")]
		public decimal? exchangeRate { get; set; }
		public DateTime? exchangeDate { get; set; }
		
    }

    [Table("tbOutwardBank")]
    public class OutwardBank
    {
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [StringLength(128)]
        public string OutwardTransferID { get; set; }

        public DateTime? PostingDate { get; set; }

        [StringLength(256)]
        public string? Payee { get; set; }

        [StringLength(256)]
        public string? PayeeBankAccountID { get; set; }

        [StringLength(256)]
        public string? PayerBankAccountNumber { get; set; }
        [StringLength(256)]
        public string? LifeCycleStatusText {  get; set; }
        public DateTime? LastChangeDateTime {  get; set; }
        public DateTime? PrintDate {  get; set; }
    }

    [Table("tbOutwardBankItem")]
    public class OutwardBankItem
    {
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [MaxLength(128)]
        public string? ObjectID { get; set; }

        [MaxLength(64)]
        public string OutwardTransferID { get; set; }

        public DateTime? PostingDate { get; set; }

        [MaxLength(64)]
        public string? CostCenterNumber { get; set; }

        [MaxLength(64)]
        public string? GLAccountNumber { get; set; }

        [MaxLength(128)]
        public string? GLAccountDescription {  get; set; }

        [MaxLength(64)]
        public string? PRNumber { get; set; }

        [Column(TypeName = "datetime2(7)")]
        public DateTime? PRDate { get; set; }

        [MaxLength(64)]
        public string? SCNumber { get; set; }

        [Column(TypeName = "datetime2(7)")]
        public DateTime? SCDate { get; set; }

        [MaxLength(64)]
        public string? PONumber { get; set; }

        [Column(TypeName = "datetime2(7)")]
        public DateTime? PODate { get; set; }

        [Column(TypeName = "nvarchar(MAX)")]
        public string? RPONumber { get; set; }

        [Column(TypeName = "nvarchar(MAX)")]
        public string? RPODate { get; set; }

        [MaxLength(64)]
        public string? SINumber { get; set; }

        [Column(TypeName = "datetime2(7)")]
        public DateTime? SIDate { get; set; }

        [MaxLength(64)]
        public string? DocNumber { get; set; }

        [Column(TypeName = "datetime2(7)")]
        public DateTime? DocDate { get; set; }

        [MaxLength(256)]
        public string? DocType { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Amount { get; set; }

        [MaxLength(256)]
        public string? Description { get; set; }

        [MaxLength(256)]
        public string? JsonData { get; set; }
    }

    // A de-normalized
    // Only FK to raw Table
    // Dont update on changes 
    public class P_CustInvoice {
		
		[Key]
		[Column(TypeName = "int")]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int ID { get; set; }
		
		//[Required]
		//[Column(TypeName = "int")]
		//public int RawID { get; set; }
		
		[Column(TypeName = "varchar(8)")]
		public string? InvoiceID { get; set; }
		
		
		// Internal ID
		[Column(TypeName = "varchar(128)")]
		public string? CustomerID { get; set; }
		
		public DateTime? InvoiceDate { get; set; } 
		public DateTime? DueDate { get; set; }
		// Calculated using Stored Procedure
		public DateTime? DueDateCalc { get; set; }
		
		[Column(TypeName = "varchar(128)")]
		public string? CustomerName { get; set; }
        [Column(TypeName = "varchar(8)")]
        public string? SalesOrderID { get; set; }
		
		[Column(TypeName = "varchar(256)")]
		public string? CustomerAddress { get; set; }
		
		[Column(TypeName = "varchar(32)")]
		public string? CurrencyCode { get; set; }
		
		[Column(TypeName = "varchar(128)")]
		public string? NPWP { get; set; }
				
		[Column(TypeName = "varchar(8)")]
		public string? TermCode { get; set; }
		
		[Column(TypeName = "varchar(200)")]
		public string? TermName { get; set; }
		

        [Column(TypeName = "varchar(128)")]
        public string? TaxCode { get; set; }
		
		[Column(TypeName = "varchar(512)")]
		public string? Remit { get; set; }
		
		[Column(TypeName = "decimal(21,4)")]
		public decimal? TotalNetAmount { get; set; }
		
		[Column(TypeName = "decimal(21,4)")]
		public decimal? TotalTaxAmount { get; set; }
		
		[Column(TypeName = "decimal(21,4)")]
		public decimal? TotalGrossAmount { get; set; }
		
		// Counter on How Many Print Operation have been done
		[Column(TypeName = "int")]
		public int? fgPrint { get; set; }  
		
		[Column(TypeName = "varchar(512)")]
		public string? Note {get; set;}
		
		[Column(TypeName = "varchar(MAX)")]
		public string? ItemNote {get; set;}

  //      [Column(TypeName = "varchar(512)")]
		//public string? PLFinalDest { get; set; }
		//[Column(TypeName = "varchar(512)")]
		//public string? PLFinalDestAdress { get; set; }
		//[Column(TypeName = "varchar(512)")]
		//public string? PLTKIng { get; set; }  // ??? What does PL TKING mean 
		[Column(TypeName = "varchar(512)")]
		public string? cancellationIndicator { get; set; }
		//// Status Released or Not
		
        [Column(TypeName = "varchar(32)")]
		public string? StatusCode { get; set; }
		[Column(TypeName = "varchar(32)")]
        public string? Status { get; set; }
        // Signature
        [Column(TypeName = "varchar(128)")]
        public string? Signature { get; set; }
        // Exchange Rate
        [Column(TypeName = "decimal(32,25)")]
		public decimal? exchangeRate { get; set; }
		public DateTime? exchangeDate { get; set; }
		
		public DateTime? processDateTime { get; set; } // When the data ingested from raw table

        public DateTime? InvoicePrintDate { get; set; }
        // This One is MetaData
        public DateTime? SAPLastChangeDateTime { get; set; }    // Last update by sap
        public DateTime? LocalLastChangeDateTime { get; set; }   // Last update by our system


    }

    public class CustInvoiceItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        //Item
        public int? ID { get; set; }
        public string? Item_InvID { get; set; }
        public string? Item_ObjectID { get; set; }
        public string? Item_ParentObjectID { get; set; }
        public string? Item_ID { get; set; }
        public string? Item_ProcessingTypeCode { get; set; }
        public string? Item_ProcessingTypeCodeText { get; set; }
        public string? Item_ProductID { get; set; }
        public string? Item_ProductTypeCode { get; set; }
        public string? Item_ProductTypeCodeText { get; set; }
        public string? Item_CashDiscountDeductibleIndicator { get; set; }
        public string? Item_Description { get; set; }
        public decimal? Item_Quantity { get; set; }
        public string? Item_QuantityUnitCode { get; set; }
        public string? Item_QuantityUnitCodeText { get; set; }
        public decimal? Item_GrossAmount { get; set; }
        public string? Item_GrossAmountCurrencyCode { get; set; }
        public string? Item_GrossAmountCurrencyCodeText { get; set; }
        public decimal? Item_NetAmount { get; set; }
        public string? Item_NetAmountCurrencyCode { get; set; }
        public string? Item_NetAmountCurrencyCodeText { get; set; }
        public decimal? Item_TaxAmount { get; set; }
        public string? Item_TaxAmountCurrencyCode { get; set; }
        public string? Item_TaxAmountCurrencyCodeText { get; set; }
        public DateTime? Item_ProvisionStartDate { get; set; }
        public DateTime? Item_ProvisionDate { get; set; }
        public string? Item_SalesOrganisationID { get; set; }
        public string? Item_DistributionChannelCode { get; set; }
        public string? Item_DistributionChannelCodeText { get; set; }
        public string? Item_SalesOrganisationUUID { get; set; }
        public string? Item_PartyID { get; set; }
        public string? Item_PartyUUID { get; set; }
        public string? Item_RoleCategoryCode { get; set; }
        public string? Item_RoleCategoryCodeText { get; set; }
        public string? Item_RoleCode { get; set; }
        public string? Item_RoleCodeText { get; set; }
        public string? Item_PartyID1 { get; set; }
        public string? Item_PartyUUID1 { get; set; }
        public string? Item_RoleCategoryCode1 { get; set; }
        public string? Item_RoleCategoryCode1Text { get; set; }
        public string? Item_RoleCode1 { get; set; }
        public string? Item_RoleCode1Text { get; set; }
        //PATC = Price and Tax Calculation
        public string? ItemPATC_ObjectID { get; set; }
        public string? ItemPATC_ParentObjectID { get; set; }
        public string? ItemPATC_CountryCode { get; set; }
        public string? ItemPATC_CountryCodeText { get; set; }
        public string? ItemPATC_TaxJurisdictionCode { get; set; }
        public string? ItemPATC_TaxJurisdictionCodeText { get; set; }
        public DateTime? ItemPATC_RegisterDateTime { get; set; }
        public string? ItemPATC_TaxationCharacteristicsCode { get; set; }
        public string? ItemPATC_TaxationCharacteristicsCodeText { get; set; }
        public string? ItemPATC_WTaxationCharacteristicsCode { get; set; }
        public string? ItemPATC_WTaxationCharacteristicsCodeText { get; set; }        
		public string? ItemTAX_ObjectID { get; set; }
        public string? ItemTAX_ParentObjectID { get; set; }
        public string? ItemTAX_TypeCode { get; set; }
        public string? ItemTAX_TypeCodeText { get; set; }
        public string? ItemTAX_RateTypeCode { get; set; }
        public string? ItemTAX_RateTypeCodeText { get; set; }
        //MP = Main Price
        public string? ItemMP_ObjectID { get; set; }
        public string? ItemMP_ParentObjectID { get; set; }
        public decimal? ItemMP_CalculatedAmount { get; set; }
        public decimal? ItemMP_Amount { get; set; }
        public string? ItemMP_currencyCode1 { get; set; }
        public string? ItemMP_currencyCode1Text { get; set; }
        public decimal? ItemMP_Quantity { get; set; }
        public string? ItemMP_unitCode { get; set; }
        public string? ItemMP_unitCodeText { get; set; }
        public string? ItemMP_Description { get; set; }
        public string? ItemMP_EffectiveIndicator { get; set; }
        public string? ItemMP_InactivityReasonCode { get; set; }
        public string? ItemMP_InactivityReasonCodeText { get; set; }
        public string? ItemMP_ManuallyChangedIndicator { get; set; }
        public decimal? ItemMP_BaseDecimalValue { get; set; }
        public string? ItemMP_BaseMeasureUnitCode { get; set; }
        public string? ItemMP_BaseMeasureUnitCodeText { get; set; }
        public string? ItemMP_CurrencyCode { get; set; }
        public string? ItemMP_CurrencyCodeText { get; set; }
        public decimal? ItemMP_DecimalValue { get; set; }
        public string? ItemMP_TypeCode { get; set; }
        public string? ItemMP_TypeCodeText { get; set; }
        //BTDR = Business Transaction Document Reference
        public string? ItemBTDR_ObjectID { get; set; }
        public string? ItemBTDR_ParentObjectID { get; set; }
        public string? ItemBTDR_RelationshipRoleCode { get; set; }
        public string? ItemBTDR_RelationshipRoleCodeText { get; set; }
        public string? ItemBTDR_ID { get; set; }
		public string? ItemBTDR_DeliveryNoteID { get; set; }
		public string? ItemBTDR_SalesOrderID { get; set; }
        public string? ItemBTDR_ItemID { get; set; }
        public string? ItemBTDR_ItemTypeCode { get; set; }
        public string? ItemBTDR_ItemTypeCodeText { get; set; }
        public string? ItemBTDR_TypeCode { get; set; }
        public string? ItemBTDR_TypeCodeText { get; set; }
        //p = Party
        public string? ItemP1_ObjectID { get; set; }
        public string? ItemP1_ParentObjectID { get; set; }
        public string? ItemP1_PartyID { get; set; }
        public string? ItemP1_PartyUUID { get; set; }
        public string? ItemP1_RoleCategoryCode { get; set; }
        public string? ItemP1_RoleCategoryCodeText { get; set; }
        public string? ItemP1_RoleCode { get; set; }
        public string? ItemP1_RoleCodeText { get; set; }
        public string? ItemP2_ObjectID { get; set; }
        public string? ItemP2_ParentObjectID { get; set; }
        public string? ItemP2_PartyID { get; set; }
        public string? ItemP2_PartyUUID { get; set; }
        public string? ItemP2_RoleCategoryCode { get; set; }
        public string? ItemP2_RoleCategoryCodeText { get; set; }
        public string? ItemP2_RoleCode { get; set; }
        public string? ItemP2_RoleCodeText { get; set; }
        public string? ItemP3_ObjectID { get; set; }
        public string? ItemP3_ParentObjectID { get; set; }
        public string? ItemP3_PartyID { get; set; }
        public string? ItemP3_PartyUUID { get; set; }
        public string? ItemP3_RoleCategoryCode { get; set; }
        public string? ItemP3_RoleCategoryCodeText { get; set; }
        public string? ItemP3_RoleCode { get; set; }
        public string? ItemP3_RoleCodeText { get; set; }
        public string? ItemP4_ObjectID { get; set; }
        public string? ItemP4_ParentObjectID { get; set; }
        public string? ItemP4_PartyID { get; set; }
        public string? ItemP4_PartyUUID { get; set; }
        public string? ItemP4_RoleCategoryCode { get; set; }
        public string? ItemP4_RoleCategoryCodeText { get; set; }
        public string? ItemP4_RoleCode { get; set; }
        public string? ItemP4_RoleCodeText { get; set; }
        //SUIP = Sales Unit Item Perty
        public string? ItemSUIP_ObjectID { get; set; }
        public string? ItemSUIP_ParentObjectID { get; set; }
        public string? ItemSUIP_PartyID { get; set; }
        public string? ItemSUIP_PartyUUID { get; set; }
        public string? ItemSUIP_RoleCategoryCode { get; set; }
        public string? ItemSUIP_RoleCategoryCodeText { get; set; }
        public string? ItemSUIP_RoleCode { get; set; }
        public string? ItemSUIP_RoleCodeText { get; set; }
		
		// Item Text
        public string? ItemText_ObjectID {  get; set; }
        public string? ItemText_ParentObjectID { get; set; }
        public string? ItemText_Content { get; set; }
        public string? ItemText_LanguageCode { get; set; }
        public string? ItemText_LanguageCodeText { get; set; }
        public string? ItemText_TypeCode { get; set; }
        public string? ItemText_TypeCodeText { get; set; }
        public string? ItemText_AuthorUUID { get; set; }
        public string? ItemText_AuthorName { get; set; }
        public DateTime? ItemText_CreatedOn { get; set; }
        public string? ItemText_CreatedBy { get; set; }
        public DateTime? ItemText_UpdatedOn { get; set; }
        public string? ItemText_LastUpdatedBy { get; set; }
        public string? ItemText_FormattedText { get; set; }
    }

	public class P_CustInvoiceItem {
		
		[Key]
		[Column(TypeName = "int")]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int ID { get; set; }
		
		//[Required]
		//[Column(TypeName = "int")]
		//public int RawID { get; set; } // Reffer to ID in the raw CustInvoiceItem Table
		
		[Column(TypeName = "varchar(8)")]
		public string? InvoiceID { get; set; }
		
        [Column(TypeName = "varchar(8)")]
        public string? ItemID { get; set; }

		[Column(TypeName = "varchar(32)")]
		public string? MaterialID { get; set; }
		
		[Column(TypeName = "varchar(256)")]
		public string? ItemDescription { get; set; }
		
		[Column(TypeName = "decimal(18,8)")]
		public decimal? Quantity { get; set; }
		
		[Column(TypeName = "varchar(16)")]
		public string? QuantityUnitCode { get; set; }
		
		// [Comment("Decimal Type Decimal")]
		[Column(TypeName = "decimal(18,8)")] 
		public decimal? unitPrice { get; set; }
		
		// [Comment("Total price * amount -> from SAP")]
		public decimal? TotalPrice { get; set; } 	
		
        [Column(TypeName = "varchar(8)")]
        public string? DeliveryNoteID { get; set; }
		
		public DateTime? processDateTime { get; set; } // When the data ingested from raw table
		
		
	}



    public class Signature
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? id { get; set; }
        [Column(TypeName = "nvarchar(128)")]
        public string? Name_Signature { get; set; }
        [Column(TypeName = "nvarchar(128)")]
        public string? Signature_Type {  get; set; }
    }

    public class Invoice_Header
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? id { get; set; }
        public string? Phone { get; set; }
        public string? Fax_Number {  get; set; }
        public string? NPWP {  get; set; }
    }

    public class Invoice_Bank
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? id { get; set; }
        public string? Bank_Code {  get; set; }
        public string? Bank_Number {  get; set; }
    }

    public class DeliveryNote
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? ID { get; set; }
        public string? Object_ID { get; set; }
        public string? NoteID { get; set; }
        public string? DataOriginTypeCode { get; set; }
        public string? DataOriginTypeCodeText { get; set; }
        public string? ProcessingTypeCode { get; set; }
        public string? ProcessingTypeCodeText { get; set; }
        public string? CancellationStatusCode { get; set; }
        public string? CancellationStatusCodeText { get; set; }
        public string? ConsistencyStatusCode { get; set; }
        public string? ConsistencyStatusCodeText { get; set; }
        public string? DeliveryProcessingStatusCode { get; set; }
        public string? DeliveryProcessingStatusCodeText { get; set; }
        public string? ReleaseStatusCode { get; set; }
        public string? ReleaseStatusCodeText { get; set; }
        public DateTime? CreationDateTime { get; set; }
        public DateTime? LastChangeDateTime { get; set; }
        public string? TypeCode { get; set; }
        public string? TypeCodeText { get; set; }
        public string? TextExistsIndicator { get; set; }
        public string? UUID { get; set; }
        public string? BusinessTransactionDocumentRelationshipRoleCode { get; set; }
        public string? BusinessTransactionDocumentRelationshipRoleCodeText { get; set; }
        public string? ID5 { get; set; }
        public string? TypeCode2 { get; set; }
        public string? TypeCode2Text { get; set; }
        public string? ID6 { get; set; }
        public string? ClassificationCode { get; set; }
        public string? ClassificationCodeText { get; set; }
        public string? TransferLocationName { get; set; }
        public string? PickupIndicator { get; set; }
        public string? ID7 { get; set; }
        public string? InternalID { get; set; }
        public string? CategoryCode { get; set; }
        public string? CategoryCodeText { get; set; }
        public string? ActsAsOrganisationalCentreIndicator { get; set; }
        public string? CreatedFromOrganisationalCentreIndicator { get; set; }
        public string? LifeCycleStatusCode { get; set; }
        public string? LifeCycleStatusCodeText { get; set; }
        public DateTime? LastChangeDateTime1 { get; set; }
        public DateTime? CreationDateTime1 { get; set; }
        public string? BusinessPartnerName { get; set; }
        public string? ContactAllowedCode { get; set; }
        public string? ContactAllowedCodeText { get; set; }
        public string? BusinessPartnerFormattedName { get; set; }
        public string? SortingFormattedName { get; set; }
        public string? BirthName { get; set; }
        public string? FamilyName { get; set; }
        public string? FormOfAddressCode { get; set; }
        public string? FormOfAddressCodeText { get; set; }
        public string? NickName { get; set; }
        public string? MiddleName { get; set; }
        public string? GivenName { get; set; }
        public string? GenderCode { get; set; }
        public string? GenderCodeText { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? MaritalStatusCode { get; set; }
        public string? MaritalStatusCodeText { get; set; }
        public string? CompanyLegalFormCode { get; set; }
        public string? CompanyLegalFormCodeText { get; set; }
        public string? SecondLineName { get; set; }
        public string? FirstLineName { get; set; }
        public string? ID8 { get; set; }
        public string? WebURI { get; set; }
        //PRP = ProductRecipientParty
        public string? PRP_ObjectID { get; set; }
        public string? PRP_ParentObjectID { get; set; }
        public string? PRP_MainIndicator {  get; set; }
        public string? PRP_RoleCategoryCode {  get; set; }
        public string? PRP_RoleCategoryCodeText {  get; set; }
        public string? PRP_PartyID {  get; set; }
        public string? PRP_Name {  get; set; }
        public string? PRP_LanguageCode {  get; set; }
        public string? PRP_LanguageCodeText { get; set; }
        public string? PRP_UUID {  get; set; }
        //PRPName = ProductRecipientParty
        public string? PRPName_ObjectID {  get; set; }
        public string? PRPName_FormattedName {  get; set; }
        public string? PRPName_LanguageCode { get; set; }
        public string? PRPName_LanguageCodeText { get; set; }
        //FFP = Freight Forwarder Party
        public string? FFP_ObjectID {  get; set; }
        public string? FFP_ParentObjectID { get; set; }
        public string? FFP_MainIndicator { get; set; }
        public string? FFP_Name {  get; set; }
        public string? FFP_LanguageCode { get; set; }
        public string? FFP_LanguageCodeText { get; set; }
        public string? FFP_PartyID { get; set; }
        public string? FFP_RoleCategoryCode {  get; set; }
        public string? FFP_RoleCategoryCodeText { get; set; }
        public string? FFP_UUID {  get; set; }
        public string? FFPName_ObjectID { get; set; }
        public string? FFPName_FormattedName { get; set; }
        public string? FFPName_LanguageCode { get; set; }
        public string? FFPName_LanguageCodeText { get; set; }
        //STL = Ship To Location
        public string? STL_ObjectID {  get; set; }
        public string? STL_ParentObjectID { get; set; }
        public string? STL_PartyID { get; set; }
        public string? STL_LocationID {  get; set; }
        public string? STL_RoleCategoryCode { get; set; }
        public string? STL_RoleCategoryCodeText { get; set; }
        public string? STL_UUID {  get; set; }
        public string? STLAddress_ObjectID {  get; set; }
        public string? STLAddress_FormattedAddress {  get; set; }
        public string? STLPA_ObjectID { get; set; }
        public string? STLPA_AStreetSuffixName {  get; set; }
        public string? STLPA_CityName {  get; set; }
        public string? STLPA_CountryCode {  get; set; }
        public string? STLPA_CountryCodeText {  get; set; }
        public string? STLPA_StreetPrefixName { get; set; }
        public string? STLPA_StreetSuffixName { get; set; }
        public string? STLPA_StreetName { get; set; }
        public string? STLPA_StreetPostalCode { get; set; }
        //VP = Vendor Party
        public string? VP_ObjectID {  get; set; }
        public string? VP_ParentObjectID { get; set; }
        public string? VP_MainIndicator {  get; set; }
        public string? VP_Name {  get; set; }
        public string? VP_LanguageCode { get; set; }
        public string? VP_LanguageCodeText { get; set; }
        public string? VP_PartyID { get; set; }
        public string? VP_UUID {  get; set; }
        public string? VP_RoleCategoryCode { get; set; }
        public string? VP_RoleCategoryCodeText { get; set; }
        public string? VPName_ObjectID {  get; set; }
        public string? VPName_FormattedName {  get; set; }
        public string? VPName_LanguageCode { get; set; }
        public string? VPName_LanguageCodeText { get; set; }
        //SP = Shipping Period
        public string? SP_ObjectID {  get; set; }
        public string? SP_ParentObjectID { get; set; }
        public string? SP_TimeZoneCode {  get; set; }
        public string? SP_TimeZoneCodeText {  get; set; }
        public DateTime? SP_StartDateTime { get; set; }
        public DateTime? SP_EndDateTime {  get; set; }
        public string? SP_timeZoneCode1 {  get; set; }
        public string? SP_timeZoneCode1Text {  get; set; }
        //AP = Arrival Period
        public string? AP_ObjectID {  get; set; }
        public string? AP_ParentObjectID { get; set; }
        public string? AP_TimeZoneCode { get; set; }
        public string? AP_TimeZoneCodeText { get; set; }
        public DateTime? AP_StartDateTime { get; set; }
        public string? AP_timeZoneCode2 {  get; set; }
        public string? AP_timeZoneCode2Text {  get; set; }
        public DateTime? AP_EndDateTime { get; set; }
        //SFL = Ship From Location
        public string? SFL_ObjectID {  get; set; }
        public string? SFL_ParentObjectID { get; set; }
        public string? SFL_PartyID {  get; set; }
        public string? SFL_LocationID {  get; set; }
        public string? SFL_RoleCategoryCode {  get; set; }
        public string? SFL_RoleCategoryCodeText {  get; set; }
        public string? SFLName_ObjectID {  get; set; }
        public string? SFLName_FormattedName {  get; set; }
        public string? SFLName_LanguageCode {  get; set; }
        public string? SFLName_LanguageCodeText {  get; set; }
        //Item (Different Table)
        //BP = Buyer Party 
        public string? BP_ObjectID {  get; set; }
        public string? BP_ParentObjectID { get; set; }
        public string? BP_Name {  get; set; }
        public string? BP_UUID {  get; set; }
        public string? BPPostalAddress_ObjectID {  get; set; }
        public string? BPPostalAddress_AdditionalCityName {  get; set; }
        public string? BPPostalAddress_AdditionalStreetSuffixName {  get; set; }
        public string? BPPostalAddress_AdditionalStreetPrefixName {  get; set; }
        public string? BPPostalAddress_AddressRepresentationCode {  get; set; }
        public string? BPPostalAddress_AddressRepresentationCodeText {  get; set; }
        public string? BPPostalAddress_BuildingID {  get; set; }
        public string? BPPostalAddress_CareofName {  get; set; }
        public string? BPPostalAddress_CityName {  get; set; }
        public string? BPPostalAddress_CompanyPostalCode {  get; set; }
        public string? BPPostalAddress_CountryCode {  get; set; }
        public string? BPPostalAddress_CountryCodeText {  get; set; }
        public string? BPPostalAddress_DistrictName {  get; set; }
        public string? BPPostalAddress_CountyName {  get; set; }
        public string? BPPostalAddress_FloorID {  get; set; }
        public string? BPPostalAddress_HouseID {  get; set; }
        public string? BPPostalAddress_StreetName {  get; set; }
        public string? BPPOstalAddress_StreetPostalCode {  get; set; }
        public string? BPPostalAddress_StreetPrefixName {  get; set; }
        public string? BPPostalAddress_StreetSuffixName { get; set; }
        public string? BPPostalAddress_RegionCode { get; set; }
        public string? BPPostalAddress_RegionCodeText { get; set; }
        public string? BPFormattedAddress_ObjectID { get; set; }
        public string? BPFormattedAddress_FormattedPostalAddressDescription { get; set; }
        //Text For Additional External Comment
        public string? TN_Text_AEC { get; set; }
        //Text For Customer Information
        public string? TN_Text_CI { get; set; }
    }

    public class uomMapping
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? ID { get; set; }
		
		[Required]
        public string? SAP_UOM {  get; set; }
		[Required]
        public string? SAP_Description {  get; set; }
		[Required]
        public string? USER_UOM { get; set; }
		
		[Required]
		[Column(TypeName = "nvarchar(15)")]
		public string? edited_by {get; set;}
		[Required]
		public DateTime? Last_Modified { get; set; }
		
		
    }

    public class DeliveryNoteItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int? Item_ID { get; set; }
        public string? Item_NoteID {  get; set; }
        public string? Item_LineItemID { get; set; }
        public string? Item_ObjectID { get; set; }
        public string? Item_ParentObjectID {  get; set; }
        public string? Item_UUID { get; set; }
        public string? Item_Indicator {  get; set; }
        public string? Item_UnitCode {  get; set; }
        public string? Item_UnitCodeText {  get; set; }
        public string? Item_Quantity { get; set; }
        public string? Item_CancellationStatusCode { get; set; }
        public string? Item_CancellationStatusCodeText { get; set; }
        public string? Item_ConsistencyStatusCode { get; set; }
        public string? Item_ConsistencyStatusCodeText { get; set; }
        public string? Item_IdentifiedStockID { get; set; }
        public DateTime? Item_ExpirationDateTime {  get; set; }
        public string? ItemQuantity_ObjectID {  get; set; }
        public string? ItemQuantity_ParentObjectID { get; set; }
        public string? ItemQuantity_unitCode {  get; set; }
        public string? ItemQuantity_unitCodeText {  get; set; }
        public string? ItemQuantity_Quantity {  get; set; }
        public string? ItemReference_ObjectID {  get; set; }
        public string? ItemReference_ParentObjectID { get; set; }
        public string? ItemReference_DocumentRelationshipRoleCode {  get; set; }
        public string? ItemReference_DocumentRelationshipRoleCodeText {  get; set; }
        public string? ItemReference_ID {  get; set; }
        public string? ItemReference_PoID { get; set; }
        public string? ItemReference_ItemID {  get; set; }
        public string? ItemReference_ItemTypeCode {  get; set; }
        public string? ItemReference_ItemTypeCodeText {  get; set; }
        public string? ItemReference_TypeCode {  get; set; }
        public string? ItemReference_TypeCodeText {  get; set; }
        public string? ItemSP_ObjectID {  get; set; }
        public string? ItemSP_ParentObjectID { get; set; }
        public string? ItemSP_PartyID {  get; set; }
        public string? ItemSP_PartyTypeCode {  get; set; }
        public string? ItemSP_PartyTypeCodeText {  get; set; }
        public string? ItemSP_UUID {  get; set; }
        public string? ItemSPName_ObjectID {  get; set; }
        public string? ItemSPName_FirstLineName {  get; set; }
        public string? ItemSPName_FourthLineName {  get; set; }
        public string? ItemSPName_SecondLineName {  get; set; }
        public string? ItemSPName_ThirdLineName {  get; set; }
        public string? ItemBP_ObjectID {  get; set; }
        public string? ItemBP_ParentObjectID { get; set; }
        public string? ItemBP_PartyID { get; set; }
        public string? ItemBP_PartyTypeCode { get; set; }
        public string? ItemBP_PartyTypeCodeText { get; set; }
        public string? ItemBP_UUID {  get; set; }
        public string? ItemBPName_ObjectID { get; set; }
        public string? ItemBPName_FormattedName {  get; set; }
        public string? ItemBPName_LanguageCode {  get; set; }
        public string? ItemBPName_LanguageCodeText {  get; set; }
        public string? ItemRP_ObjectID {  get; set; }
        public string? ItemRP_ParentObjectID { get; set; }
        public string? ItemRP_PartyID { get; set; }
        public string? ItemRP_PartyTypeCode { get; set; }
        public string? ItemRP_PartyTypeCodeText { get; set; }
        public string? ItemRP_UUID { get; set; }
        public string? ItemRPName_ObjectID { get; set; }
        public string? ItemRPName_FormattedName { get; set; }
        public string? ItemRPName_languageCode { get; set; }
        public string? ItemRPName_languageCodeText { get; set; }
        public string? ItemText_Object_ID {  get; set; }
        public string? ItemText_ParentObjectID { get; set; }
        public string? ItemText_Text { get; set; }
        public string? ItemText_LanguageCode { get; set; }
        public string? ItemText_LanguageCodeText { get; set; }
        public string? ItemText_AuthorUUID { get; set; }
        public string? ItemText_AuthorName { get; set; }
        public DateTime? ItemText_CreatedOn { get; set; }
        public string? ItemText_CreatedBy { get; set; }
        public DateTime? ItemText_UpdatedOn { get; set; }
        public string? ItemText_LastUpdatedBy { get; set; }
    }

    public class DeliveryNoteMaterialDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public string? Material_LineItemID { get; set; }
        public string? Material_NoteID { get; set; }
        public string? Material_ObjectID {  get; set; }
        public string? Material_UUID {  get; set; }
        public string? Material_IdentifiedStockID {  get; set; }
        public string? Material_IdentifiedStockTypeCode {  get; set; }
        public string? Material_IdentifiedStockTypeCodeText { get; set; }
        public string? Material_ProductID { get; set; }
        public string? Material_RequirementSpecificationID { get; set; }
        public string? Material_Description { get; set; }
        public DateTime? Material_ExpirationDateTime { get; set; }
        public string? Material_IdentifiedStockTypeCode1 { get; set; }
        public string? Material_IdentifiedStockTypeCode1Text { get; set; }
        public string? Material_IdentifiedStockPartyID { get; set; }
        public string? MaterialQuantity_ObjectID { get; set; }
        public string? MaterialQuantity_ParentObjectID { get; set; }
        public decimal MaterialQuantity_Quantity { get; set; }

    }

	// User Defined
	// Processed table
	
	
	// company class -> tbCompany
	// Statomer -> Info
	public class Company { 
		[Key]
		[Column(TypeName = "varchar(5)")]
		public string CompanyCode { get; set; }

		[Column(TypeName = "varchar(100)")]
		public string? CompanyName { get; set; }

		[Column(TypeName = "varchar(100)")]
		public string? Address1 { get; set; }
		
		[Column(TypeName = "varchar(100)")]
		public string? Address2 { get; set; }
		
		[Column(TypeName = "varchar(40)")]
		public string? City { get; set; }
	
		[Column(TypeName = "varchar(30)")]
		public string? Country { get; set; }
		
		[Column(TypeName = "varchar(5)")]
		public string? PostCode { get; set; }
		
		[Column(TypeName = "varchar(40)")]
		public string? Phone { get; set; }
		
		[Column(TypeName = "varchar(40)")]
		public string? Fax { get; set; }
		
		[Column(TypeName = "varchar(40)")]
		public string? Email { get; set; }
		
		[Column(TypeName = "varchar(40)")]
		public string? Web { get; set; }
		
		[Column(TypeName = "varchar(25)")]
		public string? NPWP { get; set; }
		
		[Column(TypeName = "varchar(100)")]
		public string? BranchAddress1 { get; set; }
		
		[Column(TypeName = "varchar(100)")]
		public string? BranchAddress2 { get; set; }
		
		[Column(TypeName = "varchar(40)")]
		public string? BranchCity { get; set; }
	
		[Column(TypeName = "varchar(30)")]
		public string? BranchCountry { get; set; }
		
		[Column(TypeName = "varchar(5)")]
		public string? BranchPostCode { get; set; }
		
		[Column(TypeName = "varchar(40)")]
		public string? BranchPhone { get; set; }
		
		[Column(TypeName = "varchar(40)")]
		public string? BranchFax { get; set; }
		
		// Concurency Check and Tracking
		public DateTime DateModified {get; private set;}
		
	}
		
	public class User {
		
		[Key]
		[Column(TypeName = "int")]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		public int IdUser { get; set; } // Internal
		
		[Required]
		[Column(TypeName = "nvarchar(15)")]
		public string UserID { get; set; }

		[Required]
		[Column(TypeName = "nvarchar(50)")]
		public string NameUser { get; set; }
		
		[Required]
		[Column("Department",TypeName = "nvarchar(30)")]
		public string Dept { get; set; }
		
		[Required]
		[Column(TypeName = "nvarchar(10)")]
		public string stLevel { get; set; }
		
		[Required]
		[Column(TypeName = "nvarchar(128)")]
		public string Passwd { get; set; }
		
		[Required]
		[Column(TypeName = "varchar(5)")]
		public string wPlace { get; set; }
		
		[Required]
		[Column(TypeName = "nvarchar(1)")]
		public string FgActive { get; set; }
		
		// Concurency Check and Tracking
		public DateTime DateModified {get; private set;}
				
	}

	public class Bank {
		[Key]
		[Column(TypeName = "varchar(5)")]
		public string BankCode { get; set; }
		
		[Column(TypeName = "varchar(60)")]
		public string?  BankName { get; set; }
		
		[Column(TypeName = "varchar(1)")]
		public string? FgActive { get; set; }
		
		[Required]
		[Column(TypeName = "varchar(30)")]
		public string?  UserID { get; set; } // Creator
		
		public  DateTime? UserDate { get; set; } // Creation DateTime
		
		// Concurency Check and Tracking
		public DateTime DateModified {get; private set;}

	}
	
	public class PayType {
		
		[Key]
		[Column(TypeName = "varchar(5)")]
		public string PayCode { get; set; }
		
		[Column(TypeName = "varchar(50)")]
		public string? PayName { get; set; }
		
		[Column(TypeName = "varchar(5)")]
		public string? CurrCode { get; set; }
		
		[Column(TypeName = "varchar(5)")]
		public string? Bank { get; set; } // --> BankCode(tbBank)
		
		[Column(TypeName = "varchar(20)")]
		public string? NoRekening { get; set; }
		
		[Column(TypeName = "varchar(40)")]
		public string? NamaRekening { get; set; }
		
		[Column(TypeName = "varchar(50)")]
		public string? BankBranch { get; set; }
		
		[Column(TypeName = "varchar(150)")]
		public string? BankAddr { get; set; }

        [Column(TypeName = "varchar(1024)")]
        public string? BankAddr2 { get; set; }

        [Column(TypeName = "varchar(40)")]
		public string? FgNotes { get; set; }
		
		[Column(TypeName = "varchar(30)")]
		public string?  UserID { get; set; } // Creator
		
		public DateTime? UserDate { get; set; } // Creation DateTime
		
		// Concurency Check and Tracking
		public DateTime DateModified {get; private set;}
		
	}
		
	
	public class TermHd {
		
		[Key]
		[Column(TypeName = "varchar(8)")]
		public string TermCode { get; set; }
		
		[Column(TypeName = "varchar(200)")]
		public string? TermName { get; set; }
		
		[Column(TypeName = "varchar(10)")]
		public string? TypeRange { get; set; }
		
		[Column(TypeName = "int")]
		public int? XPeriod { get; set; }
		
		[Column(TypeName = "int")]
		public int? XRange { get; set; }
		
		[Column(TypeName = "varchar(20)")]
		public string? Condition { get; set; }
		
		[Column(TypeName = "int")]
		public int? AddDay { get; set; }
		
		[Column(TypeName = "varchar(30)")]
		public string?  UserID { get; set; } // Creator
		
		public DateTime? UserDate { get; set; } // Creation DateTime
		
		// Concurency Check and Tracking
		public DateTime DateModified {get; private set;}
        [Column(TypeName = "varchar(25)")]
        public string? TermAlias { get; set; }

    }
	
	public class TermDt {
		
		[Key]
		[Column(TypeName = "varchar(8)")]
		public string TermCode { get; set; }
		
		[Column(TypeName = "int")]
		public int? Period { get; set; }
		
		[Column(TypeName = "varchar(10)")]
		public string? TypeRange { get; set; }

		[Column(TypeName = "int")]
		public int? XRange { get; set; }
		
		[Column(TypeName = "decimal(18,2)")]
		public decimal? Percentage { get; set; }
		
		[Column(TypeName = "decimal(18,2)")]
		public decimal? PPn { get; set; }
		
		// Concurency Check and Tracking
		public DateTime DateModified {get; private set;}

		
	}
	
	public class Combo {
		
		[Key]
		[Column(TypeName = "varchar(5)")]
		public string ComboCode { get; set; }
		
		[Column(TypeName = "varchar(60)")]
		public string? ComboName { get; set; }		
		
		[Column(TypeName = "varchar(100)")]
		public string? ComboDisplay { get; set; }		
		
		[Column(TypeName = "varchar(1)")]
		public string? FgActive { get; set; }
		// ComboCode	varchar(5)
		// ComboName	varchar(60)
		// ComboDisplay	varchar(100)
		// FgActive	varchar(1)
		
		
	}
	
	public class ProductGroup {
		
		[Key]
		[Column(TypeName = "int")]
		public int ID { get; set; }
		
		[Column(TypeName = "varchar(32)")]
		public string? MaterialID { get; set; }
				
		[Column(TypeName = "varchar(32)")]
		public string? MaterialGroup { get; set; }
		
		[Column(TypeName = "varchar(64)")]
		public string? MaterialDesc { get; set; }
		
		[Column(TypeName = "varchar(32)")]
		public string? ProductCat { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string? Group { get; set; } // For classifiying in report

        [Column(TypeName = "varchar(1)")]
		public string? fgActive { get; set; }
		
	}

    public class Inspection {

        // Where ProdDate ??
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Column(TypeName = "varchar(16)")]
        public string InspectionID { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string IdentifiedStockID { get; set; }

        [Column(TypeName ="varchar(32)")]
        public string? MaterialGroup { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string MaterialID { get; set; }

        [Column(TypeName = "decimal(18,6)")]
		public decimal? InspectionQuantity	 { get; set; }

        [Column(TypeName = "decimal(18,6)")]
		public decimal? SampleQuantity	 { get; set; }

        // KGM, Ltr etc
        [Column(TypeName = "varchar(32)")]
        public string UnitCode { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string Description { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string? LifeCycleStatusCode { get; set; }
        [Column(TypeName = "varchar(32)")]
        public string? SkippingStatusCode { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string ProposedAcceptanceStatusCode	 { get; set; }

        public DateTime? ProductionDateTime { get; set; }

        public DateTime? LastChangeDateTime { get; set; }
        public DateTime? CreationDateTime { get; set; }

    }

    public class InspectionFinding {
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Column(TypeName = "varchar(16)")]
        public string FindingID {get; set;}
        [Column(TypeName = "varchar(16)")]
        public string InspectionID { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string IdentifiedStockID { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string? FindingCode { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string FindingName { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string? FindingValue { get; set; }


    }

    public class COANumberArchive {

        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Column(TypeName = "int")]
        public int COANum { get; set; }
        public DateTime RequestTimeStamp { get; set; }

    }


    public class InspectionFull
    {
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Column(TypeName = "varchar(16)")]
        public string InspectionID { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string MaterialID { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string Description { get; set; }

        // KGM, Ltr etc
        [Column(TypeName = "varchar(32)")]
        public string UnitCode { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string? IdentifiedStockID { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string FindingName { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string? FindingValue { get; set; }


        [Column(TypeName = "varchar(32)")]
        public string? isFindingExist {  get; set; }

        public DateTime? CreationDateTime { get; set; }
        public DateTime? ProductionDateTime { get; set; }
    }

    // This one is my format for COA
    public class CertificateOfAnalysisArchive
    {

        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string COAnum { get; set; }

        public DateTime COAdate {  get; set; }

        // Packed with InspectionID --> IdentifiedStockID(InspectionID);    {repeat n times}
        // Have format : 241A005(1234);245C981(523)
        //InspectionID : 241A005;245C981
        [Column(TypeName = "varchar(512)")]
        public string inspectionIdentity { get; set; }


        // Packed with MaterialID and InspectionID pattern : (MaterialGroup)MaterialID;      {repeat n times}
        // Have format : (STM-65S)S65S-WVN[1234];(STM-65S)S65S-JMB[8746]
        [Column(TypeName = "varchar(512)")]
        public string materialIdentity { get; set; }


        // Containing -->
        //      {
        //          "COADate"   : DateTime
        //          "COANum"    : string                                --> e.g 0024/STM/IC/MAR/2025       need to have --> update db on outside of generate coa  
        //          "InspectionData"    :
        //          [
        //              {
        //                  "IdentifiedStockID"     : string            --> 241A321
        //                  "InspectionID"          : string            --> 1234
        //                  "MaterialGroup"         : string            --> STM-65S
        //                  "MaterialID"            : string            --> S65S-WVN
        //                  "FindingData"           :
        //                  [
        //                      {
        //                          "FindingName"   : string            --> 100 Mesh-Pass
        //                          "FindingValue"  : string            --> 99.00
        //                          "FindingUOM"    : string            --> 100 MP % 
        //                          "FindingSpesification"  : string    --> 98.00 - 99.80
        //                      }, more
        //                  ]
        //              }, more
        //          ],
        //          "COARemark" : string
        //      }
        [Column(TypeName = "varchar(Max)")]
        public string jsonObject { get; set; }

        // When the PDF Generated
        // Different to insert in DB ~ 1 min
        public DateTime generationTimestamp { get; set; }


        // a B64String representation of Byte[] from PDF Stream
        // PDF --> Byte[] --> B64String
        [Column(TypeName = "varchar(MAX)")]
        public string? pdfData { get; set; }

        // Note --> incase COANum Provisioned but ssrs return Error
        //          explaination when number have holes
        [Column(TypeName = "varchar(256)")]
        public string? Note { get; set; }

        // Is deleted or not
        [Column(TypeName = "varhcar(1)")]
        public string fgActive { get; set; }
    }

    public class tbInspectionMaster {
        // Maintained manually 
        // Must be manually configured
        
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; } 

        [Column(TypeName = "varchar(32)")]
        public string? FindingCode { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string FindingName { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string? FindingUOM { get; set; }

        // Standard for Passing Inspection
        [Column(TypeName = "varchar(32)")]
        public string FindingSpecification { get; set; }

        [Column(TypeName = "varchar(32)")]
        public string FindingMethod { get; set; }


        [Column(TypeName = "varchar(1)")]
        public string fgActive {get; set;}

        ////[MaterialGroup][varchar] (10)
        [Column(TypeName = "varchar(10)")]
        public string MaterialGroup { get; set; }

    }

// MaterialID	varchar(32)
// MaterialGroup	varchar(32)
// MaterialDesc	varchar(64)
// ProductCat	varchar(32)
// fgActive	Varchar(1)
    public class Credential{

        // DB ID
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Column(TypeName = "varchar(8)")]
        public string CredType {get;set;}

        [Column(TypeName = "varchar(1024)")]
        public string CredValue {get;set;}          // Email:Pass (Usually)
        


    }

    public class PeriodLock{
        // DB ID
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        [Column(TypeName = "int")]
        public int? FiscalPeriod { get; set; }

        [Column(TypeName = "int")]
        public int? FiscalYear { get; set; }

        [Column(TypeName = "varchar(16)")]
        public string? isLock {  get; set; }

    }

    public class PNLReportData{
        // DB ID
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }


        // Month    
        public int FiscalPeriod {get; set;}


        // Year
        public int FiscalYear {get; set;}

        // ClosingStep
        [Column(TypeName = "varchar(64)")]
        public string closingStep {get; set;}

        // currencyAmount
        [Column(TypeName = "decimal(18,6)")]
        public decimal currencyAmount {get; set;}

        // currencyCode
        [Column(TypeName = "varchar(8)")]
        public string currencyCode {get; set;}


        // Text -> ex: Petty Cash etc
        [Column(TypeName = "varchar(128)")]
        public string GLText {get;set;}

        // Text -> ex: 11110001 etc
        [Column(TypeName = "varchar(16)")]
        public string GLCode {get;set;}

        [Column(TypeName = "varchar(128)")]
        public string? Note { get; set; }

        // When data pulled from SAP
        public DateTime? SyncTime {get;set;}

    }


    public class PNLCoaMaster
    {
        // DB ID
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        // Text -> ex: Petty Cash etc
        [Column(TypeName = "varchar(128)")]
        public string GLText { get; set; }

        // Text -> ex: 11110001 etc
        [Column(TypeName = "varchar(16)")]
        public string GLCode { get; set; }

        [Column(TypeName = "varchar(128)")]
        public string FormatedGLAcc { get; set; }


        // Text -> ex: 11110001 etc
        [Column(TypeName = "varchar(16)")]
        public string MajorGroupCode { get; set; }


        [Column(TypeName = "varchar(128)")]
        public string MajorGroupName { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string SummaryCategory { get; set; }
        

        [Column(TypeName = "varchar(128)")]
        public string? Note { get; set; }

        [Column(TypeName = "int")]
        public int? FgActive { get; set; }

        // When data pulled from SAP
        public DateTime? CreationDateTime { get; set; }

        [Column(TypeName = "varchar(128)")]
        public string? MajorGroupName_Sorted { get; set; }

    }
    // Processed Data
    // -> rawData -----> Filtered to -> procData || Processed Data
    // On RawData -> Insert / Update
    // Automaticaly add to procData

    // Rawmat
    public class RawMaterialReportData {
        // DB ID
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        // Month    
        public int FiscalPeriod {get; set;}

        // Year
        public int FiscalYear {get; set;}

        [Column(TypeName = "varchar(16)")]
        public string transactionTypeCode {get; set;}

        [Column(TypeName = "varchar(128)")]
        public string transactionTypeText {get; set;}


        [Column(TypeName = "varchar(128)")]
        public string materialCode {get; set;}

        [Column(TypeName = "varchar(128)")]
        public string materialText {get; set;}

        // Money 
        [Column(TypeName = "decimal(18,6)")]
        public decimal OpeningBalance_Amount {get; set;}
        
        // Qty -> kg, ea etc.
        [Column(TypeName = "decimal(18,6)")]
        public decimal OpeningBalance_QTY {get; set;}

        // Money 
        [Column(TypeName = "decimal(18,6)")]
        public decimal InBalance_Amount {get; set;}
        
        // Qty -> kg, ea etc.
        [Column(TypeName = "decimal(18,6)")]
        public decimal InBalance_QTY {get; set;}

        // Money 
        [Column(TypeName = "decimal(18,6)")]
        public decimal OutBalance_Amount {get; set;}
        
        // Qty -> kg, ea etc.
        [Column(TypeName = "decimal(18,6)")]
        public decimal OutBalance_QTY {get; set;}

        // Money 
        [Column(TypeName = "decimal(18,6)")]
        public decimal EndingBalance_Amount {get; set;}
        
        // Qty -> kg, ea etc.
        [Column(TypeName = "decimal(18,6)")]
        public decimal EndingBalance_QTY {get; set;}

        // currencyCode
        [Column(TypeName = "varchar(8)")]
        public string currencyCode {get; set;}

        // unit of measurement
        [Column(TypeName = "varchar(8)")]
        public string UOM {get; set;}

        // Text -> ex: Petty Cash etc
        [Column(TypeName = "varchar(128)")]
        public string GLText {get;set;}

        // Text -> ex: 11110001 etc
        [Column(TypeName = "varchar(16)")]
        public string GLCode {get;set;}

        [Column(TypeName = "varchar(128)")]
        public string? Note { get; set; }

        // When data pulled from SAP
        public DateTime? SyncTime {get;set;}


    }

    //RawMatMaster
    public class RawMaterialMaster {
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        //MaterialCode
        [Column(TypeName = "varchar(32)")]
        public string MaterialID { get; set; }

        //Material Desc
        [Column(TypeName = "varchar(128)")]
        public string Description { get; set; }

        //Product Category
        [Column(TypeName = "varchar(128)")]
        public string ProductCategory { get; set; }

        //Is Item Active Indicator
        [Column(TypeName = "varchar(1)")]
        public string fgActive { get; set; }
    }

    // FinishedGoods
    public class GoodsReportData {
        // DB ID
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }

        // Month    
        public int FiscalPeriod {get; set;}

        // Year
        public int FiscalYear {get; set;}

        [Column(TypeName = "varchar(16)")]
        public string transactionTypeCode {get; set;}

        [Column(TypeName = "varchar(128)")]
        public string transactionTypeText {get; set;}


        [Column(TypeName = "varchar(128)")]
        public string materialCode {get; set;}

        [Column(TypeName = "varchar(128)")]
        public string materialText {get; set;}

        // Money 
        [Column(TypeName = "decimal(18,6)")]
        public decimal OpeningBalance_Amount {get; set;}
        
        // Qty -> kg, ea etc.
        [Column(TypeName = "decimal(18,6)")]
        public decimal OpeningBalance_QTY {get; set;}

        // Money 
        [Column(TypeName = "decimal(18,6)")]
        public decimal InBalance_Amount {get; set;}
        
        // Qty -> kg, ea etc.
        [Column(TypeName = "decimal(18,6)")]
        public decimal InBalance_QTY {get; set;}

        // Money 
        [Column(TypeName = "decimal(18,6)")]
        public decimal OutBalance_Amount {get; set;}
        
        // Qty -> kg, ea etc.
        [Column(TypeName = "decimal(18,6)")]
        public decimal OutBalance_QTY {get; set;}

        // Money 
        [Column(TypeName = "decimal(18,6)")]
        public decimal EndingBalance_Amount {get; set;}
        
        // Qty -> kg, ea etc.
        [Column(TypeName = "decimal(18,6)")]
        public decimal EndingBalance_QTY {get; set;}

        // currencyCode
        [Column(TypeName = "varchar(8)")]
        public string currencyCode {get; set;}

        // unit of measurement
        [Column(TypeName = "varchar(8)")]
        public string UOM {get; set;}

        // Text -> ex: Petty Cash etc
        [Column(TypeName = "varchar(128)")]
        public string GLText {get;set;}

        // Text -> ex: 11110001 etc
        [Column(TypeName = "varchar(16)")]
        public string GLCode {get;set;}

        [Column(TypeName = "varchar(128)")]
        public string? Note { get; set; }

        // When data pulled from SAP
        public DateTime? SyncTime {get;set;}


    }


    public class AdminReportData{
        // DB ID
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }


        // Month    
        public int FiscalPeriod {get; set;}


        // Year
        public int FiscalYear {get; set;}

        // ClosingStep
        [Column(TypeName = "varchar(64)")]
        public string closingStep {get; set;}

        // currencyAmount
        [Column(TypeName = "decimal(18,6)")]
        public decimal currencyAmount {get; set;}

        // currencyCode
        [Column(TypeName = "varchar(8)")]
        public string currencyCode {get; set;}


        // Text -> ex: Petty Cash etc
        [Column(TypeName = "varchar(128)")]
        public string GLText {get;set;}

        // Text -> ex: 11110001 etc
        [Column(TypeName = "varchar(16)")]
        public string GLCode {get;set;}

        [Column(TypeName = "varchar(16)")]
        public string CostCenter {get;set;}

        [Column(TypeName = "varchar(128)")]
        public string? Note { get; set; }

        // When data pulled from SAP
        public DateTime? SyncTime {get;set;}

    }

    public class BalanceSheetReportData{
        // DB ID
        [Key]
        [Column(TypeName = "int")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }


        // Month    
        public int FiscalPeriod {get; set;}


        // Year
        public int FiscalYear {get; set;}

        // ClosingStep
        [Column(TypeName = "varchar(64)")]
        public string closingStep {get; set;}

        // currencyAmount
        [Column(TypeName = "decimal(18,6)")]
        public decimal currencyAmount {get; set;}

        // currencyCode
        [Column(TypeName = "varchar(8)")]
        public string currencyCode {get; set;}


        // Text -> ex: Petty Cash etc
        [Column(TypeName = "varchar(128)")]
        public string GLText {get;set;}

        // Text -> ex: 11110001 etc
        [Column(TypeName = "varchar(16)")]
        public string GLCode {get;set;}

        [Column(TypeName = "varchar(128)")]
        public string? Note { get; set; }

        // When data pulled from SAP
        public DateTime? SyncTime {get;set;}

    }


}


        // public string? Item_ObjectID { get; set; }
        // public string? Item_ParentObjectID { get; set; }
        // public string? Item_ChartOfAccountsCode { get; set; }
        // public string? Item_CancelledIndicator { get; set; }
        // public string? Item_ID { get; set; }
        
        // public string? Item_ObjectTypeCode { get; set; }
        // public string? Item_ObjectTypeCodeText { get; set; }
        // public string? Item_ChartOfAccountsItemCode { get; set; }
        // public decimal? Item_ValuationQuantity { get; set; }
        // public string? Item_unitCode { get; set; }
        // public string? Item_unitCodeText { get; set; }
        // public decimal? Item_LineItemCurrencyAmount { get; set; }
        // public string? Item_currencyCode { get; set; }
        // public string? Item_currencyCodeText { get; set; }
        // public string? Item_currencyCode1 { get; set; }
        // public string? Item_currencyCode1Text { get; set; }
        // public decimal? Item_LocalCurrencyAmount { get; set; }
        // public string? Item_InternalID { get; set; }
        // public string? Item_Description { get; set; }
        // public string? Item_InternalID1 { get; set; }
        // public string? Item_OriginalEntryDocumentContainingObjectItemID { get; set; }
        // public string? Item_OriginalEntryDocumentItemTypeCode { get; set; }
        // public string? Item_OriginalEntryDocumentItemTypeCodeText { get; set; }
        // public string? Item_Description1 { get; set; }
        // public string? Item_ID1 { get; set; }
        // public string? Item_CancellationAccountingDocumentUUID { get; set; }
        // public string? Item_CreditorBusinessPartnerUUID { get; set; }
        // public string? Item_CustomCode1 { get; set; }
        // public string? Item_CustomCode1Text { get; set; }
        // public string? Item_CustomCode2 { get; set; }
        // public string? Item_CustomCode2Text { get; set; }
        // public string? Item_CustomCode3 { get; set; }
        // public string? Item_CustomCode3Text { get; set; }
        // public string? Item_CustomText1 { get; set; }
        // public string? Item_DebtorBusinessPartnerUUID { get; set; }
        // public string? Item_DebitCreditCode { get; set; }
        // public string? Item_DebitCreditCodeText { get; set; }
        // public string? Item_EmployeeUUID { get; set; }
        // public string? Item_ExpenseClassificationFunctionalAreaCode { get; set; }
        // public string? Item_ExpenseClassificationFunctionalAreaCodeText { get; set; }
        // public string? Item_FinancialAccountingViewOfProjectTaskUUID { get; set; }
        // public string? Item_FinancialsViewOfContractUUID { get; set; }
        // public string? Item_FunctionUUID { get; set; }
        // public string? Item_FundUUID { get; set; }
        // public string? Item_GeneralLedgerMovementTypeCode { get; set; }
        // public string? Item_GeneralLedgerMovementTypeCodeText { get; set; }
        // public string? Item_GrantUUID { get; set; }
        // public string? Item_GeneralLedgerExcludedIndicator { get; set; }
        // public string? Item_LeaseContractItemUUID { get; set; }
        // public string? Item_LeaseContractUUID { get; set; }
        // public string? Item_languageCode { get; set; }
        // public string? Item_languageCodeText { get; set; }
        // public string? Item_Note { get; set; }
        // public string? Item_PartnerCompanyUUID { get; set; }
        // public string? Item_ProfitCentreUUID { get; set; }
        // public DateTime? Item_StartDate { get; set; }
        // public string? Item_SegmentUUID { get; set; }
        // public string? Item_SubledgerAccountLineItemTypeCode { get; set; }
        // public string? Item_SubledgerAccountLineItemTypeCodeText { get; set; }
        // public string? Item_SubledgerAccountTypeCode { get; set; }
        // public string? Item_SubledgerAccountTypeCodeText { get; set; }
        // public string? Item_UUID { get; set; }
        // public string? Item_ValuationQuantityTypeCode { get; set; }
        // public string? Item_ValuationQuantityTypeCodeText { get; set; }
        // public string? Item_AccountsReceivablePayableLedgerAccountDueItemUUID { get; set; }
        // public string? Item_AccountsReceivablePayableLedgerAccountUUID { get; set; }
        // public string? Item_AccountsCreditorExternalID { get; set; }
        // public string? Item_AccountsDebtorExternalID { get; set; }
        // public string? Item_AccountDeterminationCreditorGroupCode { get; set; }
        // public string? Item_AccountDeterminationCreditorGroupCodeText { get; set; }
        // public string? Item_AccountDeterminationDebtorGroupCode { get; set; }
        // public string? Item_AccountDeterminationDebtorGroupCodeText { get; set; }
        // public string? Item_BusinessPartnerUUID { get; set; }
        // public string? Item_CompanyUUID { get; set; }
        // public string? Item_BusinessPartnerUUID1 { get; set; }
        // public string? Item_CompanyUUID2 { get; set; }
        // public string? Item_PartyRoleCategoryCode { get; set; }
        // public string? Item_PartyRoleCategoryCodeText { get; set; }
        // public string? Item_UUID2 { get; set; }
        // public string? Item_PartyRoleCategoryCode1 { get; set; }
        // public string? Item_PartyRoleCategoryCode1Text { get; set; }
        // public string? Item_ActsAsOrganisationalCentreIndicator { get; set; }
        // public string? Item_CategoryCode { get; set; }
        // public string? Item_CategoryCodeText { get; set; }
        // public string? Item_CreatedFromOrganisationalCentreIndicator { get; set; }
        // public string? Item_InternalID2 { get; set; }
        // public string? Item_LifeCycleStatusCode { get; set; }
        // public string? Item_LifeCycleStatusCodeText { get; set; }
        // public string? Item_UUID3 { get; set; }
        // public string? Item_AccountAssignmentProductTypeCode { get; set; }
        // public string? Item_AccountAssignmentProductTypeCodeText { get; set; }
        // public string? Item_AccountAssignmentProductUUID { get; set; }
        // public string? Item_CashDiscountDeductibleIndicator { get; set; }
        // public string? Item_CostRevenueElementChartCode { get; set; }
        // public string? Item_CostRevenueElementChartCodeText { get; set; }
        // public string? Item_CostRevenueElementCode { get; set; }
        // public string? Item_CostRevenueElementCodeText { get; set; }
        // public string? Item_CostRevenueElementGeneralLedgerAccountCategoryCode { get; set; }
        // public string? Item_CostRevenueElementGeneralLedgerAccountCategoryCodeText { get; set; }
        // public decimal? Item_EntryQuantity { get; set; }
        // public string? Item_unitCode1 { get; set; }
        // public string? Item_unitCode1Text { get; set; }
        // public string? Item_EntryQuantityTypeCode { get; set; }
        // public string? Item_EntryQuantityTypeCodeText { get; set; }
        // public string? Item_FinancialAccountingViewOfSalesAndServiceDocumentItemUUID { get; set; }
        // public string? Item_FinancialAccountingViewOfSalesAndServiceDocumentUnitOfAccountingUUID { get; set; }
        // public string? Item_OffsettingSubledgerAccountTypeCode { get; set; }
        // public string? Item_OffsettingSubledgerAccountTypeCodeText { get; set; }
        // public string? Item_OffsettingSubledgerAccountUUID { get; set; }
        // public string? Item_unitCode2 { get; set; }
        // public string? Item_unitCode2Text { get; set; }
        // public decimal? Item_OrderQuantity { get; set; }
        // public string? Item_OrderQuantityTypeCode { get; set; }
        // public string? Item_OrderQuantityTypeCodeText { get; set; }
        // public string? Item_PriceSpecificationElementCategoryCode { get; set; }
        // public string? Item_PriceSpecificationElementCategoryCodeText { get; set; }
        // public string? Item_PriceSpecificationElementPurposeGroupCode { get; set; }
        // public string? Item_PriceSpecificationElementPurposeGroupCodeText { get; set; }
        // public string? Item_ProductCategoryUUID { get; set; }
        // public string? Item_ProductRequirementSpecificationVersionUUID { get; set; }
        // public string? Item_ProductTypeCode { get; set; }
        // public string? Item_ProductTypeCodeText { get; set; }
        // public string? Item_ProductUUID { get; set; }
        // public string? Item_unitCode3 { get; set; }
        // public string? Item_unitCode3Text { get; set; }
        // public string? Item_ReferenceQuantityTypeCode { get; set; }
        // public string? Item_ReferenceQuantityTypeCodeText { get; set; }
        // public string? Item_unitCode4 { get; set; }
        // public string? Item_unitCode4Text { get; set; }
        // public decimal? Item_ResourceQuantity { get; set; }
        // public decimal? Item_ReferenceQuantity { get; set; }
        // public string? Item_ResourceQuantityTypeCode { get; set; }
        // public string? Item_ResourceQuantityTypeCodeText { get; set; }
        // public string? Item_SalesLedgerAccountUUID { get; set; }
        // public string? Item_SalesLedgerAccountLineItemUUID { get; set; }
        // public string? Item_SubledgerAccountChargeTypeCode { get; set; }
        // public string? Item_SubledgerAccountChargeTypeCodeText { get; set; }
        // public string? Item_TaxGroupID { get; set; }
        // public string? Item_InternalID3 { get; set; }
        // public string? Item_UUID4 { get; set; }
        // public DateTime? Item_CreationDateTime { get; set; }
        // public string? Item_CreationIdentityUUID { get; set; }
        // public DateTime? Item_LastChangeDateTime { get; set; }
        // public string? Item_LastChangeIdentityUUID { get; set; }
        // public string? Item_ProductCategoryInternalID { get; set; }
        // public string? Item_currencyCode3 { get; set; }
        // public string? Item_currencyCode3Text { get; set; }
        // public decimal? Item_BusinessTransactionCurrencyAmount { get; set; }
        // public string? Item_ProductInternalID { get; set; }
        // public string? Item_UUID5 { get; set; }
        // public DateTime? Item_CreationDateTime1 { get; set; }
        // public string? Item_CreationIdentityUUID1 { get; set; }
        // public DateTime? Item_LastChangeDateTime1 { get; set; }
        // public string? Item_LastChangeIdentityUUID1 { get; set; }
        // public string? Item_ID3 { get; set; }
        // public string? Item_BusinessPartnerUUID2 { get; set; }
        // public string? Item_UUID6 { get; set; }
        // public string? Item_CompanyUUID3 { get; set; }
        // public string? Item_CompanyUUID4 { get; set; }
        // public string? Item_FinancialAccountingViewOfCostObjectUUID { get; set; }
        // public string? Item_FinancialAccountingViewOfCostObjectUUID1 { get; set; }
        // public string? Item_FinancialAccountingViewOfProjectTaskUUID1 { get; set; }
        // public string? Item_FinancialAccountingViewOfSalesAndServiceDocumentUUID { get; set; }
        // public string? Item_CompanyUUID5 { get; set; }
        // public string? Item_FinancialAccountingViewOfProjectTaskUUID2 { get; set; }
        // public string? Item_CompanyUUID6 { get; set; }
        // public string? Item_FinancialAccountingViewOfSalesAndServiceDocumentUUID1 { get; set; }
        // public DateTime? Item_CreationDateTime2 { get; set; }
        // public string? Item_CreationIdentityUUID2 { get; set; }
        // public DateTime? Item_LastChangeDateTime2 { get; set; }
        // public string? Item_LastChangeIdentityUUID2 { get; set; }
        // public string? Item_TypeCode { get; set; }
        // public string? Item_TypeCodeText { get; set; }
        // public string? Item_UUID7 { get; set; }
        // public string? Item_CreatedFromOrganisationalCentreIndicator1 { get; set; }
        // public string? Item_CategoryCode1 { get; set; }
        // public string? Item_CategoryCode1Text { get; set; }
        // public string? Item_ActsAsOrganisationalCentreIndicator1 { get; set; }
        // public string? Item_LifeCycleStatusCode1 { get; set; }
        // public string? Item_LifeCycleStatusCode1Text { get; set; }
        // public DateTime? Item_CreationDateTime3 { get; set; }
        // public string? Item_LastChangeIdentityUUID3 { get; set; }
        // public DateTime? Item_LastChangeDateTime3 { get; set; }
        // public string? Item_CreationIdentityUUID3 { get; set; }
        // public string? Item_UUID8 { get; set; }
        // public string? Item_ID4 { get; set; }
        // public string? Item_UUID9 { get; set; }
        // public string? Item_EntryQuantityTypeCode1 { get; set; }
        // public string? Item_EntryQuantityTypeCode1Text { get; set; }
        // public string? Item_MaterialLedgerAccountUUID { get; set; }
        // public string? Item_MaterialLedgerAccountLineItemUUID { get; set; }
        // public string? Item_OffsettingSubledgerAccountTypeCode1 { get; set; }
        // public string? Item_OffsettingSubledgerAccountTypeCode1Text { get; set; }
        // public string? Item_OffsettingSubledgerAccountUUID1 { get; set; }
        // public string? Item_PropertyMovementDirectionCode { get; set; }
        // public string? Item_PropertyMovementDirectionCodeText { get; set; }
        // public string? Item_unitCode5 { get; set; }
        // public string? Item_unitCode5Text { get; set; }
        // public string? Item_EntryQuantity1 { get; set; }
        // public string? Item_ReferenceQuantityTypeCode1 { get; set; }
        // public string? Item_ReferenceQuantityTypeCode1Text { get; set; }
        // public string? Item_ReferenceQuantity1 { get; set; }
        // public string? Item_ProductUUID1 { get; set; }
        // public string? Item_ProductTypeCode1 { get; set; }
        // public string? Item_ProductTypeCode1Text { get; set; }
        // public string? Item_ProductCategoryUUID1 { get; set; }
        // public string? Item_ClearingObjectUUID { get; set; }
        // public string? Item_ID5 { get; set; }
        // public string? Item_UUID11 { get; set; }
        // public string? Item_CostRevenueElementChartCode1 { get; set; }
        // public string? Item_CostRevenueElementChartCode1Text { get; set; }
        // public string? Item_CostRevenueElementCode1 { get; set; }
        // public string? Item_CostRevenueElementCode1Text { get; set; }
        // public string? Item_EntryQuantityTypeCode2 { get; set; }
        // public string? Item_EntryQuantityTypeCode2Text { get; set; }
        // public string? Item_OffsettingSubledgerAccountTypeCode2 { get; set; }
        // public string? Item_OffsettingSubledgerAccountTypeCode2Text { get; set; }
        // public string? Item_OffsettingSubledgerAccountUUID2 { get; set; }
        // public string? Item_OriginalOffsettingSubledgerAccountTypeCode { get; set; }
        // public string? Item_OriginalOffsettingSubledgerAccountTypeCodeText { get; set; }
        // public string? Item_ProductionLedgerAccountLineItemUUID { get; set; }
        // public string? Item_ProductionLedgerAccountUUID { get; set; }
        // public string? Item_ProductRequirementSpecificationVersionUUID1 { get; set; }
        // public string? Item_ResourceQuantityTypeCode1 { get; set; }
        // public string? Item_ResourceQuantityTypeCode1Text { get; set; }
        // public string? Item_ServiceProductBasedValuationIndicator { get; set; }
        // public string? Item_ResourceQuantity1 { get; set; }
        // public string? Item_unitCode6 { get; set; }
        // public string? Item_unitCode6Text { get; set; }
        // public decimal? Item_ServiceProductQuantity { get; set; }
        // public string? Item_unitCode7 { get; set; }
        // public string? Item_unitCode7Text { get; set; }
        // public string? Item_ServiceProductQuantityTypeCode { get; set; }
        // public string? Item_ServiceProductQuantityTypeCodeText { get; set; }
        // public string? Item_ServiceProductValuationDataUUID { get; set; }
        // public string? Item_SubledgerAccountChargeTypeCode1 { get; set; }
        // public string? Item_SubledgerAccountChargeTypeCode1Text { get; set; }