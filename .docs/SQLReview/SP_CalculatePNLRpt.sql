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
-- Author:		Bravura
-- Create date: Dec 23, 2024
-- Description:	Calculate Monthly Profit and lost 
--				for prev and this month movement
--				Using 3 param, fiscal month, year, and a multipplier
--				Multiplier for starting fiscal year = 0;
--				otherwise its 1		
-- =============================================
CREATE OR ALTER PROCEDURE SP_RptPNL_CalculatePerFiscalPeriod 
	-- Add the parameters for the stored procedure here
	@FiscalPeriod int,					-- Month
	@FiscalYear int,					-- Year
	@multiplier int = 1					-- Multiplier
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @prevMult int = 1;
	DECLARE @prevPeriod int = -1;

	-- Calculate	prevMult(Previous Month Multiplier)
	--				prevPeriod(Previous Month -> int)
	IF (@FiscalPeriod - 1 )= 0 
		BEGIN
			SELECT @prevMult = 0;
			SELECT @prevPeriod = 1;
		END
	ELSE 
		BEGIN
			SELECT @prevMult = 1;
			SELECT @prevPeriod = @FiscalPeriod - 1;
		END

	-- CurrentMonth
	SELECT	 
			97 AS FiscalPeriod,
			FiscalYear,
			GLCode,
			(SUBSTRING(GLCode, 1,4))AS GLGroup,
			MIN(currencyCode) AS currencyCode,
			MIN(GLText) AS GLText,
			SUM(currencyAmount) * @multiplier  AS periodBalance,
			'Currently' AS CalculationPosition
	FROM	 [dbo].[tbPNLReport] AS tPR
	WHERE	 tPR.FiscalPeriod = @FiscalPeriod
	AND		 tPR.FiscalYear = @FiscalYear
	GROUP BY GLCode,FiscalPeriod,FiscalYear


	UNION 
	-- Year to Previous  Month 
	SELECT	 
			98 AS FiscalPeriod,
			FiscalYear,
			GLCode,
			(SUBSTRING(GLCode, 1,4))AS GLGroup,
			MIN(currencyCode) AS currencyCode,
			MIN(GLText) AS GLText,
			SUM(currencyAmount) * @prevMult  AS periodBalance,
			'YearToPrevious' AS CalculationPosition
	FROM	 [dbo].[tbPNLReport] AS tPR
	WHERE	 tPR.FiscalPeriod <= @prevPeriod
	AND		 tPR.FiscalYear = @FiscalYear
	GROUP BY GLCode,FiscalYear

	UNION 
	-- Year To Date
	SELECT	 
			99 AS FiscalPeriod,
			FiscalYear,
			GLCode,
			(SUBSTRING(GLCode, 1,4))AS GLGroup,
			MIN(currencyCode) AS currencyCode,
			MIN(GLText) AS GLText,
			SUM(currencyAmount) * @multiplier  AS periodBalance,
			'YearToDate' AS CalculationPosition
	FROM	 [dbo].[tbPNLReport] AS tPR
	WHERE	 tPR.FiscalPeriod <= @FiscalPeriod
	AND		 tPR.FiscalYear = @FiscalYear
	GROUP BY GLCode,FiscalYear
END
GO
