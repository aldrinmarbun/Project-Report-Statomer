-- Aggregate CashAmount
SELECT	T.PaymentType,
        SUM(T.TotalNetAmount) AS TotalNetAmount,
		SUM(T.TotalTaxAmount) AS TotalTaxAmount,
		SUM(T.TotalGrossAmount) AS TotalGrossAmount,
		SUM(T.TotalNetAmount * T.exchangeRate) AS TotalNetAmountUSD,
		SUM(T.TotalTaxAmount * T.exchangeRate) AS TotalTaxAmountUSD,
		SUM(T.TotalGrossAmount * T.exchangeRate) AS TotalGrossAmountUSD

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
		  WHERE PCI.InvoiceDate >= '2024/07/01'   
				AND
				PCI.InvoiceDate < '2024/08/01'
		  ) AS T
		  
GROUP BY [T].[PaymentType];



SELECT [ID]
      ,[RawID]
      ,[InvoiceID]
      ,[CustomerID]
      ,[InvoiceDate]
      ,[DueDate]
      ,[CustomerName]
      ,[CustomerAddress]
      ,[CurrencyCode]
      ,[NPWP]
      ,[TermCode]
      ,[TermName]
      ,[Remit]
      ,[TotalNetAmount]
      ,[TotalTaxAmount]
      ,[TotalGrossAmount]
      ,[fgPrint]
      ,[Note]
      ,[ItemNote]
      ,[PLFinalDest]
      ,[PLFinalDestAdress]
      ,[PLTKIng]
      ,[PLTKIngAddress]
      ,[processDateTime]
	  ,CASE
	   WHEN PCI.TermName IN ('Cash', 'Cash Before Delivery', 'Immediately') THEN 'Cash'
	   ELSE 'Credit'
	   END AS [PaymentType]
  FROM [Report.Data].[dbo].[P_CustInvoice] AS PCI
  WHERE PCI.InvoiceDate >= '2024/04/01'   
		AND
		PCI.InvoiceDate < '2024/05/01'


SELECT   	[InvoiceID]
FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
WHERE       PCI.InvoiceDate >= '2024/04/01'   
AND			PCI.InvoiceDate < '2024/05/01'
AND			PCI.TermName IN ('Cash', 'Cash Before Delivery', 'Immediately')


SELECT   	[InvoiceID]
FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
WHERE       PCI.InvoiceDate >= '2024/04/01'   
AND			PCI.InvoiceDate < '2024/05/01'
AND			PCI.TermName NOT IN ('Cash', 'Cash Before Delivery', 'Immediately')


SELECT   	[InvoiceID]
FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
WHERE       PCI.InvoiceDate >= '2024/04/01'   
AND			PCI.InvoiceDate < '2024/05/01'
ORDER BY	InvoiceID



SELECT		*,
			CASE
			WHEN PCII.InvoiceID IN ( SELECT   	 [InvoiceID]
									 FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
									 WHERE       PCI.InvoiceDate >= '2024/04/01'   
									 AND			PCI.InvoiceDate < '2024/05/01'
									 AND			PCI.TermName IN ('Cash', 'Cash Before Delivery', 'Immediately'))
			THEN 'Cash'
			ELSE 'Credit'
			END AS PaymentType
FROM		dbo.P_CustInvoiceItem AS PCII
WHERE       PCII.InvoiceID IN ( SELECT   	[InvoiceID]
								FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
								WHERE       PCI.InvoiceDate >= '2024/04/01'   
								AND			PCI.InvoiceDate < '2024/05/01' );


-- Aggragate Cash-Credit Quantity
SELECT		PaymentType , 
			SUM(Quantity) AS "Quantity"
FROM		(SELECT		*,
			            CASE
			            WHEN PCII.InvoiceID IN ( SELECT   	 [InvoiceID]
									             FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
									             WHERE       PCI.InvoiceDate >= '2024/07/01'   
									             AND		 PCI.InvoiceDate < '2024/08/01'
									             AND		 PCI.TermName IN (SELECT [ComboDisplay] FROM dbo.tbCombo WHERE ComboCode LIKE '71%' AND FgActive = 'y'))
			            THEN 'Cash'
			            ELSE 'Credit'
			            END AS PaymentType
              FROM		dbo.P_CustInvoiceItem AS PCII
              WHERE     PCII.InvoiceID IN ( SELECT   	[InvoiceID]
								            FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
								            WHERE       PCI.InvoiceDate >= '2024/07/01'   
								            AND			PCI.InvoiceDate < '2024/08/01' )
			) AS T
