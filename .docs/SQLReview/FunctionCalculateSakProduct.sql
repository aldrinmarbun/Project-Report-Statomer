USE [Report.Data]
GO

/****** Object:  UserDefinedFunction [dbo].[SF_CalculateSackage]    Script Date: 11/8/2024 1:52:10 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Admin Bravira
-- Create date: Nov 7, 2024
-- Description:	Calculate SAK per Product,
--				Using similar method used in SAP
--				Which need MaterialID of the Item
--				And Quantity which then will
--				Return Sackage amount rounded up to the closes integer
--
--
-- Note		  : Material ID cant be NULL
--				Incase it null will return 1
--
--				JMB + 70 -> 600
--				JMB + *	 -> 500
--				Other    -> 25
-- =============================================
CREATE OR ALTER FUNCTION [dbo].[SF_CalculateSackage] 
(
	-- Add the parameters for the function here
	@MaterialID varchar(64),
	@Quantity   decimal(18,2)
)
RETURNS int
AS
BEGIN
	-- Declare the return variable here
	DECLARE @ResultSAK int;
	DECLARE @Divider int = 1;
	DECLARE @isMatIDNull int = 0;


	-- Check if NULL Material ID
	-- Since PATINDEX only return null 
	--		when pattern or expression is null
	--		and  pattern is hardcoded
	IF PATINDEX('%JMB%', @MaterialID) IS NOT NULL 
		BEGIN
				IF PATINDEX('%JMB%', @MaterialID) > 0 
					BEGIN
						IF PATINDEX('%70%', @MaterialID) > 0 
							BEGIN
								SELECT @Divider = 500;
							END
						ELSE 
							BEGIN
								SELECT @Divider = 600;
							END
					END
				ELSE
				-- IF NOT %JMB% then Divider = 25
				-- SO 25 KG ? per SAK
					BEGIN
						SELECT @Divider = 25;
					END
		END
	ELSE
		BEGIN
			SELECT	@isMatIDNull = 1;
		END

	-- Final Sackage Calculation
	IF @isMatIDNull = 0 
		BEGIN
			SELECT	@ResultSAK = CONVERT(INT, CEILING(@Quantity / @Divider))
		END
	ELSE
		BEGIN
			SELECT	@ResultSAK = 1;
		END
	

	-- Return the result of the function
	RETURN @ResultSAK

END
GO


