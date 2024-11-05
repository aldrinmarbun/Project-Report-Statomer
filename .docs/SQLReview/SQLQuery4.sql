-- ================================================
-- Template generated from Template Explorer using:
-- Create Procedure (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- This block of comments will not be included in
-- the definition of the procedure.
-- ================================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Admin@Bravura
-- Create date: 11/01/2024
-- Description:	Calculate How Much of each Company buy Spesific Mateial Group
--				For Spesific Time Window
-- =============================================
CREATE OR ALTER PROCEDURE SP_CalculateSalesDetail
	-- Add the parameters for the stored procedure here
	@DateStart datetime2,
	@DateEnd datetime2, --Inclusive
	@CustomerID varchar(64),
	@MatGroup varchar(64)


AS
BEGIN
	DECLARE @MaterialGroup varchar(64),
			@TotalQuantity decimal(18, 8),
			@UnitCode varchar(64),
			@AvgPriceLocal decimal(18, 8),
			@AvgPriceForex decimal(18, 8),
			@TotalPriceLocal decimal(18, 2),
			@TotalPriceForex decimal(18, 8)
 	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	--SELECT <@Param1, sysname, @p1>, <@Param2, sysname, @p2>

	SELECT			
					--*,
					CASE 
					WHEN 
					Min(TGM.MaterialGroup) IS NULL THEN 'PVC OFF-Grade'
					ELSE Min(TGM.MaterialGroup)
					END AS MaterialGroup,
					SUM(Quantity) AS "TotalQuantity",
					(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = MIN(QuantityUnitCode)) AS UnitCode,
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
END
GO
