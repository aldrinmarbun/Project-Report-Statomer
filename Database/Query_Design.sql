
select * from dbo.CustInvoiceItem;

go

Select * from CustMaster; 

go
Select * from CustMaster; 
Select * from dbo.CustInvoice;
Select * from dbo.CustInvoiceItem;
go

SELECT *
FROM   INFORMATION_SCHEMA.COLUMNS as c
WHERE  c.TABLE_NAME = 'CustInvoice';



go

CREATE OR ALTER VIEW V_Invoice AS 
SELECT	dci.ID AS "ID",
		CONVERT(int, dci.InvID) AS "InvoiceID",
		dci.Date AS "InvoiceDate",
		dci.ip2_FormattedName AS "custName",
		dci.ip2_FormattedPostalAddressDescription AS "custAdress",
		dcm.tn_TaxNumberID AS "NPWP",
		dci.TotalNetAmount AS "TotalInvoice",
		dci.TotalTaxAmount AS "VAT",
		dci.TotalGrossAmount AS "GrandTotal",
		dci.cdt_PaymentTermsCode AS "paymentTermCode",
		dci.cdt_PaymentTermsCodeText AS "paymentTerm",
		dci.ip3_FormattedName AS "PLTKINGName",
		dci.ip3_FormattedPostalAddressDescription AS "PPLTKINGAdress",
		dci.ip_FormattedName AS "PLFinalDestName",
		dci.ip_FormattedPostalAddressDescription AS "PLFinalDestAdress"

FROM	dbo.CustInvoice as dci
RIGHT JOIN    dbo.CustMaster as dcm 
ON		(dci.ip_PartyID = dcm.InternalID);

GO
select * from V_Invoice ORDER BY "InvoiceDate" DESC;

GO

CREATE OR ALTER VIEW V_CustMaster AS
select		ID,
			InternalID as "InternalID",
			LastchangeDate as "LastChangeDate",
			dcm.BusinessPartnerFormattedName as "BussinessPartnerName",
			dcm.tn_TaxNumberID as "NPWP"
FROM		dbo.CustMaster as dcm;
GO

select * from V_CustMaster;

GO

CREATE OR ALTER VIEW V_InvoiceItem AS
SELECT	
	dcii.ID,
	dcii.Item_InvID AS "Invoice_ID",
	dcii.Item_Description AS "ItemDesc",
	dcii.Item_Quantity AS "Quantity",
	dcii.Item_QuantityUnitCode AS "UnitMeasurement",
<<<<<<< HEAD
<<<<<<< HEAD
	dcii.ItemMP_DecimalValue AS "unitPrice",
	dcii.ItemMP_CalculatedAmount AS "totalPrice"
=======
	dcii.ItemMP_DecimalValue AS "unitPrice"
>>>>>>> fd63e6b (View Invoice Progress - 1.0)
=======
	dcii.ItemMP_DecimalValue AS "unitPrice"
>>>>>>> afedf54b72fbf2d5775374cf5f74dfb0174538c6


FROM		dbo.CustInvoiceItem AS dcii
JOIN		dbo.CustInvoice AS dci
ON			(dcii.Item_InvID = dci.InvID);


GO

select * from V_InvoiceItem;

GO

Select *
FROM dbo.tbCompany;

		


go

SELECT	dci.ID AS "ID",
		CONVERT(int, dci.InvID) AS "InvoiceID",
		dci.Date AS "InvoiceDate",
		dci.ip2_FormattedName AS "custName",
		dci.ip2_FormattedPostalAddressDescription AS "custAdress",
		dci.TotalNetAmount AS "TotalInvoice",
		dci.TotalTaxAmount AS "VAT",
		dci.TotalGrossAmount AS "GrandTotal",
		dci.cdt_PaymentTermsCode AS "paymentTermCode",
		dci.cdt_PaymentTermsCodeText AS "paymentTerm",
		dci.ip3_FormattedName AS "PLTKINGName",
		dci.ip3_FormattedPostalAddressDescription AS "PPLTKINGAdress",
		dci.ip_FormattedName AS "PLFinalDestName",
		dci.ip_FormattedPostalAddressDescription AS "PLFinalDestAdress"

FROM	dbo.CustInvoice AS dci
LEFT JOIN (	SELECT	dcm2.InternalID, dcm2.tn_TaxNumberID 
			FROM	dbo.CustMaster as dcm2 
			WHERE   (ip_PartyID = dcm2.InternalID)) AS dcm
ON			(dcm.InternalID = dci.ip_PartyID);

GO
;
SELECT * from CustMaster WHERE ObjectID = ObjectID;
go
CREATE OR ALTER VIEW V_CustMaster_Slim AS
SELECT 
			dcm.ID AS "ID",
			dcm.InternalID AS "CompanyCode",
			dcm.BusinessPartnerFormattedName AS "Company Name",
			dcm.tn_TaxNumberID AS "NPWP",
			CASE 
				WHEN (dcm.LifeCycleStatusCode = '2') THEN 1
				WHEN (dcm.LifeCycleStatusCode = '4') THEN 0
				ELSE 999
			END AS "FgActive",
			dcm.aiPostalAddress_StreetName + ' ' +
			CASE
				WHEN (dcm.aiPostalAddress_StreetSuffixName = '-') THEN ''
				ELSE  dcm.aiPostalAddress_StreetSuffixName
			END + ', ' +
			dcm.aiPostalAddress_StreetPostalCode + ', ' +
			dcm.aiPostalAddress_CityName AS "Address",
			
			dcm.aiConventionalPhone_FormattedNumberDescription AS "PhoneNumber1",
			dcm.aiFacsimile_FormattedNumberDescription AS "PhoneNumber2",
			dcm.aiEmail_NormalisedURI AS "Email",
			dcm.sa_CashDiscountTermsCode AS "DiscountTerm",
			dcm.sa_CashDiscountTermsCodeText AS "DiscountText",

			dcm.CreationDateTime AS "CreationDate",
			dcm.LastchangeDate AS "DateModified"

FROM		dbo.CustMaster AS dcm

;



GO


select * from V_CustMaster_Slim;

go

SELECT * 
FROM   INFORMATION_SCHEMA.COLUMNS
WHERE  INFORMATION_SCHEMA.COLUMNS.TABLE_NAME = 'CustMaster';

go