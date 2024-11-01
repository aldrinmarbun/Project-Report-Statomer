DECLARE @FromDate DateTime2 = CONVERT(datetime2, '2024/03/01')
DECLARE @ToDateCalibrated DateTime2 = CONVERT(datetime2, '2024/07/11')

SELECT *
FROM			(SELECT		
						--*,
						PCI.InvoiceID,
						PCI.InvoiceDate,
						PCII.TotalPrice AS "TotalPriceIDR",
						PCII.TotalPrice * PCI.exchangeRate AS "TotalPriceUSD",
						PCII.Quantity,
						(SELECT	USER_UOM From uomMapping WHERE SAP_UOM = PCII.QuantityUnitCode) AS UnitCode,
						PCII.unitPrice AS "unitPriceIDR",
						PCII.unitPrice * PCI.exchangeRate AS "unitPriceUSD",
						CASE
						WHEN PCII.InvoiceID IN ( SELECT   	 [InvoiceID]
												 FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
												 WHERE       PCI.InvoiceDate >= @FromDate   
												 AND		 PCI.InvoiceDate < @ToDateCalibrated
												 AND		 PCI.TermName IN (SELECT [ComboDisplay] FROM dbo.tbCombo WHERE ComboCode LIKE '71%' AND FgActive = 'y'))
						THEN 'Cash'
						ELSE 'Credit'
						END AS PaymentType
			FROM		dbo.P_CustInvoiceItem AS PCII
			JOIN		dbo.P_CustInvoice AS PCI
			ON			PCI.InvoiceID = PCII.InvoiceID
			WHERE		PCI.InvoiceDate BETWEEN @FromDate AND @ToDateCalibrated) AS T
ORDER BY T.UnitCode



GO




SELECT
			T.PaymentType,
			SUM(TotalPriceIDR) AS "TotalPriceIDR", 
			SUM(TotalPriceUSD) AS "TotalPriceUSD",
			SUM(Quantity) AS "TotalQuantity",
			MAX(UnitCode) AS "UnitCode",
			AVG(unitPriceIDR) AS "UnitPriceIDR",
			AVG(unitPriceUSD) AS "UnitPriceUSD"
FROM		(SELECT		
						--*,
						PCII.TotalPrice AS "TotalPriceIDR",
						PCII.TotalPrice * PCI.exchangeRate AS "TotalPriceUSD",
						PCII.Quantity,
						(SELECT	USER_UOM From uomMapping WHERE SAP_UOM = PCII.QuantityUnitCode) AS UnitCode,
						PCII.unitPrice AS "unitPriceIDR",
						PCII.unitPrice * PCI.exchangeRate AS "unitPriceUSD",
						CASE
						WHEN PCII.InvoiceID IN ( SELECT   	 [InvoiceID]
												 FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
												 WHERE       PCI.InvoiceDate >= @FromDate   
												 AND		 PCI.InvoiceDate < @ToDateCalibrated
												 AND		 PCI.TermName IN (SELECT [ComboDisplay] FROM dbo.tbCombo WHERE ComboCode LIKE '71%' AND FgActive = 'y'))
						THEN 'Cash'
						ELSE 'Credit'
						END AS PaymentType
			FROM		dbo.P_CustInvoiceItem AS PCII
			JOIN		dbo.P_CustInvoice AS PCI
			ON			PCI.InvoiceID = PCII.InvoiceID
			WHERE		PCI.InvoiceDate >= @FromDate AND PCI.InvoiceDate < @ToDateCalibrated) AS T
GROUP BY	T.PaymentType;

go





--- Scratch
--UPtoDate
SELECT		
			--*,
			PCII.Quantity,
			PCII.unitPrice AS "unitPriceIDR",
			PCII.unitPrice * PCI.exchangeRate AS "unitPriceUSD",
			CASE
			WHEN PCII.InvoiceID IN ( SELECT   	 [InvoiceID]
									 FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
									 WHERE       PCI.InvoiceDate >= @FromDate   
									 AND		 PCI.InvoiceDate < @ToDateCalibrated
									 AND		 PCI.TermName IN (SELECT [ComboDisplay] FROM dbo.tbCombo WHERE ComboCode LIKE '71%' AND FgActive = 'y'))
			THEN 'Cash'
			ELSE 'Credit'
			END AS PaymentType
