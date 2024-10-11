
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
		dci.cdt_PaymentTermsCode AS "paymentTermCode",
		dci.cdt_PaymentTermsCodeText AS "paymentTerm",
		dci.ip3_FormattedName AS "PLTKINGName",
		dci.ip3_FormattedPostalAddressDescription AS "PPLTKINGAdress",
		dci.ip_FormattedName AS "PLFinalDestName",
		dci.ip_FormattedPostalAddressDescription AS "PLFinalDestAdress"


FROM	dbo.CustInvoice as dci
JOIN    dbo.CustMaster as dcm 
ON		(dci.ip_PartyID = dcm.aiCustomer_InternalID);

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
	dcii.ItemMP_DecimalValue AS "unitPrice",


FROM		dbo.CustInvoiceItem AS dcii
JOIN		dbo.CustInvoice AS dci
ON			(dcii.Item_InvID = dci.InvID);


GO

select * from V_InvoiceItem;

GO



		