GROUP BY T.PaymentType;
go

-- ALL But Average
SELECT	T.PaymentType,
        SUM(T.TotalNetAmount) AS TotalNetAmount,
		SUM(T.TotalTaxAmount) AS TotalTaxAmount,
		SUM(T.TotalGrossAmount) AS TotalGrossAmount,
		SUM(T.TotalNetAmount * T.exchangeRate) AS TotalNetAmountUSD,
		SUM(T.TotalTaxAmount * T.exchangeRate) AS TotalTaxAmountUSD,
		SUM(T.TotalGrossAmount * T.exchangeRate) AS TotalGrossAmountUSD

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
		  WHERE PCI.InvoiceDate >= '2024/07/01'   
				AND
				PCI.InvoiceDate < '2024/08/01'
		  ) AS T
		  
GROUP BY [T].[PaymentType]
JOIN  (SELECT		PaymentType , 
	   SUM(Quantity) AS "Quantity"
       FROM				(SELECT		*,
			             CASE
			             WHEN PCII.InvoiceID IN ( SELECT   	 [InvoiceID]
									              FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
									              WHERE       PCI.InvoiceDate >= '2024/07/01'   
									              AND		 PCI.InvoiceDate < '2024/08/01'
									              AND		 PCI.TermName IN (SELECT [ComboDisplay] FROM dbo.tbCombo WHERE ComboCode LIKE '71%' AND FgActive = 'y'))
			             THEN 'Cash'
			             ELSE 'Credit'
			             END AS PaymentType
                         FROM		dbo.P_CustInvoiceItem AS PCII
                         WHERE     PCII.InvoiceID IN ( SELECT   	[InvoiceID]
								                       FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
								                       WHERE       PCI.InvoiceDate >= '2024/07/01'   
								                       AND			PCI.InvoiceDate < '2024/08/01' )
						) AS B
		GROUP BY B.PaymentType) AS T2
ON T2.PaymentType = T.PaymentType;

---

go
SELECT *

Select * from tbCombo






SELECT [ComboDisplay] FROM dbo.tbCombo WHERE ComboCode LIKE '71%' AND FgActive = 'y'


select * from dbo.P_CustInvoiceItem WHERE InvoiceID = '1485'

Select * from dbo.P_CustInvoice ORDER BY InvoiceDate;





SELECT	T.PaymentType,
        SUM(T.TotalNetAmount) AS TotalNetAmount,
		SUM(T.TotalTaxAmount) AS TotalTaxAmount,
		SUM(T.TotalGrossAmount) AS TotalGrossAmount,
		SUM(T.TotalNetAmount * T.exchangeRate) AS TotalNetAmountUSD,
		SUM(T.TotalTaxAmount * T.exchangeRate) AS TotalTaxAmountUSD,
		SUM(T.TotalGrossAmount * T.exchangeRate) AS TotalGrossAmountUSD,
		SUM(T2.Quantity) AS SUMQuantity,
		COUNT(*) AS COUNTT2, 
		AVG(T2.Quantity) AS AVGQUantity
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
		  WHERE PCI.InvoiceDate >= '2024/07/01'   
				AND
				PCI.InvoiceDate < '2024/08/01'
		  ) AS T
JOIN     (SELECT		PaymentType , 
						SUM(Quantity) AS "Quantity"
		  FROM		(SELECT		*,
								CASE
								WHEN PCII.InvoiceID IN ( SELECT   	 [InvoiceID]
														 FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
														 WHERE       PCI.InvoiceDate >= '2024/07/01'   
														 AND		 PCI.InvoiceDate < '2024/08/01'
														 AND		 PCI.TermName IN (SELECT [ComboDisplay] FROM dbo.tbCombo WHERE ComboCode LIKE '71%' AND FgActive = 'y'))
								THEN 'Cash'
								ELSE 'Credit'
								END AS PaymentType
					 FROM		dbo.P_CustInvoiceItem AS PCII
					 WHERE     PCII.InvoiceID IN ( SELECT   	[InvoiceID]
												   FROM        [Report.Data].[dbo].[P_CustInvoice] AS PCI
											       WHERE       PCI.InvoiceDate >= '2024/07/01'   
												   AND			PCI.InvoiceDate < '2024/08/01' )
						) AS T
			GROUP BY T.PaymentType
		)
AS T2 ON T.PaymentType = T2.PaymentType
GROUP BY [T].[PaymentType];


