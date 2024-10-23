using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxIdnProject.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CustInvoice",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InvID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferenceBusinessTransactionDocumentID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcessingTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcessingTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CancellationDocumentIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeviatingPostingDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreationDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConsistencyStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsistencyStatusCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReleaseStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReleaseStatusCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovalStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovalStatusCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalGrossAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalGrossAmountCurrencyCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalGrossAmountCurrencyCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalNetAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalNetAmountCurrencyCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalNetAmountCurrencyCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalTaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalTaxAmountCurrencyCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalTaxAmountCurrencyCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TextExistsIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LegalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountsReceivableDueItemTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountsReceivableDueItemTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastChangeDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TransferLocationName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassificationCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassificationCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CurrencyCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CurrencyCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pc_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pc_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pc_PaymentReferenceID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pc_PaymentReferenceTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pc_PaymentReferenceTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pc_PaymentFormCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pc_PaymentFormCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bp_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bp_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bp_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bp_FormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bp_FormattedPostalAddressDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip_PartyTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip_PartyTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip_FormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip_FormattedPostalAddressDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip2_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip2_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip2_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip2_PartyTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip2_PartyTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip2_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip2_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip2_FormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip2_FormattedPostalAddressDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip3_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip3_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip3_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip3_PartyTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip3_PartyTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip3_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip3_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip3_FormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip3_FormattedPostalAddressDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip4_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip4_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip4_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip4_PartyTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip4_PartyTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip4_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip4_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip4_FormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ip4_FormattedPostalAddressDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    cdt_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    cdt_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    cdt_PaymentTermsCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    cdt_PaymentTermsCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    cdt_FullPaymentEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    cdt_PaymentBaselineDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    patc_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    patc_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    patc_CurrencyCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    patc_CurrencyCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    patc_PricingProcedureCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    patc_PricingProcedureCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bfp_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bfp_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bfp_PartyTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bfp_PartyTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bfp_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bfp_PartyUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bfp_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bfp_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bfp_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bfp_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bfp_AddressHostTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bfp_AddressHostTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bfp_AddressHostUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    btp_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    btp_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    btp_PartyUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    btp_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    btp_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    btp_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    btp_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    btp_PartyTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    btp_PartyTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    btp_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    btp_AddressHostUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    btp_AddressHostTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    btp_AddressHostTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ocir_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ocir_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ocir_BTDRRoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ocir_BTDRRoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ocir_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ocir_ItemID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ocir_ItemTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ocir_ItemTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ocir_TypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ocir_TypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ocir_ItemUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ocir_UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ocir_ID1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trup_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trup_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trup_PartyTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trup_PartyTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trup_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trup_PartyUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trup_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trup_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trup_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trup_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trup_AddressHostTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trup_AddressHostTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    trup_AddressHostUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    text_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    text_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    text_Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    text_TypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    text_TypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustInvoice", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CustInvoiceItem",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Item_InvID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ProcessingTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ProcessingTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ProductID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ProductTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ProductTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_CashDiscountDeductibleIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Item_QuantityUnitCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_QuantityUnitCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_GrossAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Item_GrossAmountCurrencyCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_GrossAmountCurrencyCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_NetAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Item_NetAmountCurrencyCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_NetAmountCurrencyCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_TaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Item_TaxAmountCurrencyCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_TaxAmountCurrencyCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ProvisionStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Item_ProvisionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Item_SalesOrganisationID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_DistributionChannelCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_DistributionChannelCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_SalesOrganisationUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_PartyUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_PartyID1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_PartyUUID1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_RoleCategoryCode1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_RoleCategoryCode1Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_RoleCode1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_RoleCode1Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemPATC_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemPATC_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemPATC_CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemPATC_CountryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemPATC_TaxJurisdictionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemPATC_TaxJurisdictionCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemPATC_RegisterDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ItemPATC_TaxationCharacteristicsCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemPATC_TaxationCharacteristicsCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemPATC_WTaxationCharacteristicsCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemPATC_WTaxationCharacteristicsCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_CalculatedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ItemMP_Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ItemMP_currencyCode1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_currencyCode1Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ItemMP_unitCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_unitCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_EffectiveIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_InactivityReasonCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_InactivityReasonCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_ManuallyChangedIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_BaseDecimalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ItemMP_BaseMeasureUnitCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_BaseMeasureUnitCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_CurrencyCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_CurrencyCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_DecimalValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ItemMP_TypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemMP_TypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBTDR_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBTDR_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBTDR_RelationshipRoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBTDR_RelationshipRoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBTDR_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBTDR_ItemID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBTDR_ItemTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBTDR_ItemTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBTDR_TypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBTDR_TypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP1_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP1_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP1_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP1_PartyUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP1_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP1_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP1_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP1_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP2_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP2_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP2_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP2_PartyUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP2_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP2_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP2_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP2_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP3_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP3_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP3_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP3_PartyUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP3_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP3_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP3_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP3_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP4_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP4_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP4_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP4_PartyUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP4_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP4_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP4_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemP4_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSUIP_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSUIP_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSUIP_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSUIP_PartyUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSUIP_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSUIP_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSUIP_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSUIP_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_LanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_LanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_TypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_TypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_AuthorUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_AuthorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ItemText_CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ItemText_LastUpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_FormattedText = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustInvoiceItem", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CustMaster",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InternalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bank_Code = table.Column<int>(type: "int", nullable: true),
                    CategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LifeCycleStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LifeCycleStatusCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ABCClassificationCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ABCClassificationCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IndustrialSectorCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IndustrialSectorCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NielsenID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NielsenIDText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderBlockingReasonCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderBlockingReasonCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FulfilmentBlockingReasonCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FulfilmentBlockingReasonCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvoicingBlockingReasonCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvoicingBlockingReasonCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessPartnerFormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortingFormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactAllowedCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactAllowedCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LegalCompetenceIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyLegalFormCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyLegalFormCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganisationFirstLineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrganisationSecondLineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonFormOfAddressCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonFormOfAddressCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonAcademicTitleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonAcademicTitleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonGivenName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonFamilyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonBirthName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonNickName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonGenderCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonGenderCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonBirthDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PersonProfessionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonProfessionCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonCommunicationLanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonCommunicationLanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastchangeDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerbalCommunicationLanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VerbalCommunicationLanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessPartnerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    role_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    role_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    role_BusinessCharacterCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    role_BusinessCharacterCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    role_BusinessObjectTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    role_BusinessObjectTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    role_RoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    role_RoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ai_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ai_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ai_UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_InternalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_CategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_CategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_LifeCycleStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_LifeCycleStatusCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_ABCClassificationCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_ABCClassificationCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_IndustrialSectorCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_IndustrialSectorCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_NielsenID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_NielsenIDText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_OrderBlockingReasonCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_OrderBlockingReasonCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_FulfilmentBlockingReasonCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_FulfilmentBlockingReasonCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_FormattedPartnerNameCustomer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_InvoicingBlockingReasonCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_InvoicingBlockingReasonCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_BusinessPartnerFormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_SortingFormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_ContactAllowedCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_ContactAllowedCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_LegalCompetenceIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_CompanyLegalFormCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_CompanyLegalFormCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_OrganisationFirstLineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_OrganisationSecondLineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonFormOfAddressCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonFormOfAddressCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonAcademicTitleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonAcademicTitleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonGivenName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonMiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonFamilyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonBirthName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonNickName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonGenderCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonGenderCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonBirthDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonProfessionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonProfessionCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonCommunicationLanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_PersonCommunicationLanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiCustomer_CreationDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    aiCustomer_LastChangeDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    aiAddressUsage_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiAddressUsage_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiAddressUsage_AddressUsageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiAddressUsage_AddressUsageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_CountryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_CareOfName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_StreetPostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_StreetPrefixName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_StreetName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_StreetSuffixName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_HouseID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_CityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_DifferentCityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_RegionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_RegionCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_CountyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_DistrictName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_TaxJurisdictionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_TaxJurisdictionCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_TimeZoneCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_TimeZoneCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_CompanyPostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_POBoxID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_POBoxPostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_POBoxDeviatingCountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_POBoxDeviatingCountryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_POBoxDeviatingRegionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_POBoxDeviatingRegionCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiPostalAddress_POBoxDeviatingCityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiConventionalPhone_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiConventionalPhone_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiConventionalPhone_FormattedNumberDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiConventionalPhone_NormalisedNumberDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiMobilePhone_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiMobilePhone_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiMobilePhone_FormattedNumberDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiMobilePhone_NormalisedNumberDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiFacsimile_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiFacsimile_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiFacsimile_FormattedNumberDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiFacsimile_NormalisedNumberDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiEmail_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiEmail_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiEmail_NormalisedURI = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    aiEmail_URI = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    tn_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    tn_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    tn_CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    tn_CountryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    tn_TaxNumberTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    tn_TaxNumberTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    tn_TaxNumberID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankInternalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankAccountID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankAccountIDCheckDigitValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankAccountTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankAccountTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankAccountHolderName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankAccountStandardID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    bd_EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    bd_BankDirectoryEntryUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankGroupCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankGroupCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankFormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankStandardID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankCityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankCountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bd_BankCountryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bdBankIden_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bdBankIden_BankRoutingID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bdBankIden_BankRoutingIDTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bdBankIden_BankRoutingIDTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sa_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sa_CashDiscountTermsCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    sa_CashDiscountTermsCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_VerbalCommunicationLanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_VerbalCommunicationLanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_ContactAllowedCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_ContactAllowedCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_BusinessPartnerFormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_SortingFormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_BusinessPartnerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_LegalCompetenceIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_ScriptCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_ScriptCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_FormOfAddressCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_FormOfAddressCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_NickName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_NameFormatCountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_NameFormatCountryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_GivenName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_FamilyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_BirthName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_AcademicTitleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_AcademicTitleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_BirthDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    common_GenderCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_GenderCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_CompanyLegalFormCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_CompanyLegalFormCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_SecondLineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    common_FirstLineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    processDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    localLastChange = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustMaster", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryNote",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Object_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NoteID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataOriginTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DataOriginTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcessingTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcessingTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CancellationStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CancellationStatusCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsistencyStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsistencyStatusCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeliveryProcessingStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeliveryProcessingStatusCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReleaseStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReleaseStatusCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastChangeDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TextExistsIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessTransactionDocumentRelationshipRoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessTransactionDocumentRelationshipRoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ID5 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeCode2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeCode2Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ID6 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassificationCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassificationCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransferLocationName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PickupIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ID7 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InternalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActsAsOrganisationalCentreIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedFromOrganisationalCentreIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LifeCycleStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LifeCycleStatusCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastChangeDateTime1 = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreationDateTime1 = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BusinessPartnerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactAllowedCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactAllowedCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessPartnerFormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortingFormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FamilyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FormOfAddressCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FormOfAddressCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NickName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GivenName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GenderCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GenderCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MaritalStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaritalStatusCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyLegalFormCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyLegalFormCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecondLineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstLineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ID8 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WebURI = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRP_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRP_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRP_MainIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRP_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRP_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRP_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRP_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRP_LanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRP_LanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRP_UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRPName_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRPName_FormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRPName_LanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PRPName_LanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFP_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFP_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFP_MainIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFP_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFP_LanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFP_LanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFP_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFP_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFP_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFP_UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFPName_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFPName_FormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFPName_LanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FFPName_LanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STL_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STL_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STL_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STL_LocationID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STL_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STL_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STL_UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STLAddress_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    STLAddress_FormattedAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VP_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VP_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VP_MainIndicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VP_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VP_LanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VP_LanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VP_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VP_UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VP_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VP_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VPName_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VPName_FormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VPName_LanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VPName_LanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SP_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SP_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SP_TimeZoneCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SP_TimeZoneCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SP_StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SP_EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SP_timeZoneCode1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SP_timeZoneCode1Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AP_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AP_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AP_TimeZoneCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AP_TimeZoneCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AP_StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AP_timeZoneCode2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AP_timeZoneCode2Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AP_EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SFL_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SFL_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SFL_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SFL_LocationID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SFL_RoleCategoryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SFL_RoleCategoryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SFLName_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SFLName_FormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SFLName_LanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SFLName_LanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BP_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BP_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BP_Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BP_UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_AdditionalCityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_AdditionalStreetSuffixName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_AdditionalStreetPrefixName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_AddressRepresentationCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_AddressRepresentationCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_BuildingID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_CareofName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_CityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_CompanyPostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_CountryCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_DistrictName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_CountyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_FloorID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_HouseID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_StreetName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPOstalAddress_StreetPostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_StreetPrefixName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_StreetSuffixName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_RegionCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPPostalAddress_RegionCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPFormattedAddress_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BPFormattedAddress_FormattedPostalAddressDescription = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryNote", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryNoteItem",
                columns: table => new
                {
                    Item_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Item_NoteID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_LineItemID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_Indicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_UnitCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_UnitCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_Quantity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_CancellationStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_CancellationStatusCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ConsistencyStatusCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ConsistencyStatusCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_IdentifiedStockID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_ExpirationDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ItemQuantity_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemQuantity_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemQuantity_unitCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemQuantity_unitCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemQuantity_Quantity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemReference_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemReference_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemReference_DocumentRelationshipRoleCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemReference_DocumentRelationshipRoleCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemReference_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemReference_ItemID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemReference_ItemTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemReference_ItemTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemReference_TypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemReference_TypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSP_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSP_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSP_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSP_PartyTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSP_PartyTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSP_UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSPName_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSPName_FirstLineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSPName_FourthLineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSPName_SecondLineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemSPName_ThirdLineName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBP_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBP_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBP_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBP_PartyTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBP_PartyTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBP_UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBPName_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBPName_FormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBPName_LanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemBPName_LanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemRP_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemRP_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemRP_PartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemRP_PartyTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemRP_PartyTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemRP_UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemRPName_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemRPName_FormattedName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemRPName_languageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemRPName_languageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_Object_ID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_LanguageCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_LanguageCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_AuthorUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_AuthorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ItemText_CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemText_UpdatedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ItemText_LastUpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryNoteItem", x => x.Item_ID);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryNoteMaterialDetail",
                columns: table => new
                {
                    Material_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Material_NoteID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Material_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Material_IdentifiedStockID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Material_IdentifiedStockTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Material_IdentifiedStockTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Material_ProductID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Material_RequirementSpecificationID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Material_Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Material_ExpirationDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Material_IdentifiedStockTypeCode1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Material_IdentifiedStockTypeCode1Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Material_IdentifiedStockPartyID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaterialQuantity_ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaterialQuantity_ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaterialQuantity_Quantity = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryNoteMaterialDetail", x => x.Material_ID);
                });

            migrationBuilder.CreateTable(
                name: "GroupMapping",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GroupType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupMapping", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Invoice_Bank",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Bank_Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Bank_Number = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoice_Bank", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Invoice_Header",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fax_Number = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NPWP = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoice_Header", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "P_CustInvoice",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RawID = table.Column<int>(type: "int", nullable: false),
                    InvoiceID = table.Column<string>(type: "varchar(8)", nullable: true),
                    CustomerID = table.Column<string>(type: "varchar(128)", nullable: true),
                    InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CustomerName = table.Column<string>(type: "varchar(128)", nullable: true),
                    CustomerAddress = table.Column<string>(type: "varchar(256)", nullable: true),
                    CurrencyCode = table.Column<string>(type: "varchar(32)", nullable: true),
                    NPWP = table.Column<string>(type: "varchar(128)", nullable: true),
                    TermCode = table.Column<string>(type: "varchar(8)", nullable: true),
                    TermName = table.Column<string>(type: "varchar(200)", nullable: true),
                    Remit = table.Column<string>(type: "varchar(512)", nullable: true),
                    TotalNetAmount = table.Column<decimal>(type: "decimal(21,4)", nullable: true),
                    TotalTaxAmount = table.Column<decimal>(type: "decimal(21,4)", nullable: true),
                    TotalGrossAmount = table.Column<decimal>(type: "decimal(21,4)", nullable: true),
                    fgPrint = table.Column<int>(type: "int", nullable: true),
                    Note = table.Column<string>(type: "varchar(512)", nullable: true),
                    ItemNote = table.Column<string>(type: "varchar(512)", nullable: true),
                    PLFinalDest = table.Column<string>(type: "varchar(512)", nullable: true),
                    PLFinalDestAdress = table.Column<string>(type: "varchar(512)", nullable: true),
                    PLTKIng = table.Column<string>(type: "varchar(512)", nullable: true),
                    PLTKIngAddress = table.Column<string>(type: "varchar(512)", nullable: true),
                    processDateTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_P_CustInvoice", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "P_CustInvoiceItem",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RawID = table.Column<int>(type: "int", nullable: false),
                    InvoiceID = table.Column<string>(type: "varchar(8)", nullable: true),
                    ItemDescription = table.Column<string>(type: "varchar(256)", nullable: true),
                    Quantity = table.Column<decimal>(type: "decimal(18,8)", nullable: true),
                    QuantityUnitCode = table.Column<string>(type: "varchar(16)", nullable: true),
                    unitPrice = table.Column<decimal>(type: "decimal(18,8)", nullable: true),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    processDateTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_P_CustInvoiceItem", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "P_CustMaster",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RawID = table.Column<int>(type: "int", nullable: false),
                    CompanyCode = table.Column<string>(type: "varchar(32)", nullable: false),
                    CompanyName = table.Column<string>(type: "varchar(128)", nullable: true),
                    NPWP = table.Column<string>(type: "varchar(64)", nullable: true),
                    FgActive = table.Column<int>(type: "int", nullable: true),
                    Address = table.Column<string>(type: "varchar(256)", nullable: true),
                    PhoneNumber1 = table.Column<string>(type: "varchar(32)", nullable: true),
                    PhoneNumber2 = table.Column<string>(type: "varchar(32)", nullable: true),
                    Email = table.Column<string>(type: "varchar(128)", nullable: true),
                    DiscountTerm = table.Column<string>(type: "varchar(16)", nullable: true),
                    DiscountText = table.Column<string>(type: "varchar(32)", nullable: true),
                    BankCode = table.Column<string>(type: "varchar(128)", nullable: true),
                    BankName = table.Column<string>(type: "varchar(128)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    processDateTime = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_P_CustMaster", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "PLContainer",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChartOfAccountsItemCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChartOfAccountsItemCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocalCurrencyAmount = table.Column<float>(type: "real", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PLContainer", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "SalesContainer",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JournalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SetofBooks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Item_FormattedID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CancellationDocumentIndicator = table.Column<bool>(type: "bit", nullable: true),
                    TypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostingDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExRate = table.Column<decimal>(type: "decimal(18,14)", nullable: true),
                    TaxRate = table.Column<decimal>(type: "decimal(18,14)", nullable: true),
                    ObjectNodeTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountingClosingStepCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CompanyUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FiscalYearID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FiscalYearID1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ID2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OriginalEntryDocumentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OriginalEntryDocumentLegalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OriginalEntryDocumentLegalIDTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OriginalEntryDocumentLegalIDTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OriginalEntryDocumentPartnerID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreationIdentityUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastChangeIdentityUUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastChangeDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UUID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OriginalEntryDocumentCreationIdentityUUID = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesContainer", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "SalesItem",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParentObjectID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChartOfAccountsCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChartOfAccountsCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChartOfAccountsItemCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChartOfAccountsItemCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ObjectTypeCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ObjectTypeCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValuationQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    unitCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    unitCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LineItemCurrencyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    currencyCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    currencyCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AmountUSD = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalAmountUSD = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    VAT = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AverageTotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LocalCurrencyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    InternalID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DebitCreditCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DebitCreditCodeText = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesItem", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Signature",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name_Signature = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Signature", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tbBank",
                columns: table => new
                {
                    BankCode = table.Column<string>(type: "varchar(5)", nullable: false),
                    BankName = table.Column<string>(type: "varchar(60)", nullable: true),
                    FgActive = table.Column<string>(type: "varchar(1)", nullable: true),
                    UserID = table.Column<string>(type: "varchar(30)", nullable: false),
                    UserDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: false, computedColumnSql: "getutcdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbBank", x => x.BankCode);
                });

            migrationBuilder.CreateTable(
                name: "tbCombo",
                columns: table => new
                {
                    ComboCode = table.Column<string>(type: "varchar(5)", nullable: false),
                    ComboName = table.Column<string>(type: "varchar(60)", nullable: true),
                    ComboDisplay = table.Column<string>(type: "varchar(100)", nullable: true),
                    FgActive = table.Column<string>(type: "varchar(1)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbCombo", x => x.ComboCode);
                });

            migrationBuilder.CreateTable(
                name: "tbCompany",
                columns: table => new
                {
                    CompanyCode = table.Column<string>(type: "varchar(5)", nullable: false),
                    CompanyName = table.Column<string>(type: "varchar(100)", nullable: true),
                    Address1 = table.Column<string>(type: "varchar(100)", nullable: true),
                    Address2 = table.Column<string>(type: "varchar(100)", nullable: true),
                    City = table.Column<string>(type: "varchar(40)", nullable: true),
                    Country = table.Column<string>(type: "varchar(30)", nullable: true),
                    PostCode = table.Column<string>(type: "varchar(5)", nullable: true),
                    Phone = table.Column<string>(type: "varchar(40)", nullable: true),
                    Fax = table.Column<string>(type: "varchar(40)", nullable: true),
                    Email = table.Column<string>(type: "varchar(40)", nullable: true),
                    Web = table.Column<string>(type: "varchar(40)", nullable: true),
                    NPWP = table.Column<string>(type: "varchar(25)", nullable: true),
                    BranchAddress1 = table.Column<string>(type: "varchar(100)", nullable: true),
                    BranchAddress2 = table.Column<string>(type: "varchar(100)", nullable: true),
                    BranchCity = table.Column<string>(type: "varchar(40)", nullable: true),
                    BranchCountry = table.Column<string>(type: "varchar(30)", nullable: true),
                    BranchPostCode = table.Column<string>(type: "varchar(5)", nullable: true),
                    BranchPhone = table.Column<string>(type: "varchar(40)", nullable: true),
                    BranchFax = table.Column<string>(type: "varchar(40)", nullable: true),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: false, computedColumnSql: "getutcdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbCompany", x => x.CompanyCode);
                });

            migrationBuilder.CreateTable(
                name: "tbPayType",
                columns: table => new
                {
                    PayCode = table.Column<string>(type: "varchar(5)", nullable: false),
                    PayName = table.Column<string>(type: "varchar(50)", nullable: true),
                    CurrCode = table.Column<string>(type: "varchar(5)", nullable: true),
                    Bank = table.Column<string>(type: "varchar(5)", nullable: true),
                    NoRekening = table.Column<string>(type: "varchar(20)", nullable: true),
                    NamaRekening = table.Column<string>(type: "varchar(40)", nullable: true),
                    BankBranch = table.Column<string>(type: "varchar(50)", nullable: true),
                    BankAddr = table.Column<string>(type: "varchar(150)", nullable: true),
                    FgNotes = table.Column<string>(type: "varchar(40)", nullable: true),
                    UserID = table.Column<string>(type: "varchar(30)", nullable: true),
                    UserDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: false, computedColumnSql: "getutcdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbPayType", x => x.PayCode);
                });

            migrationBuilder.CreateTable(
                name: "tbTermDt",
                columns: table => new
                {
                    TermCode = table.Column<string>(type: "varchar(8)", nullable: false),
                    Period = table.Column<int>(type: "int", nullable: true),
                    TypeRange = table.Column<string>(type: "varchar(10)", nullable: true),
                    XRange = table.Column<int>(type: "int", nullable: true),
                    Percentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PPn = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: false, computedColumnSql: "getutcdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbTermDt", x => x.TermCode);
                });

            migrationBuilder.CreateTable(
                name: "tbTermHd",
                columns: table => new
                {
                    TermCode = table.Column<string>(type: "varchar(8)", nullable: false),
                    TermName = table.Column<string>(type: "varchar(200)", nullable: true),
                    TypeRange = table.Column<string>(type: "varchar(10)", nullable: true),
                    XPeriod = table.Column<int>(type: "int", nullable: true),
                    XRange = table.Column<int>(type: "int", nullable: true),
                    Condition = table.Column<string>(type: "varchar(20)", nullable: true),
                    AddDay = table.Column<int>(type: "int", nullable: true),
                    UserID = table.Column<string>(type: "varchar(30)", nullable: true),
                    UserDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: false, computedColumnSql: "getutcdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbTermHd", x => x.TermCode);
                });

            migrationBuilder.CreateTable(
                name: "tbUsers",
                columns: table => new
                {
                    IdUser = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<string>(type: "nvarchar(15)", nullable: false),
                    NameUser = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(30)", nullable: false),
                    stLevel = table.Column<string>(type: "nvarchar(10)", nullable: false),
                    Passwd = table.Column<string>(type: "nvarchar(128)", nullable: false),
                    wPlace = table.Column<string>(type: "varchar(5)", nullable: false),
                    FgActive = table.Column<string>(type: "nvarchar(1)", nullable: false),
                    DateModified = table.Column<DateTime>(type: "datetime2", nullable: false, computedColumnSql: "getutcdate()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbUsers", x => x.IdUser);
                });

            migrationBuilder.CreateTable(
                name: "uomMapping",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SAP_UOM = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SAP_Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    USER_UOM = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    edited_by = table.Column<string>(type: "nvarchar(15)", nullable: false),
                    Last_Modified = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_uomMapping", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_P_CustMaster_RawID",
                table: "P_CustMaster",
                column: "RawID",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustInvoice");

            migrationBuilder.DropTable(
                name: "CustInvoiceItem");

            migrationBuilder.DropTable(
                name: "CustMaster");

            migrationBuilder.DropTable(
                name: "DeliveryNote");

            migrationBuilder.DropTable(
                name: "DeliveryNoteItem");

            migrationBuilder.DropTable(
                name: "DeliveryNoteMaterialDetail");

            migrationBuilder.DropTable(
                name: "GroupMapping");

            migrationBuilder.DropTable(
                name: "Invoice_Bank");

            migrationBuilder.DropTable(
                name: "Invoice_Header");

            migrationBuilder.DropTable(
                name: "P_CustInvoice");

            migrationBuilder.DropTable(
                name: "P_CustInvoiceItem");

            migrationBuilder.DropTable(
                name: "P_CustMaster");

            migrationBuilder.DropTable(
                name: "PLContainer");

            migrationBuilder.DropTable(
                name: "SalesContainer");

            migrationBuilder.DropTable(
                name: "SalesItem");

            migrationBuilder.DropTable(
                name: "Signature");

            migrationBuilder.DropTable(
                name: "tbBank");

            migrationBuilder.DropTable(
                name: "tbCombo");

            migrationBuilder.DropTable(
                name: "tbCompany");

            migrationBuilder.DropTable(
                name: "tbPayType");

            migrationBuilder.DropTable(
                name: "tbTermDt");

            migrationBuilder.DropTable(
                name: "tbTermHd");

            migrationBuilder.DropTable(
                name: "tbUsers");

            migrationBuilder.DropTable(
                name: "uomMapping");
        }
    }
}
