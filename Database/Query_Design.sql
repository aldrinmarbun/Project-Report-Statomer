
select * from dbo.CustInvoiceItem;

go

Select * from CustMaster; 

go
Select * from CustMaster; 
Select * from dbo.CustInvoice;
go

SELECT *
FROM   INFORMATION_SCHEMA.COLUMNS as c
WHERE  c.TABLE_NAME = 'CustInvoice';



go

CREATE VIEW U_Invoice AS 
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

CREATE OR ALTER VIEW U_Invoice AS 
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
select * from U_Invoice ORDER BY "InvoiceDate" DESC;

GO


select		ID,
			InternalID as "InternalID",
			LastchangeDate as "LastChangeDate",
			dcm.BusinessPartnerFormattedName as "BussinessPartnerName",
			dcm.tn_TaxNumberID as "NPWP",

FROM		dbo.CustMaster as dcm;

		
