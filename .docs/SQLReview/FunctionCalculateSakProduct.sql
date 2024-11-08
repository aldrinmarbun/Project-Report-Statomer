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
-- =============================================
CREATE FUNCTION SF_CalculateSackage 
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
						-- JMB so divide by 500 first, like in SAP example
						SELECT	@Quantity = @Quantity / 500;
						-- Check if 57 in MaterialID
						-- Ehh, in SAP ProductName is Search we can get it just one JOIN
						-- But the MaterialID should be usable

						-- IF 57 in MaterialID
						IF PATINDEX('%57%', @MaterialID) > 0  
							BEGIN
								-- IF 65 in MaterialID
								IF PATINDEX('%65%', @MaterialID) > 0  
									BEGIN
										-- IF 70 in MaterialID
										IF PATINDEX('%70%', @MaterialID) > 0  
											BEGIN
												SELECT @Divider = 500;
											END

										-- IF (57, 65, 78) NOT in MaterialID
										ELSE
											BEGIN
												SELECT @Divider = 25;
											END
									END
								-- IF 57 in MaterialID but NOT 65
								ELSE 
									BEGIN
										SELECT @Divider = 600;
									END
							END
						-- IF 57 NOT in MaterialID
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
	SELECT	@ResultSAK = CONVERT(INT, CEILING(@Quantity / @Divider))




	-- Return the result of the function
	RETURN @ResultSAK

END
GO