FROM		dbo.P_CustInvoiceItem AS PCII
JOIN		dbo.P_CustInvoice AS PCI
ON			PCI.InvoiceID = PCII.InvoiceID
WHERE		PCI.InvoiceDate BETWEEN @FromDate AND @ToDateCalibrated;

-- V
SELECT		*,
								CASE
								WHEN PCII.InvoiceID IN ( SELECT   	 [InvoiceID]
														 FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
														 WHERE       PCI.InvoiceDate >= @FromDate   
														 AND		 PCI.InvoiceDate < @ToDateCalibrated
														 AND		 PCI.TermName IN (SELECT [ComboDisplay] FROM dbo.tbCombo WHERE ComboCode LIKE '71%' AND FgActive = 'y'))
								THEN 'Cash'
								ELSE 'Credit'
								END AS PaymentType
					 FROM		dbo.P_CustInvoiceItem AS PCII
					 WHERE     PCII.InvoiceID IN ( SELECT   	[InvoiceID]
												   FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
											       WHERE       PCI.InvoiceDate >= @FromDate    
												   AND			PCI.InvoiceDate < @ToDateCalibrated )




SELECT	T.PaymentType,
        SUM(T.TotalNetAmount) AS TotalNetAmount,
		SUM(T.TotalTaxAmount) AS TotalTaxAmount,
		SUM(T.TotalGrossAmount) AS TotalGrossAmount,
		SUM(T.TotalNetAmount * T.exchangeRate) AS TotalNetAmountUSD,
		SUM(T.TotalTaxAmount * T.exchangeRate) AS TotalTaxAmountUSD,
		SUM(T.TotalGrossAmount * T.exchangeRate) AS TotalGrossAmountUSD,
		SUM(T.TotalNetAmount) / AVG(T2.Quantity) AS AVGIDR,
		SUM(T.TotalNetAmount * T.exchangeRate) / AVG(T2.Quantity) AS "AVGUSD"
FROM	(SELECT [InvoiceID]
			   ,[TotalNetAmount]
			   ,[TotalTaxAmount]
			   ,[TotalGrossAmount]
			   ,[exchangeRate]
			   ,CASE
			    WHEN PCI.TermName IN (SELECT [ComboDisplay] FROM dbo.tbCombo WHERE ComboCode LIKE '71%' AND FgActive = 'y') 
				THEN 'Cash'
			    ELSE 'Credit'
			    END AS [PaymentType]
		  FROM [Report.Data].[dbo].[P_CustInvoice] AS PCI
		  WHERE PCI.InvoiceDate >= @FromDate   
				AND
				PCI.InvoiceDate < @ToDateCalibrated
		  ) AS T
JOIN     (SELECT		PaymentType , 
						SUM(Quantity) AS "Quantity"
		  FROM		(SELECT		*,
								CASE
								WHEN PCII.InvoiceID IN ( SELECT   	 [InvoiceID]
														 FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
														 WHERE       PCI.InvoiceDate >= @FromDate   
														 AND		 PCI.InvoiceDate < @ToDateCalibrated
														 AND		 PCI.TermName IN (SELECT [ComboDisplay] FROM dbo.tbCombo WHERE ComboCode LIKE '71%' AND FgActive = 'y'))
								THEN 'Cash'
								ELSE 'Credit'
								END AS PaymentType
					 FROM		dbo.P_CustInvoiceItem AS PCII
					 WHERE     PCII.InvoiceID IN ( SELECT   	[InvoiceID]
												   FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
											       WHERE       PCI.InvoiceDate >= @FromDate    
												   AND			PCI.InvoiceDate < @ToDateCalibrated )
						) AS T
			GROUP BY T.PaymentType
		)
AS T2 ON T.PaymentType = T2.PaymentType
GROUP BY [T].[PaymentType];