SELECT * FROM P_CustInvoiceItem
SELECT * FROM P_CustInvoice WHERE InvoiceID =  '2074'

SELECT * FROM tbProductGroupMaster
DECLARE @DateStart datetime2 = CONVERT(datetime2, '2024/04/01')
DECLARE @DateEnd   datetime2 = CONVERT(datetime2, '2024/04/30')


SELECT	 
		 *,	
		 CustomerName,
		 CurrencyCode AS CurrCode
FROM	 P_CustInvoice
WHERE	 P_CustInvoice.InvoiceDate >= @DateStart 
AND		 P_CustInvoice.InvoiceDate < DATEADD("D",1,@DateEnd)
--GROUP BY P_CustInvoice.CustomerName


go 
SELECT * FROM P_CustInvoiceItem

DECLARE @DateStart datetime2 = CONVERT(datetime2, '2024/04/01')
DECLARE @DateEnd   datetime2 = CONVERT(datetime2, '2024/04/30')
SELECT	 PCI1.CustomerName,
		 MIN(PCI1.CustomerID) AS CustomerID,
		 MIN(CurrencyCode) AS CurrCode,
		 (SELECT SUM(PCII0.Quantity) FROM P_CustInvoiceItem AS PCII0 WHERE PCII0.InvoiceID IN (SELECT InvoiceID FROM P_CustInvoice AS PCI0 WHERE PCI0.InvoiceDate >= @DateStart AND PCI0.InvoiceDate < DATEADD("D",1,@DateEnd) AND PCI1.CustomerName = PCI0.CustomerName)) AS TotalQty
FROM	 P_CustInvoice AS PCI1
WHERE	 PCI1.InvoiceDate >= @DateStart 
AND		 PCI1.InvoiceDate < DATEADD("D",1,@DateEnd)
GROUP BY PCI1.CustomerName

--ORDER BY P_CustInvoice.InvoiceDate

GO

DECLARE @DateStart datetime2 = CONVERT(datetime2, '2024/07/01')
DECLARE @DateEnd   datetime2 = CONVERT(datetime2, '2024/07/31')
DECLARE @CustomerID varchar(64) = 'PLN-CL01'  --
DECLARE @MatGroup varchar(64) = 'STM-65'


SELECT			
				MaterialGroup,
				SUM(Quantity) AS "TotalQuantity",
				(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = MIN(QuantityUnitCode)) AS unitCode,
				SUM(PCII.TotalPrice) / SUM(Quantity) AS "AvgPriceLocal",
				SUM(PCII.TotalPrice * PCI.exchangeRate) / SUM(Quantity) AS "AvgPriceForex",
				SUM(PCII.TotalPrice) AS "TotalPriceLocal",
				SUM(PCII.TotalPrice * PCI.exchangeRate) AS "TotalPriceForex"
				--COUNT(DISTINCT(InvoiceID))
FROM			P_CustInvoiceItem AS PCII
LEFT JOIN		tbProductGroupMaster AS TGM
ON				TGM.MaterialID = PCII.MaterialID
JOIN			P_CustInvoice AS PCI
ON				PCII.InvoiceID = PCI.InvoiceID
WHERE			PCII.InvoiceID IN (SELECT  
											--*,
											InvoiceID
									FROM	P_CustInvoice
									WHERE   CustomerID = @CustomerID
									AND		InvoiceDate >= @DateStart
									AND		InvoiceDate < DATEADD("D",1,@DateEnd))
AND				LOWER(PCII.ItemDescription) NOT LIKE '%lease%'
GROUP BY		MaterialGroup
HAVING			MaterialGroup = @MatGroup;



go
SELECT  
		--*,
		InvoiceID
FROM	P_CustInvoice
WHERE   CustomerID = 'MPM-CL01'
AND		InvoiceDate >= @DateStart
AND		InvoiceDate < DATEADD("D",1,@DateEnd)







--- Sketch Get MatGroup Sales Detail
--- Note : OffGrade -> MaterialGroup = NULL
---    AND Not Lease
DECLARE @DateStart datetime2 = CONVERT(datetime2, '2024/07/01')
DECLARE @DateEnd   datetime2 = CONVERT(datetime2, '2024/07/31')
DECLARE @CustomerID varchar(64) = 'PLN-CL01'
DECLARE @MatGroup varchar(64) = 'PR-1000' 
-- 'AJL-CL01'
-- PLN-CL01
SELECT			
				--*,
				CASE 
				WHEN 
				Min(TGM.MaterialGroup) IS NULL THEN 'PVC OFF-Grade'
				ELSE Min(TGM.MaterialGroup)
				END AS MaterialGroup,
				SUM(Quantity) AS "TotalQuantity",
				(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = MIN(QuantityUnitCode)) AS unitCode,
				SUM(PCII.TotalPrice) / SUM(Quantity) AS "AvgPriceLocal",
				SUM(PCII.TotalPrice * PCI.exchangeRate) / SUM(Quantity) AS "AvgPriceForex",
				SUM(PCII.TotalPrice) AS "TotalPriceLocal",
				SUM(PCII.TotalPrice * PCI.exchangeRate) AS "TotalPriceForex"
FROM			P_CustInvoiceItem AS PCII
LEFT JOIN		tbProductGroupMaster AS TGM
ON				TGM.MaterialID = PCII.MaterialID
JOIN			P_CustInvoice AS PCI
ON				PCII.InvoiceID = PCI.InvoiceID
WHERE			PCII.InvoiceID IN (	SELECT	InvoiceID 
									FROM	P_CustInvoice AS PCI 
									WHERE	PCI.CustomerID = @CustomerID 
									AND		InvoiceDate >= @DateStart
									AND		InvoiceDate < DATEADD("D",1,@DateEnd))
AND				LOWER(PCII.ItemDescription) NOT LIKE '%lease%'
GROUP BY		MaterialGroup
HAVING			MaterialGroup = @MatGroup;
									

SELECT			
				MaterialGroup,
				SUM(Quantity) AS "TotalQuantity",
				(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = MIN(QuantityUnitCode)) AS unitCode,
				SUM(PCII.TotalPrice) / SUM(Quantity) AS "AvgPriceLocal",
				SUM(PCII.TotalPrice * PCI.exchangeRate) / SUM(Quantity) AS "AvgPriceForex",
				SUM(PCII.TotalPrice) AS "TotalPriceLocal",
				SUM(PCII.TotalPrice * PCI.exchangeRate) AS "TotalPriceForex"
				--COUNT(DISTINCT(InvoiceID))
FROM			P_CustInvoiceItem AS PCII
LEFT JOIN		tbProductGroupMaster AS TGM
ON				TGM.MaterialID = PCII.MaterialID
JOIN			P_CustInvoice AS PCI
ON				PCII.InvoiceID = PCI.InvoiceID
WHERE			PCII.InvoiceID IN (SELECT  
											--*,
											InvoiceID
									FROM	P_CustInvoice
									WHERE   CustomerID = @CustomerID
									AND		InvoiceDate >= @DateStart
									AND		InvoiceDate < DATEADD("D",1,@DateEnd))

GROUP BY		MaterialGroup
HAVING			MaterialGroup = @MatGroup;
