-- ================================================
-- Template generated from Template Explorer using:
-- Create Scalar Function (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- This block of comments will not be included in
-- the definition of the function.
-- ================================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:			Admin@Bravura
-- Create date:		May 11, 2025
-- Description:		Calculate Interval between two DateTime
-- Behaviour  :
--					If any of the date null			-> null
--					Negative						-> null
--					Negative [Delay2]				-> 0
-- =============================================
CREATE OR ALTER FUNCTION SF_IntervalDate 
(
	-- Add the parameters for the function here
	@StartDateTime	datetime2(7),
	@EndDateTime	datetime2(7),
	@isDelay2		BIT = 0
)
RETURNS int
AS
BEGIN
	-- Discard Time data
	DECLARE @StartDate	Date = CAST(@StartDateTime AS date);
	DECLARE @EndDate	Date = CAST(@EndDateTime AS date);


	DECLARE @Result		INT	= 0;

	IF @StartDate IS NULL OR @EndDate IS NULL 
		BEGIN 
			SET @Result =  NULL;
		END
	ELSE
		BEGIN
		SET @Result = (DATEDIFF(DAY, @StartDate, @EndDate));
		
		SET @Result = (CASE
							WHEN @isDelay2 = 1 THEN 
								CASE 
									WHEN @Result < 0 THEN 0
									ELSE @Result
								END
							WHEN @Result < 0 THEN NULL
							ELSE @Result
							
		END); 

		
		END
	RETURN @Result;
	-- Return the result of the function
	--RETURN <@ResultVar, sysname, @Result>

END
GO

DECLARE @S DATETIME2(7)= CONVERT(Datetime2(7), '01-01-2025');
DECLARE @E DATETIME2(7)= CONVERT(Datetime2(7), '01-07-2024');
SELECT dbo.SF_IntervalDate (@S, @E, 0) AS e
