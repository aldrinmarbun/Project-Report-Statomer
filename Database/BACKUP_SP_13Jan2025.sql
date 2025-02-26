USE [Report.Data]
GO
/****** Object:  UserDefinedFunction [dbo].[FloatToStr]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


   
CREATE FUNCTION [dbo].[FloatToStr] (@Value Float, @Digit Integer)    
 RETURNS VARCHAR(60) AS  
BEGIN   
DECLARE @Left  VarChar(60),  
 @TLeft   VarChar(60),  
 @TRight  VarChar(10),  
 @P  Int,  
 @I  Int,  
 @Temp  VarChar(60)  
  
 SELECT @TRight = RIGHT(LTRIM(STR(@Value - FLOOR(@Value),60,@Digit)),@Digit)  
 SELECT @P = LEN(@TRight)  
  
 SELECT @I = 1  
 WHILE @I <= @P BEGIN  
  IF RIGHT(@TRight,1) = '0' BEGIN  
   SELECT @TRight = SubString(@TRight,1,LEN(@TRight)-1)  
  END  
  SELECT @I = @I + 1  
 END  
   
 IF LEN(@TRight) > 0 BEGIN  
  SELECT @TRight = '.'+@TRight   
 END  
  
 IF @Digit <> 0 BEGIN  
  SELECT @Left = LTRIM(STR(FLOOR(@Value), 60))  
 END ELSE BEGIN  
  SELECT @Left = LTRIM(STR(@Value, 60))  
 END  
 SELECT @P = LEN(@Left)  
 SELECT @I = 1, @TLeft = ''  
 WHILE @I <= @P BEGIN  
  IF @I % 3 = 0 AND @I > 0 AND @I < @P BEGIN  
   SELECT @TLeft = ','+SubString(@Left,@P-@I+1,1)+@TLeft  
  END ELSE BEGIN  
   SELECT @TLeft = SubString(@Left,@P-@I+1,1)+@TLeft  
  END  
  SELECT @I = @I + 1  
 END  
 SELECT @Temp = @TLeft+@TRight  
 RETURN @Temp  
END  
  
  
  
  

GO
/****** Object:  UserDefinedFunction [dbo].[SF_CalculateSackage]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:  Admin Bravira
-- Create date: Nov 7, 2024
-- Description: Calculate SAK per Product,
--    Using similar method used in SAP
--    Which need MaterialID of the Item
--    And Quantity which then will
--    Return Sackage amount rounded up to the closes integer
--
--
-- Note    : Material ID cant be NULL
--    Incase it null will return 1
--
--    JMB + 70 -> 600
--    JMB + *  -> 500
--    Other    -> 25
-- =============================================
CREATE     FUNCTION [dbo].[SF_CalculateSackage] 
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
 --  when pattern or expression is null
 --  and  pattern is hardcoded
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
   SELECT @isMatIDNull = 1;
  END

 -- Final Sackage Calculation
 IF @isMatIDNull = 0 
  BEGIN
   SELECT @ResultSAK = CONVERT(INT, CEILING(@Quantity / @Divider))
  END
 ELSE
  BEGIN
   SELECT @ResultSAK = 1;
  END
 

 -- Return the result of the function
 RETURN @ResultSAK

END
GO
/****** Object:  View [dbo].[VW_RPTListCustInv]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[VW_RPTListCustInv]    
AS 
SELECT DISTINCT A.InvoiceID,A.InvoiceDate,Z.CompanyCode,A.CustomerName,A.CurrencyCode,A.TermCode,A.TotalNetAmount,A.TotalTaxAmount,A.TotalGrossAmount 
FROM P_CustInvoice A INNER JOIN P_CustInvoiceItem B ON A.InvoiceID = B.InvoiceID
INNER JOIN P_CustMaster Z ON Z.CompanyCode = A.CustomerID



GO
/****** Object:  StoredProcedure [dbo].[SP_CalculateSalesDetail]    Script Date: 1/13/2025 10:46:21 AM ******/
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
CREATE   PROCEDURE [dbo].[SP_CalculateSalesDetail]
	-- Add the parameters for the stored procedure here
	@DateStart datetime2,
	@DateEnd datetime2, --Inclusive
	@CustomerID varchar(64),
	@MaterialGroup varchar(64)


AS
BEGIN
 	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	--SELECT <@Param1, sysname, @p1>, <@Param2, sysname, @p2>

SELECT * 
FROM (	SELECT			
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
	GROUP BY		MaterialGroup) AS T
	Where			T.MaterialGroup = @MaterialGroup;
END
GO
/****** Object:  StoredProcedure [dbo].[SP_FindDueDate]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_FindDueDate]
	@Date		DateTime,
	@Term		VarChar(20)

AS
	
Declare @DueDate	DateTime,
	@TypeRange	VarChar(20),
	@XRange		Int,
	@Condition	VarChar(30),
	@AddDay		Int,
	@Year		Int,
	@Month		int

Select @Condition = Condition, @AddDay = AddDay from tbTermHd  Where TermCode = @Term
Select @TypeRange = UPPER(TypeRange), @XRange = XRange from tbTermDt  Where TermCode = @Term AND Period = 1

IF @TypeRange = 'MONTH' BEGIN	
	IF @Condition = 'END OF MONTH' BEGIN
		SELECT @DueDate = DATEADD(month,@XRange, @Date)
		SELECT @Year = Year(@DueDate), @Month = Month(@DueDate)
		EXEC SP_GetDateEnd @Year, @Month, @DueDate OUT		
	END ELSE IF @Condition = 'BEGIN OF MONTH' BEGIN
		SELECT @DueDate = DATEADD(month,@XRange, @Date)
		SELECT @Year = Year(@DueDate), @Month = Month(@DueDate)
		EXEC SP_GetDateStart @Year, @Month, @DueDate OUT		
	END ELSE BEGIN
		SELECT @DueDate = DATEADD(month,@XRange, @Date)
		SELECT @DueDate = DATEADD(day,-1, @DueDate)
	END 
END ELSE IF @TypeRange = 'WEEK' BEGIN
	IF @Condition = 'END OF MONTH' BEGIN
		SELECT @DueDate = DATEADD(week,@XRange, @Date)
		SELECT @Year = Year(@DueDate), @Month = Month(@DueDate)
		EXEC SP_GetDateEnd @Year, @Month, @DueDate OUT		
	END ELSE IF @Condition = 'BEGIN OF MONTH' BEGIN
		SELECT @DueDate = DATEADD(week,@XRange, @Date)
		SELECT @Year = Year(@DueDate), @Month = Month(@DueDate)
		EXEC SP_GetDateStart @Year, @Month, @DueDate OUT		
	END ELSE BEGIN
		SELECT @DueDate = DATEADD(week,@XRange, @Date)
		SELECT @DueDate = DATEADD(day,-1, @DueDate)
	END 
END ELSE BEGIN
	IF @Condition = 'END OF MONTH' BEGIN
		SELECT @DueDate = DATEADD(day,@XRange, @Date)
		SELECT @Year = Year(@DueDate), @Month = Month(@DueDate)
		EXEC SP_GetDateEnd @Year, @Month, @DueDate OUT		
	END ELSE IF @Condition = 'BEGIN OF MONTH' BEGIN
		SELECT @DueDate = DATEADD(day,@XRange, @Date)
		SELECT @Year = Year(@DueDate), @Month = Month(@DueDate)
		EXEC SP_GetDateStart @Year, @Month, @DueDate OUT		
	END ELSE BEGIN
		SELECT @DueDate = DATEADD(day,@XRange, @Date)
	END 
END

SELECT @DueDate = DATEADD(day, @AddDay, @DueDate)
SELECT @DueDate AS DueDate




GO
/****** Object:  StoredProcedure [dbo].[SP_GetDateEnd]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetDateEnd]   
 @Year  INT,  
 @Month INT,  
 @End  DATETIME OUT  
AS  
  
IF @Month in (1,3,5,7,8,10,12) BEGIN  
  SELECT @End = CONVERT(DateTime,RIGHT('0'+LTrim(Str(@Month)),2)+'/31/'+Ltrim(Str(@Year)))  
END ELSE IF @Month in (4,6,9,11) BEGIN  
  SELECT @End = CONVERT(DateTime,RIGHT('0'+LTrim(Str(@Month)),2)+'/30/'+Ltrim(Str(@Year)))  
END ELSE BEGIN  
  IF @Year % 4 = 0 BEGIN  
     SELECT @End = CONVERT(DateTime,RIGHT('0'+LTrim(Str(@Month)),2)+'/29/'+Ltrim(Str(@Year)))  
  END ELSE BEGIN  
     Select @End = Convert(DateTime,RIGHT('0'+LTrim(Str(@Month)),2)+'/28/'+Ltrim(Str(@Year)))  
  END  
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetDateStart]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_GetDateStart]  
	@Year  Int,  
	@Month Int,  
	@Start  DateTime OUT
 AS  
  
SELECT @Start = CONVERT(DateTime,RIGHT('0'+LTrim(Str(@Month)),2)+'/01/'+Ltrim(Str(@Year)))
GO
/****** Object:  StoredProcedure [dbo].[SP_MKTRptSalesDetailInv]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_MKTRptSalesDetailInv]                       
 @Start  DateTime,                      
 @End  DateTime,                      
 @Str1  VarChar(7900), -- AND A.CustCode IN(..)                      
 @Str2  VarChar(7900),                       
 @FgCurrency Int, -- 0 = Foreign 1 = Home 2 = Book                      
 @FgReport Int,                       
 @User  VarChar(30)     
                     
AS                      
-- SP_MKTRptSalesDetailInv '20240701','20240710','','',0,0,'DIE'                  
                      
Declare                       
 @SQL  VarChar(8000),                      
 @Home  VarChar(10),                  
 @Rp VarChar(10)                       
                    
CREATE TABLE #Rpt                      
(                     
  CustCode  VarChar(30) NULL,                      
  CustName  VarChar(255) NULL,                      
  CustName1 VarChar(255) NULL, 
  CustType VarChar(30) NULL,    
  Term    VarChar(10) NULL,                      
  SONo    VarChar(20) NULL,                      
  InvoiceNo  VarChar(20) NULL,                      
  InvoiceDate  DateTime NULL,     
  Currency  VarChar(05) NULL,         
  ForexRate  FLOAT NULL,                       
  PPnRate   FLOAT NULL,                                   
  BaseForex  FLOAT NULL,                      
  PPn   FLOAT NULL,                  
  PPnForex  FLOAT NULL,                      
  TotalForex  FLOAT NULL,                      
  Product   VarChar(150) NULL,                      
  Qty    FLOAT NULL,                      
  Price    FLOAT NULL,  
  TotalQty  FLOAT NULL,         
  GroupType  VarChar(10) NULL,  
  GroupTotal  INT NULL DEFAULT 0                      
)                      
                  


SELECT @SQL =                      
'INSERT INTO #Rpt ( CustCode, CustName,  CustType, Term, SONo, InvoiceNo, InvoiceDate, Currency, ForexRate, PPnRate, 
 BaseForex, PPn, PPnForex, TotalForex,Product, Qty, Price )                      
 SELECT A.CustomerID, A.CustomerName, '''', A.TermCode, '''', A.InvoiceID, A.InvoiceDate, A.CurrencyCode, 0, 0,               
 COALESCE(A.TotalNetAmount,A.TotalNetAmount) AS BaseForex,     
 COALESCE(A.TotalTaxAmount,A.TotalTaxAmount) / COALESCE(A.TotalNetAmount,A.TotalNetAmount) * 100.00 AS PPn,   
 COALESCE(A.TotalTaxAmount,TotalTaxAmount) AS PPnForex,
 COALESCE(A.TotalGrossAmount,TotalGrossAmount) AS TotalForex,
 B.ItemDescription, SUM(B.Quantity) AS Qty, B.unitPrice                     
 FROM  P_CustInvoice A INNER JOIN P_CustInvoiceItem B ON A.InvoiceID = B.InvoiceID       
 WHERE  A.InvoiceDate BETWEEN '''+Convert(Varchar(12),@Start,101)+ ''' AND '''+ Convert(Varchar(12),@End,101)+''' '+@Str1+@Str2+          
'GROUP BY A.CustomerID, A.CustomerName, A.TermCode, A.InvoiceID, A.InvoiceDate, A.CurrencyCode, 
 A.TotalNetAmount, A.TotalTaxAmount, A.TotalGrossAmount, B.ItemDescription, B.unitPrice'                      
EXEC(@SQL)                      
      

          

SELECT DISTINCT  CustCode, CustName, Term, InvoiceNo, InvoiceDate, Currency, Product, dbo.FloatToStr(PPn,2) AS PPnRate,                   
dbo.FloatToStr(BaseForex,4) AS BaseForex, dbo.FloatToStr(PPnForex,4) AS PPnForex,                
dbo.FloatToStr(TotalForex,4) AS TotalForex, dbo.FloatToStr(Qty,4) AS TotalQty, dbo.FloatToStr(Price,2) AS Price                  
FROM #Rpt        
WHERE LEFT(Product,9)='PVC RESIN'
ORDER BY Currency, CustCode, InvoiceDate, InvoiceNo                      

                  
DROP TABLE #Rpt                      
  
  


GO
/****** Object:  StoredProcedure [dbo].[SP_MKTRptSalesMonthly]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_MKTRptSalesMonthly]               
  @Year   Int,              
  @Month  Int,              
  @Str1    VarChar(6000),              
  @Str2    VarChar(6000),              
  @FgReport  Int, -- 0 = Rekap, 1 = monthly Currency              
  @FgType  Int,  -- 0 = Foreign Currency,  1 = Home Currency,  2 = Book Currency              
  @UserId  VARCHAR(30)              
         
AS        
--Select @Year = 2010, @Month = 9, @Str1 = '', @Str2 = '', @Str3 = '', @Str4 = '', @FgReport = 1, @FgType = 2        
--EXEC S_MKTRptSalesMonthly 2013,3,'','',1,1,'Die'              
              
Declare @SQL    VarChar(8000),              
  @Home   VarChar(20),              
  @Rp    VarChar(20),               
  @No    Int,
  @Remark Varchar (20)              
              
CREATE TABLE #Rpt              
(  Grp    VarChar(20) NULL,              
  Customer  VarChar(80) NULL,              
  Product   VarChar(80) NULL,              
  Unit    VarChar(05) NULL,              
  Qty1    Numeric(22,6) NULL Default 0,              
  Qty2    Numeric(22,6) NULL Default 0,              
  Qty3    Numeric(22,6) NULL Default 0,              
  Qty4    Numeric(22,6) NULL Default 0,              
  Qty5    Numeric(22,6) NULL Default 0,              
  Qty6    Numeric(22,6) NULL Default 0,              
  Qty7    Numeric(22,6) NULL Default 0,              
  Qty8    Numeric(22,6) NULL Default 0,              
  Qty9    Numeric(22,6) NULL Default 0,              
  Qty10    Numeric(22,6) NULL Default 0,              
  Qty11    Numeric(22,6) NULL Default 0,              
  Qty12    Numeric(22,6) NULL Default 0,              
  Qty13    Numeric(22,6) NULL Default 0,              
  Qty14    Numeric(22,6) NULL Default 0,              
  Qty15    Numeric(22,6) NULL Default 0,              
  Qty16    Numeric(22,6) NULL Default 0,              
  Qty17    Numeric(22,6) NULL Default 0,              
  Qty18    Numeric(22,6) NULL Default 0,              
  Qty19    Numeric(22,6) NULL Default 0,              
  Qty20    Numeric(22,6) NULL Default 0,              
  Qty21    Numeric(22,6) NULL Default 0,              
  Qty22    Numeric(22,6) NULL Default 0,              
  Qty23    Numeric(22,6) NULL Default 0,              
  Qty24    Numeric(22,6) NULL Default 0,              
  Qty25    Numeric(22,6) NULL Default 0,              
  Qty26    Numeric(22,6) NULL Default 0,              
  Qty27    Numeric(22,6) NULL Default 0,              
  Qty28    Numeric(22,6) NULL Default 0,              
  Qty29    Numeric(22,6) NULL Default 0,              
  Qty30    Numeric(22,6) NULL Default 0,              
  Qty31    Numeric(22,6) NULL Default 0,               
  QtyTotal  Numeric(22,6) NULL Default 0              
)              
              
CREATE TABLE #Rpt2              
(  CurrCode  VarChar(05) NULL,              
  Tgl    DateTime NULL,              
  TglCurr   DateTime NULL,              
  TglRate   NUMERIC(18,4) NULL Default 0,              
  Page    Int NULL DEFAULT 0,              
  Grp    VarChar(20) NULL,              
  Product   VarChar(80) NULL,              
  Unit    VarChar(05) NULL,              
  Qty    FLOAT NULL Default 0,              
  Price    FLOAT NULL Default 0,              
  Amount   FLOAT NULL Default 0,              
  AmountHome  FLOAT NULL Default 0,              
  PPnPercent  FLOAT NULL Default 0,              
  QtySub    FLOAT NULL Default 0,              
  PriceSub   FLOAT NULL Default 0,              
  AmountTotal   FLOAT NULL Default 0,              
  AmountSub   FLOAT NULL Default 0,              
  QtyTotal   FLOAT NULL Default 0,              
  PPN    FLOAT NULL Default 0              
)              
              
              
CREATE TABLE #DO (              
 Grp  VARCHAR(20) NULL,              
 CustCode VARCHAR(20) NULL,              
 Tgl  DATETIME NULL,              
 ProductCode VARCHAR(20) NULL,              
 Qty  NUMERIC(18,4) NULL Default 0               
)              
              
IF @FgReport = 0 BEGIN              
  SELECT @SQL = '              
  INSERT INTO #DO (Grp, CustCode, Tgl, ProductCode, Qty)             
  SELECT '''', A.CustomerID, A.InvoiceDate, B.ItemDescription, SUM(COALESCE(B.Quantity,0))              
  FROM  P_CustInvoice A INNER JOIN P_CustInvoiceItem B ON A.InvoiceID = B.InvoiceID       
  WHERE  CONVERT(VARCHAR(04),YEAR(A.InvoiceDate)) + CONVERT(VARCHAR(02), MONTH(A.InvoiceDate)) = ''' +  CONVERT(VARCHAR(04),@Year) + CONVERT(VARCHAR(02),@Month) + ''' ' + @Str1 + @Str2 +               
  ' GROUP BY  A.CustomerID, A.InvoiceDate, B.ItemDescription ' +              
  ' ORDER BY  A.CustomerID, A.InvoiceDate, B.ItemDescription '               
  EXEC (@SQL)              
    
  UPDATE #DO    
  SET Grp = 'DOMESTIC'    
              
 INSERT INTO #Rpt (Grp, Customer, Product)              
  SELECT DISTINCT Grp, CustCode, ProductCode              
  FROM #DO              
END
/*              
  SELECT Grp, CustCode, Tgl, ProductCode, SUM(Qty) AS Qty              
  INTO #DOSum              
  FROM #DO              
  GROUP BY Grp, CustCode, Tgl, ProductCode                
              
  SELECT @No = 1              
               
  WHILE @No <= 31 BEGIN              
    SELECT @SQL = 'UPDATE #Rpt SET Qty' + CONVERT(VARCHAR(02),@No) + ' = A.Qty ' +              
    'FROM #DOSum A WHERE #Rpt.Customer = A.CustCode AND #Rpt.Product = A.ProductCode AND DAY(A.Tgl) = ' + CONVERT(VARCHAR(02),@No)              
               EXEC (@SQL)              
    SELECT @No = @No + 1              
  END              
               
  UPDATE #Rpt              
  SET  QtyTotal = COALESCE(Qty1,0) + COALESCE(Qty2,0) + COALESCE(Qty3,0) + COALESCE(Qty4,0) + COALESCE(Qty5,0) + COALESCE(Qty6,0) +              
   COALESCE(Qty7,0) + COALESCE(Qty8,0) + COALESCE(Qty9,0) + COALESCE(Qty10,0) + COALESCE(Qty11,0) +              
   COALESCE(Qty12,0) + COALESCE(Qty13,0) + COALESCE(Qty14,0) + COALESCE(Qty15,0) + COALESCE(Qty16,0) +              
   COALESCE(Qty17,0) + COALESCE(Qty18,0) + COALESCE(Qty19,0) + COALESCE(Qty20,0) + COALESCE(Qty21,0) +              
   COALESCE(Qty22,0) + COALESCE(Qty23,0) + COALESCE(Qty24,0) + COALESCE(Qty25,0) + COALESCE(Qty26,0) +              
   COALESCE(Qty27,0) + COALESCE(Qty28,0) + COALESCE(Qty29,0) + COALESCE(Qty30,0) + COALESCE(Qty31,0)              
               
  UPDATE #Rpt              
  SET Customer = Customer + ' - ' + A.CompanyName              
  FROM P_CustMaster A              
  WHERE #Rpt.Customer = A.CompanyCode              
  */   
               
  SELECT * FROM #DO           
  --ORDER BY Grp, Customer, Product        
  
 
  DROP TABLE #DO
 /*
 END ELSE IF @FgReport = 1 BEGIN              
  DECLARE @QtySub   FLOAT,              
    @AmountSub  FLOAT,              
    @PriceSub  FLOAT,              
    @PPN    FLOAT,              
    @QtyTotal  FLOAT,              
    @AmountTotal  FLOAT           
              
  CREATE TABLE #RptSum                  
  (  Currency  VarChar(05) NULL,                  
    CustGroup  VarChar(30) NULL,                   
    Customer  VarChar(80) NULL,                  
    CustCode  VarChar(30) NULL,                  
    SOType   VarChar(20) NULL,           
    CashType  VarChar(20) NULL,              
    Term    VarChar(10) NULL,                  
    SONo    VarChar(20) NULL,                  
    InvoiceNo  VarChar(20) NULL,                  
    InvoiceDate  DateTime NULL,                  
    CurrDate  DateTime NULL,                  
    ForexRate  Float NULL,                   
    PPnRate   Float NULL,                  
    TotalQty   Float NULL,                  
    TotalAmount  Float NULL,                  
    TotalPPn  Float NULL,                  
    TotalNetto  Float NULL,                  
    BaseForex  Float NULL,                  
    PPn   Float NULL,              
    PPnForex  Float NULL,                  
    TotalForex  Float NULL,                  
    FgReject  VarChar(01) NULL,            
    Product  VarChar(80) NULL,                  
    Unit   VarChar(10) NULL,              
    Qty    Float NULL,                  
    Price    Float NULL               
  )                  
              
  SELECT @SQL =                  
  'INSERT INTO #RptSum ( CustGroup, CustCode, Customer, Term, SONo, SOType, InvoiceNo, InvoiceDate,                   
  Currency, ForexRate, PPnRate, BaseForex, PPn, PPnForex, FgReject, Product, Unit, Qty, Price )                  
  SELECT C.Group_Type, A.CustCode, C.Customer_Name, A.Term, B.SONo, SO.SOType, A.TransNmbr, A.TransDate,                   
  A.CurrCode, A.ForexRate, A.PPNRate,               
  SUM(CASE WHEN A.BaseForex = 0 THEN 0 ELSE ( COALESCE(B.BaseDtForex,B.NettoForex) - ( A.DiscForex * COALESCE(B.BaseDtForex,B.NettoForex) / A.BaseForex )) END),               
  A.PPn,               
  SUM(CASE WHEN A.BaseForex = 0 THEN 0 ELSE ( COALESCE(B.BaseDtForex,B.NettoForex) - ( A.DiscForex * COALESCE(B.BaseDtForex,B.NettoForex) / A.BaseForex )) END) * A.PPn / 100.00,              
  ''N'', P.ProductCode, P.Unit, SUM(B.Qty),                   
  SUM(CASE WHEN A.BaseForex = 0 THEN 0 ELSE ( COALESCE(B.BaseDtForex,B.NettoForex) - ( A.DiscForex * COALESCE(B.BaseDtForex,B.NettoForex) / A.BaseForex )) END) / SUM(B.Qty) AS PriceForex                       
  FROM FINCustInvHd A INNER JOIN FINCustInvDt B ON A.TransNmbr = B.TransNmbr                  
  INNER JOIN V_MsCustomer C ON A.BillTo = C.Customer_Code                  
  INNER JOIN MsProduct P ON B.ProductCode = P.ProductCode                  
  LEFT OUTER JOIN MKTSOHd SO ON B.SONo = SO.TransNmbr AND COALESCE(SO.FgActive,''N'') = ''Y'' AND SO.Status = ''P''               
 LEFT OUTER JOIN MsCustAddress S ON SO.CustCode = S.CustCode AND SO.ShipTo = S.DeliveryCode    
  WHERE A.Status IN (''P'') AND B.ProductCode NOT IN ( Select Product from V_MsProductReject )            
  AND CONVERT(VARCHAR(04),YEAR(A.TransDate)) + CONVERT(VARCHAR(02), MONTH(A.TransDate)) = ''' +  CONVERT(VARCHAR(04),@Year) + CONVERT(VARCHAR(02),@Month) + ''' ' + @Str1 + @Str2 + @Str3 + @Str4 +               
  ' GROUP BY C.Group_Type, A.CustCode, C.Customer_Name, A.Term, B.SONo, SO.SOType, A.TransNmbr, A.TransDate,                   
  A.CurrCode, A.ForexRate, A.PPNRate, A.BaseForex, A.PPn, A.PPnForex, A.TotalForex, P.ProductCode, P.unit '                  
  EXEC(@SQL)                  
    
     
 UPDATE #RptSum    
 SET    SOType = 'Off Spec'     
 WHERE Product IN ( SELECT A.Product_Code FROM V_MsProductOffSpec A)    
              
 UPDATE #RptSum    
 SET Product = A.ProductAlias    
 FROM MsProduct A    
 WHERE A.ProductCode = #RptSum.Product    
    
 SELECT @SQL =                  
  'INSERT INTO #RptSum ( CustGroup, CustCode, Customer, Term, SONo, SOType, InvoiceNo, InvoiceDate,                   
  Currency, ForexRate, PPnRate, BaseForex, PPn, PPnForex, FgReject, Product, Unit, Qty, Price )                  
  SELECT C.Group_Type, A.CustCode, C.Customer_Name, A.Term, B.SONo, SO.SOType, A.TransNmbr, A.TransDate,                   
  A.CurrCode, A.ForexRate, A.PPNRate,               
  SUM(CASE WHEN A.BaseForex = 0 THEN 0 ELSE ( COALESCE(B.BaseDtForex,B.NettoForex) - ( A.DiscForex * COALESCE(B.BaseDtForex,B.NettoForex) / A.BaseForex )) END),               
  A.PPn,               
  SUM(CASE WHEN A.BaseForex = 0 THEN 0 ELSE ( COALESCE(B.BaseDtForex,B.NettoForex) - ( A.DiscForex * COALESCE(B.BaseDtForex,B.NettoForex) / A.BaseForex )) END) * A.PPn / 100.00,              
  ''Y'', P.ProductAlias, P.Unit, SUM(B.Qty),                   
  SUM(CASE WHEN A.BaseForex = 0 THEN 0 ELSE ( COALESCE(B.BaseDtForex,B.NettoForex) - ( A.DiscForex * COALESCE(B.BaseDtForex,B.NettoForex) / A.BaseForex )) END) / SUM(B.Qty) AS PriceForex               
  FROM FINCustInvHd A INNER JOIN FINCustInvDt B ON A.TransNmbr = B.TransNmbr                  
  INNER JOIN V_MsCustomer C ON A.BillTo = C.Customer_Code                  
  INNER JOIN MsProduct P ON B.ProductCode = P.ProductCode                  
  LEFT OUTER JOIN MKTSOHd SO ON B.SONo = SO.TransNmbr AND COALESCE(SO.FgActive,''N'') = ''Y'' AND SO.Status = ''P''               
 LEFT OUTER JOIN MsCustAddress S ON SO.CustCode = S.CustCode AND SO.ShipTo = S.DeliveryCode    
  WHERE A.Status IN (''P'') AND B.ProductCode IN ( Select Product from V_MsProductReject )            
  AND CONVERT(VARCHAR(04),YEAR(A.TransDate)) + CONVERT(VARCHAR(02), MONTH(A.TransDate)) = ''' +  CONVERT(VARCHAR(04),@Year) + CONVERT(VARCHAR(02),@Month) + ''' ' + @Str1 + @Str2 + @Str3 + @Str4 +               
  ' GROUP BY C.Group_Type, A.CustCode, C.Customer_Name, A.Term, B.SONo, SO.SOType, A.TransNmbr, A.TransDate,                   
  A.CurrCode, A.ForexRate, A.PPNRate, A.BaseForex, A.PPn, A.PPnForex, A.TotalForex, P.ProductAlias, P.unit '                  
  EXEC(@SQL)                  
      
    
 UPDATE #RptSum    
 SET TotalForex = COALESCE(BaseForex,0) + COALESCE(PPnForex,0)    
    
  UPDATE #RptSum    
  SET CustGroup = 'DOMESTIC'    
  WHERE CustGroup = 'LOCAL'                 
    
                    
  UPDATE #RptSum              
  SET CashType = 'CASH'              
  FROM MsTerm A              
  WHERE A.TermCode  = #RptSum.Term AND COALESCE(A.FgCBD,'N') = 'Y'              
              
  UPDATE #RptSum              
  SET CashType = 'CREDIT'              
  FROM MsTerm A              
  WHERE A.TermCode  = #RptSum.Term AND COALESCE(A.FgCBD,'N') = 'N'              
              
  IF @FgType = 1 BEGIN                  
      SELECT TOP 1 @Home = CurrCode FROM MsCurrency WHERE FgHome = 'Y'                  
    SELECT TOP 1 @Rp = CurrCode FROM MsCurrency WHERE FgBook = 'Y'                  
        
  UPDATE #RptSum              
    SET CurrDate = (SELECT MAX(A.CurrDate) FROM MsCurrRate A WHERE A.CurrCode = @Rp AND A.CurrDate <= #RptSum.InvoiceDate )              
    WHERE #RptSum.Currency = @Home              
                
    UPDATE #RptSum              
    SET  ForexRate = CASE WHEN A.Operator = '/' THEN 1.00 / A.CurrRate ELSE A.CurrRate END,          
      PPnRate = CASE WHEN A.Operator = '/' THEN 1.00 / A.TaxRate ELSE A.TaxRate END              
    FROM MsCurrRate A               
    WHERE A.CurrCode = @Rp AND #RptSum.Currency = @Home AND A.CurrDate = #RptSum.CurrDate              
               
    UPDATE #RptSum                  
      SET   PPnForex  = PPnForex * COALESCE(ForexRate,1) / COALESCE(PPnRate,1)                    
    WHERE Currency = @Home              
               
      UPDATE #RptSum                  
      SET    Currency  = @Home,                  
          BaseForex = BaseForex * ForexRate,                  
          PPnForex  = BaseForex * ForexRate * PPn / 100.00                  
    WHERE Currency = @Rp              
       -- Price   = Price * ForexRate                  
  END ELSE IF @FgType = 2 BEGIN                  
      SELECT TOP 1 @Home = CurrCode FROM MsCurrency WHERE FgBook = 'Y'                  
                   
      UPDATE #RptSum                  
      SET CurrDate= ( SELECT MAX(A.CurrDate) FROM MsCurrRate A WHERE A.CurrCode = @Home AND A.CurrDate <= #RptSum.InvoiceDate )                  
      WHERE #RptSum.Currency <> @Home                  
               
      UPDATE #RptSum                  
      SET    BaseForex  = (#RptSum.BaseForex * #RptSum.ForexRate) / CASE WHEN COALESCE(A.Operator,'/') = '/' THEN 1.00/A.CurrRate ELSE A.CurrRate END,                  
          Price     = (#RptSum.Price * #RptSum.ForexRate) / CASE WHEN COALESCE(A.Operator,'/') = '/' THEN 1.00/A.CurrRate ELSE A.CurrRate END,                  
          ForexRate  = A.CurrRate ,                  
          PPnRate    = CASE WHEN #RptSum.PPnForex > 0 THEN A.TaxRate ELSE 0 END            
      FROM MsCurrRate A                  
      WHERE A.CurrCode = @Home AND #RptSum.Currency <> @Home AND A.CurrDate = #RptSum.CurrDate                  
                 
      UPDATE #RptSum                  
      SET    PPnForex  = (((#RptSum.BaseForex *  PPn / 100.00)) / #RptSum.ForexRate ) * #RptSum.PPnRate,                  
          TotalForex= (#RptSum.TotalForex * #RptSum.ForexRate)               
      WHERE #RptSum.Currency <> @Home               
                   
     UPDATE #RptSum                  
      SET    ForexRate = 1,                  
          PPnRate   = 1                  
      WHERE #RptSum.Currency = @Home                 
                 
     UPDATE #RptSum                  
      SET  Currency  = @Home           
      WHERE #RptSum.Currency <> @Home                 
                 
      UPDATE #RptSum                  
      SET InvoiceDate = NULL                  
      WHERE InvoiceNo IS NULL                  
  END ELSE BEGIN                
     UPDATE #RptSum                  
      SET    ForexRate = 1.00/CASE WHEN COALESCE(ForexRate,0) = 0 THEN 1 ELSE COALESCE(ForexRate,0) END,                
        PPnRate   = 1.00/CASE WHEN COALESCE(PPnRate,0) = 0 THEN 1 ELSE COALESCE(PPnRate,0) END                
               
      UPDATE #RptSum                  
      SET    ForexRate = CONVERT(NUMERIC(18,0), ForexRate),              
        PPnRate   = CONVERT(NUMERIC(18,0), PPnRate)              
  END                  
              
  --PAGE = 1              
  INSERT INTO #Rpt2 (Page, CurrCode, Tgl, Grp, Product, Qty, Amount, PPn )              
  SELECT 1, A.Currency, A.InvoiceDate, A.SOType, A.Product, SUM(A.Qty), SUM(A.BaseForex), SUM(A.PPnForex)              
  FROM #RptSum A              
  WHERE FgReject = 'N'            
  GROUP BY A.Currency, A.InvoiceDate, A.SOType, A.Product              
              
  --CARI SUB TOTAL DI SUMMARY BAND              
  SELECT @PriceSub = 0, @AmountSub = 0, @QtySub = 0, @PPN = 0, @QtyTotal = 0, @AmountTotal = 0               
              
  SELECT @QtySub = SUM(COALESCE(Qty,0)), @AmountSub = SUM(COALESCE(Amount,0))              
  FROM #Rpt2               
  WHERE Page = 1               
              
  SELECT CurrCode, SUM(COALESCE(Qty,0)) AS QtySub, SUM(COALESCE(Amount,0)) AS AmountSub,              
   SUM(COALESCE(Amount,0)) / SUM(COALESCE(Qty,0)) AS PriceSub,              
   SUM(COALESCE(PPn,0)) AS PPn              
  INTO #Sub1              
  FROM #Rpt2               
  WHERE Page = 1               
  GROUP BY CurrCode              
              
   INSERT INTO #Rpt2 (Page, CurrCode, Tgl, Grp, Product, Qty, Amount, PPn )              
  SELECT 2, A.Currency, A.InvoiceDate, A.SOType, A.Product, SUM(A.Qty),              
  SUM(A.BaseForex), SUM(A.PPnForex)              
  FROM #RptSum A              
  WHERE FgReject = 'Y'            
  GROUP BY A.Currency, A.InvoiceDate, A.SOType, A.Product              
            
 SELECT CurrCode, SUM(COALESCE(Qty,0)) AS QtySub, SUM(COALESCE(Amount,0)) AS AmountSub,              
   SUM(COALESCE(Amount,0)) / SUM(COALESCE(Qty,0)) AS PriceSub,              
   SUM(COALESCE(PPn,0)) AS PPn              
  INTO #Sub2              
  FROM #Rpt2               
  WHERE Page = 2    
  GROUP BY CurrCode              
    
  --PAGE = 3              
  --CASH              
  INSERT INTO #Rpt2 (Page, CurrCode, Tgl, Grp, Product, Qty, Amount, PPn)              
  SELECT 3, A.Currency, A.InvoiceDate, A.SOType, A.CashType, SUM(A.Qty),              
  SUM(A.BaseForex), SUM(A.PPnForex)              
  FROM #RptSum A              
  WHERE FgReject = 'N'            
  GROUP BY A.Currency, A.InvoiceDate, A.SOType, A.CashType, A.Product              
              
  UPDATE #Rpt2              
  SET  PPn = 0        
  WHERE Page > 2        
         
     
  --CARI TOTAL DI SUMMARY BAND              
  UPDATE #Rpt2              
  SET   AmountSub  = A.AmountSub,               
    QtySub   = A.QtySub,              
    PriceSub  = A.PriceSub,              
    AmountTotal  = A.AmountSub, -- + COALESCE(A.PPn,0),              
    QtyTotal  = A.QtySub,        
    PPn = COALESCE(A.PPn,0)        
  FROM #Sub1 A              
  WHERE A.CurrCode = #Rpt2.CurrCode AND #Rpt2.Page = 1              
              
 UPDATE #Rpt2              
  SET   AmountSub  = A.AmountSub,               
    QtySub   = A.QtySub,              
    PriceSub  = A.PriceSub,              
    AmountTotal  = A.AmountSub, -- + COALESCE(A.PPn,0),              
    QtyTotal  = A.QtySub,        
    PPn = COALESCE(A.PPn,0)        
  FROM #Sub2 A              
  WHERE A.CurrCode = #Rpt2.CurrCode AND #Rpt2.Page = 2         
    
  UPDATE #Rpt2    
  SET Grp = REPLACE(Grp,'Local','Domestic')    
                        
 CREATE TABLE #SalesMonthly    
 ( CurrCode VarChar(10) NULL,     
  Page  INT,     
  Grp  VarChar(20) NULL,     
  Product  VarChar(80) NULL,     
  Unit  VarChar(10) NULL,     
  Qty  Float NULL Default 0,    
  Price  Float NULL Default 0,    
  Amount  Float NULL Default 0,    
  QtySub  Float NULL Default 0,     
  PriceSub Float NULL Default 0,     
  AmountSub Float NULL Default 0,     
  QtyTotal Float NULL Default 0,     
  AmountTotal Float NULL Default 0,     
  PPN            Float NULL Default 0    
 )    
    
 INSERT INTO #SalesMonthly ( CurrCode, Page, Grp, Product, Unit, Qty, Price, Amount, QtySub, PriceSub, AmountSub, QtyTotal, AmountTotal, PPN )    
        SELECT CurrCode, Page , Grp, Product, Unit, SUM(Qty) AS Qty, SUM(Amount) / SUM(Qty) AS Price,           
   SUM(Amount) AS Amount, QtySub, PriceSub, AmountSub, QtyTotal, AmountTotal, PPN               
  FROM #Rpt2              
  GROUP BY CurrCode, Page, Grp, Product, Unit, QtySub, PriceSub, AmountSub, QtyTotal, AmountTotal, PPN              
 
 UPDATE #SalesMonthly              
  SET  Product = Product + ' - ' + A.ProductName,              
    Unit = A.Unit              
  FROM MsProduct A WHERE #SalesMonthly.Product = A.ProductAlias
 
 					
  UPDATE #SalesMonthly              
  SET  Unit = CASE WHEN COALESCE(#SalesMonthly.Unit,'')='' THEN 'KG' ELSE A.Unit END
  FROM MsProduct A WHERE COALESCE(#SalesMonthly.Unit,'') = ''					
					     
              
 SELECT * FROM #SalesMonthly    
 ORDER BY CurrCode, Page, Grp, Product               
    
  Drop Table #RptSum              
  Drop Table #Sub1              
 Drop Table #Sub2          
 Drop Table #SalesMonthly        
END              
              
Drop Table #Rpt              
Drop Table #Rpt2             
Drop Table #DO    
 */   
GO
/****** Object:  StoredProcedure [dbo].[SP_RptAdmin_CalculatePerFiscalPeriod_Detail]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Bravura
-- Create date: Jan 09, 2025
-- Description:	For monthly detailed administration expense report
--				Takes 3 Param,	Fiscal Period	(int)
--								Fiscal Year		(int)
--								CostCenter		(string(3))
-- =============================================
CREATE   PROCEDURE [dbo].[SP_RptAdmin_CalculatePerFiscalPeriod_Detail]
	-- Add the parameters for the stored procedure here
	@FiscalPeriod Int,
	@FiscalYear Int,
	@CostCenter varchar(16)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;


	-- IS COST Center A valid VALUE
	DECLARE @isCostCenterValid  int = -1;
	DECLARE @PrevMonth int,
			@PrevMult int;


	IF (@CostCenter = 'JKT' OR @CostCenter = 'MRK') 
		BEGIN
			SELECT @isCostCenterValid = 1
		END
	ELSE 
		BEGIN
			SELECT @CostCenter = 'JKT'
			SELECT @isCostCenterValid = 1
		END



    -- Insert statements for procedure here
	SELECT 
					currentMonth.GLCode,
					currentMonth.GLText,
					currentMonth.MajorGroupCode,
					currentMonth.MajorGroupName,
					currentMonth.MajorGroupCode + ' - ' + currentMonth.MajorGroupName AS "FormatedName",
					currentMonth.SummaryCategory,
					prevMonth.pPerBalance AS "PreviousBalance",
					currentMonth.cPerBalance AS "CurrentBalance",
					ytd.ytdPerBalance AS UptoDateValance

	FROM		
	(
		SELECT			
				MasterCoa.GLCode,
				MasterCOA.GLText,
				MasterCOA.MajorGroupCode,
				MasterCOA.MajorGroupName,
				MasterCOA.SummaryCategory,
				ISNULL(currMonthCalc.currencyAmount, 0) AS cPerBalance,
				ISNULL(currMonthCalc.currencyCode, 'USD') AS cPerBalCode
		FROM			(
						SELECT
								GLCode,
								GLText,
								MajorGroupCode,
								MajorGroupName,
								SummaryCategory
						FROM		[dbo].[tbPNLCoaMaster]
						WHERE		GLCode LIKE '42%'
						AND			FgActive = 1
		
		) AS MasterCOA
		LEFT JOIN (
				SELECT
							GLCode,
							MIN(GLText) AS GLText,
							SUM(currencyAmount) AS currencyAmount,
							MIN(currencyCode) AS currencyCode
				FROM		[dbo].[tbAdminExpenseData]
				WHERE		FiscalPeriod = @FiscalPeriod
				AND			FiscalYear = @FiscalYear
				AND			CostCenter = @CostCenter
				GROUP BY    GLCode
		
		
		) AS currMonthCalc
		ON currMonthCalc.GLCode  = MasterCOA.GLCode
	
	
	
	) AS currentMonth

	--- 1 month previous
	JOIN (
		SELECT			
				MasterCoa.GLCode,
				MasterCOA.GLText,
				MasterCOA.MajorGroupCode,
				MasterCOA.MajorGroupName,
				MasterCOA.SummaryCategory,
				ISNULL(prevMonthCalc.currencyAmount, 0) AS pPerBalance,
				ISNULL(prevMonthCalc.currencyCode, 'USD') AS pPerBalCode
		FROM			(
						SELECT
								GLCode,
								GLText,
								MajorGroupCode,
								MajorGroupName,
								SummaryCategory
						FROM		[dbo].[tbPNLCoaMaster]
						WHERE		GLCode LIKE '42%'
						AND			FgActive = 1
		
		) AS MasterCOA
		LEFT JOIN (
				SELECT
							GLCode,
							MIN(GLText) AS GLText,
							SUM(currencyAmount) AS currencyAmount,
							MIN(currencyCode) AS currencyCode
				FROM		[dbo].[tbAdminExpenseData]
				WHERE		FiscalPeriod = @FiscalPeriod - 1
				AND			FiscalYear = @FiscalYear
				AND			CostCenter = @CostCenter
				GROUP BY    GLCode
		
		
		) AS prevMonthCalc
		ON prevMonthCalc.GLCode  = MasterCOA.GLCode
	
	
	
	) AS prevMonth
	ON currentMonth.GLCode = prevMonth.GLCode

	-- Year ToDate
	JOIN (
		SELECT			
				MasterCoa.GLCode,
				MasterCOA.GLText,
				MasterCOA.MajorGroupCode,
				MasterCOA.MajorGroupName,
				MasterCOA.SummaryCategory,
				ISNULL(ytdCalc.currencyAmount, 0) AS ytdPerBalance,
				ISNULL(ytdCalc.currencyCode, 'USD') AS ytdPerBalCode
		FROM			(
						SELECT
								GLCode,
								GLText,
								MajorGroupCode,
								MajorGroupName,
								SummaryCategory
						FROM		[dbo].[tbPNLCoaMaster]
						WHERE		GLCode LIKE '42%'
						AND			FgActive = 1
		
		) AS MasterCOA
		LEFT JOIN (
				SELECT
							GLCode,
							MIN(GLText) AS GLText,
							SUM(currencyAmount) AS currencyAmount,
							MIN(currencyCode) AS currencyCode
				FROM		[dbo].[tbAdminExpenseData]
				WHERE		FiscalPeriod <= @FiscalPeriod 
				AND			FiscalYear = @FiscalYear
				AND			CostCenter = @CostCenter
				GROUP BY    GLCode
		
		
		) AS ytdCalc
		ON ytdCalc.GLCode  = MasterCOA.GLCode
	
	
	
	) AS ytd
	ON currentMonth.GLCode = ytd.GLCode



END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptAdmin_CalculatePerFiscalPeriod_Detail_Interval]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Bravura
-- Create date: Jan 09, 2025
-- Description:	For monthly detailed administration expense report
--				Takes 3 Param,	Fiscal Period Start		(int)
--								Fiscal Period End		(int)
--								Fiscal Year				(int)
--								CostCenter				(string(3))
-- =============================================
CREATE   PROCEDURE [dbo].[SP_RptAdmin_CalculatePerFiscalPeriod_Detail_Interval]
	-- Add the parameters for the stored procedure here
	@FiscalPeriodStart			Int,
	@FiscalPeriodEnd			Int,
	@FiscalYear					Int,
	@CostCenter					varchar(16)
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;


	-- IS COST Center A valid VALUE
	DECLARE @isCostCenterValid  int = -1;
	DECLARE @PrevMonth int,
			@PrevMult int;


	IF (@CostCenter = 'JKT' OR @CostCenter = 'MRK') 
		BEGIN
			SELECT @isCostCenterValid = 1
		END
	ELSE 
		BEGIN
			SELECT @CostCenter = 'JKT'
			SELECT @isCostCenterValid = 1
		END



    -- Insert statements for procedure here
	SELECT 
					currentMonth.GLCode,
					currentMonth.GLText,
					currentMonth.MajorGroupCode,
					currentMonth.MajorGroupName,
					currentMonth.MajorGroupCode + ' - ' + currentMonth.MajorGroupName AS "FormatedName",
					currentMonth.SummaryCategory,
					prevMonth.pPerBalance AS "PreviousBalance",
					currentMonth.cPerBalance AS "CurrentBalance",
					ytd.ytdPerBalance AS UptoDateValance

	FROM		
	(
		SELECT			
				MasterCoa.GLCode,
				MasterCOA.GLText,
				MasterCOA.MajorGroupCode,
				MasterCOA.MajorGroupName,
				MasterCOA.SummaryCategory,
				ISNULL(currMonthCalc.currencyAmount, 0) AS cPerBalance,
				ISNULL(currMonthCalc.currencyCode, 'USD') AS cPerBalCode
		FROM			(
						SELECT
								GLCode,
								GLText,
								MajorGroupCode,
								MajorGroupName,
								SummaryCategory
						FROM		[dbo].[tbPNLCoaMaster]
						WHERE		GLCode LIKE '42%'
						AND			FgActive = 1
		
		) AS MasterCOA
		LEFT JOIN (
				SELECT
							GLCode,
							MIN(GLText) AS GLText,
							SUM(currencyAmount) AS currencyAmount,
							MIN(currencyCode) AS currencyCode
				FROM		[dbo].[tbAdminExpenseData]
				WHERE		FiscalPeriod >= @FiscalPeriodStart
				AND			FiscalPeriod <= @FiscalPeriodEnd
				AND			FiscalYear = @FiscalYear
				AND			CostCenter = @CostCenter
				GROUP BY    GLCode
		
		
		) AS currMonthCalc
		ON currMonthCalc.GLCode  = MasterCOA.GLCode
	
	
	
	) AS currentMonth

	--- 1 month previous
	JOIN (
		SELECT			
				MasterCoa.GLCode,
				MasterCOA.GLText,
				MasterCOA.MajorGroupCode,
				MasterCOA.MajorGroupName,
				MasterCOA.SummaryCategory,
				ISNULL(prevMonthCalc.currencyAmount, 0) AS pPerBalance,
				ISNULL(prevMonthCalc.currencyCode, 'USD') AS pPerBalCode
		FROM			(
						SELECT
								GLCode,
								GLText,
								MajorGroupCode,
								MajorGroupName,
								SummaryCategory
						FROM		[dbo].[tbPNLCoaMaster]
						WHERE		GLCode LIKE '42%'
						AND			FgActive = 1
		
		) AS MasterCOA
		LEFT JOIN (
				SELECT
							GLCode,
							MIN(GLText) AS GLText,
							SUM(currencyAmount) AS currencyAmount,
							MIN(currencyCode) AS currencyCode
				FROM		[dbo].[tbAdminExpenseData]
				WHERE		FiscalPeriod = @FiscalPeriodStart - 1
				AND			FiscalYear = @FiscalYear
				AND			CostCenter = @CostCenter
				GROUP BY    GLCode
		
		
		) AS prevMonthCalc
		ON prevMonthCalc.GLCode  = MasterCOA.GLCode
	
	
	
	) AS prevMonth
	ON currentMonth.GLCode = prevMonth.GLCode

	-- Year ToDate
	JOIN (
		SELECT			
				MasterCoa.GLCode,
				MasterCOA.GLText,
				MasterCOA.MajorGroupCode,
				MasterCOA.MajorGroupName,
				MasterCOA.SummaryCategory,
				ISNULL(ytdCalc.currencyAmount, 0) AS ytdPerBalance,
				ISNULL(ytdCalc.currencyCode, 'USD') AS ytdPerBalCode
		FROM			(
						SELECT
								GLCode,
								GLText,
								MajorGroupCode,
								MajorGroupName,
								SummaryCategory
						FROM		[dbo].[tbPNLCoaMaster]
						WHERE		GLCode LIKE '42%'
						AND			FgActive = 1
		
		) AS MasterCOA
		LEFT JOIN (
				SELECT
							GLCode,
							MIN(GLText) AS GLText,
							SUM(currencyAmount) AS currencyAmount,
							MIN(currencyCode) AS currencyCode
				FROM		[dbo].[tbAdminExpenseData]
				WHERE		FiscalPeriod <= @FiscalPeriodEnd
				AND			FiscalYear = @FiscalYear
				AND			CostCenter = @CostCenter
				GROUP BY    GLCode
		
		
		) AS ytdCalc
		ON ytdCalc.GLCode  = MasterCOA.GLCode
	
	
	
	) AS ytd
	ON currentMonth.GLCode = ytd.GLCode



END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptCertificateOfAnalysis]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Bravura
-- Create date: January 06, 2025
-- Description: Takes IdentifiedStock ID  for Certificate Of Analysis
--				
--				
-- N0te : 
-- =============================================
CREATE   PROCEDURE [dbo].[SP_RptCertificateOfAnalysis]
	-- Add the parameters for the stored procedure here
	@IdentifiedStockID	 varchar(32)					-- IdentifiedStockID
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	-- Container for This SP
	DECLARE @result TABLE (
			num					int,
			analysisInspection	varchar(64),
			unit				varchar(16),
			result				varchar(32),
			spec				varchar(32),
			method				varchar(32)
			);



    -- is The Finding Empty ?
	DECLARE @isFindingExist int = -1;


	-- Check is Finding Data Exist
	-- for afformentioned @IdentifiedStockID
	IF EXISTS(SELECT * 
			  FROM [dbo].[InspectionFinding] 
			  WHERE IdentifiedStockID = @IdentifiedStockID)
		BEGIN
			--INSERT INTO @tempTable (a, b, c, d)
			--SELECT a, b, c, d FROM @tablename WHERE a=1 and c=0
			SELECT @isFindingExist = 1;
			--INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
			--SELECT ;
		END;


	-- No 1 
	INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
	SELECT 1 AS num, 'Lot.No' AS analysisInspection,
		  '-' AS unit, @IdentifiedStockID AS result,
		  '-' AS spec, '-' AS method;

	-- No 2 : Grade
	INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
	SELECT 2 AS num, 'Grade' AS analysisInspection,
		  '-' AS unit, 
		  CASE
			WHEN EXISTS (SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID) THEN 
				(SELECT MaterialID FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID)
			ELSE 'ERROR'
		  END
		  AS result,
		  '-' AS spec, '-' AS method;


	-- No 3 : Quantity
	INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
	SELECT 3 AS num, 'Quantity' AS analysisInspection,
		  '-' AS unit, 
		  CASE
			WHEN EXISTS (SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID) THEN 
				(SELECT CONVERT(varchar, FORMAT(CONVERT(INT, InspectionQuantity),'N0', 'en-US'))  FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID)
			ELSE 'ERROR'
		  END
		  AS result,
		  '-' AS spec, '-' AS method;

	-- NO 4 :
	IF @isFindingExist > -1 
		BEGIN
			DECLARE @FindingIDProcessed table (FindingID varchar(32)
			);

			DECLARE @tempContainer table (
				FindingCode		varchar(32),
				FindingName		varchar(32),
				FindingValue	varchar(32),
				FindingStandard varchar(32),
				FindingMethod	varchar(32)
				)
			WHILE EXISTS(
				SELECT   *
				FROM	[dbo].[InspectionFinding]
				WHERE   FindingID NOT IN (SELECT FindingID FROM @FindingIDProcessed)
				AND		IdentifiedStockID = @IdentifiedStockID
			)
			BEGIN
				DECLARE @CURRENTFindingID varchar(32)= (SELECT TOP(1) FindingID 
														FROM	[dbo].[InspectionFinding] 
														WHERE	FindingID NOT IN (SELECT FindingID FROM @FindingIDProcessed)
														AND		IdentifiedStockID = @IdentifiedStockID
														ORDER   BY FindingCode);


				INSERT INTO @FindingIDProcessed (FindingID) 
				SELECT @CURRENTFindingID AS FindingID;

				INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
				SELECT 4 AS num, 
					CASE 
						WHEN EXISTS (SELECT * FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID) THEN 
							(SELECT FindingName FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID)
						ELSE 'ERROR'
					END				
					AS analysisInspection,
					CASE
						WHEN EXISTS(SELECT * 
									FROM [dbo].[tbInspectionMaster] 
									WHERE FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID))
						THEN (SELECT	FindingUOM
							  FROM		[dbo].[tbInspectionMaster] 
							  WHERE		FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID))
						ELSE '-'
					END
					AS unit, 
					CASE 
						WHEN EXISTS (SELECT * FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID) THEN 
							(SELECT FindingValue FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID)
						ELSE 'ERROR'
					END				
					AS result,
					CASE
						WHEN EXISTS(SELECT * 
									FROM [dbo].[tbInspectionMaster] 
									WHERE FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID))
						THEN (SELECT	FindingSpecification
							  FROM		[dbo].[tbInspectionMaster] 
							  WHERE		FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID))
						ELSE '-'
					END AS spec, '-' AS method;

			END;

		END

	-- Optional 
	ELSE 
		BEGIN
			INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
			SELECT 4 AS num, '-' AS analysisInspection,
				  '-' AS unit,'-' AS result,
				  '-' AS spec, '-' AS method;
		END;


	-- REturn RESULT
	SELECT * FROM @result;

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptCertificateOfAnalysis_ProdDate]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Bravura
-- Create date: January 07, 2025
-- Description: Takes IdentifiedStock ID  for Certificate Of Analysis
--				Information production etc
--				
--				
-- N0te : 
-- =============================================
CREATE   PROCEDURE [dbo].[SP_RptCertificateOfAnalysis_ProdDate]
	-- Add the parameters for the stored procedure here
	@IdentifiedStockID	 varchar(32)					-- IdentifiedStockID

AS
BEGIN

	-- ** Production Date: {} - Lot.No: {}; {}
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	DECLARE @stringResult	varchar(128);
	DECLARE @Grade			varchar(128);
	DECLARE @InspectionID	varchar(32);
	DECLARE @isValid		int = 1;

	IF EXISTS(SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID)
		BEGIN
			DECLARE @ProductType varchar(32)= (SELECT MaterialID FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID);
			DECLARE @ProductDate varchar(64)= FORMAT((SELECT [ProductionDateTime] FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID), 'MMMM dd,yyyy')
			

			SELECT @stringResult = '** Production Date: ' + @ProductType + ' - Lot.No: ' + @IdentifiedStockID + '; ' + @ProductDate;
			SELECT @Grade = @ProductType;
			SELECT @InspectionID = (SELECT InspectionID FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID);
		END
	ELSE
		BEGIN
			SELECT @isValid = 0;
		END


	IF (@isValid > 0)
		BEGIN
		SELECT @IdentifiedStockID AS IdentifiedStockID,
			   @stringResult AS "Result",
			   @Grade		 AS "Grade",
			   @InspectionID AS "InspectionID"
		END
	ELSE
		BEGIN
		SELECT @IdentifiedStockID AS IdentifiedStockID,
			   '-' AS "Result",
			   '-' AS "Grade",
			   '-' AS "InspectionID"
		END

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptCertificateOfAnalysis_ProdDate_nIdentifiedStock]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Bravura
-- Create date: January 07, 2025
-- Description: Takes n number ofIdentifiedStock ID  for Certificate Of Analysis
--				Information production etc
--				
--				
-- N0te :separated by ;
-- =============================================
CREATE   PROCEDURE [dbo].[SP_RptCertificateOfAnalysis_ProdDate_nIdentifiedStock]
	-- Add the parameters for the stored procedure here
	@IdentifiedStockID	 varchar(256)					-- IdentifiedStockID
	-- Multiple separated by ;
AS
BEGIN

	-- ** Production Date: {} - Lot.No: {}; {}
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @IdentifiedStockTable  Table (IdentifiedStock varchar(32));
	DECLARE @ResultSet TABLE (
			IdentifiedStock varchar(32),
			Result			varchar(128),
			Grade			varchar(32),
			InspectionID	varchar(32))

	-- Separating IdentifiedStcokID
	WHILE LEN(@IdentifiedStockID) >  0
		BEGIN
			DECLARE @SEPLocation INT = CHARINDEX(';', @IdentifiedStockID)
			

			IF @SEPLocation > 0 
				BEGIN
				INSERT INTO @IdentifiedStockTable (IdentifiedStock)
				SELECT LEFT(@IdentifiedStockID, @SEPLocation-1)

				SELECT @IdentifiedStockID = RIGHT(@IdentifiedStockID, LEN(@IdentifiedStockID)-CHARINDEX(';', @IdentifiedStockID));
				END
			ELSE
			BEGIN
				INSERT INTO @IdentifiedStockTable (IdentifiedStock)
				SELECT @IdentifiedStockID

				SELECT @IdentifiedStockID = '';
			END
		END

	-- Loop Through IdentifiedStockTable
	WHILE EXISTS(SELECT * FROM @IdentifiedStockTable) 
		BEGIN
			DECLARE @CURRENTIdentifiedStock varchar(256)= (SELECT TOP(1)  IdentifiedStock FROM @IdentifiedStockTable)

			DECLARE @stringResult	varchar(128);
			DECLARE @Grade			varchar(128);
			DECLARE @InspectionID	varchar(32);
			DECLARE @isValid		int = 1;

			IF EXISTS(SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID)
				BEGIN
					DECLARE @ProductType varchar(32)= (SELECT MaterialID FROM [dbo].[Inspection] WHERE IdentifiedStockID = @CURRENTIdentifiedStock);
					DECLARE @ProductDate varchar(64)= FORMAT((SELECT [ProductionDateTime] FROM [dbo].[Inspection] WHERE IdentifiedStockID = @CURRENTIdentifiedStock), 'MMMM dd,yyyy')
			

					SELECT @stringResult = '** Production Date: ' + @ProductType + ' - Lot.No: ' + @CURRENTIdentifiedStock + '; ' + @ProductDate;
					SELECT @Grade = @ProductType;
					SELECT @InspectionID = (SELECT InspectionID FROM [dbo].[Inspection] WHERE IdentifiedStockID = @CURRENTIdentifiedStock);
				END
			ELSE
				BEGIN
					SELECT @isValid = 0;
				END


			IF (@isValid > 0)
				BEGIN
				INSERT INTO @ResultSet
				SELECT @CURRENTIdentifiedStock AS IdentifiedStockID,
					   @stringResult AS "Result",
					   @Grade		 AS "Grade",
					   @InspectionID AS "InspectionID"
				END
			ELSE
				BEGIN
				INSERT INTO @ResultSet
				SELECT @CURRENTIdentifiedStock AS IdentifiedStockID,
					   '-' AS "Result",
					   '-' AS "Grade",
					   '-' AS "InspectionID"
				END

			DELETE FROM  @IdentifiedStockTable WHERE IdentifiedStock = @CURRENTIdentifiedStock
		END




	--SELECT * FROm @IdentifiedStockTable
	SELECT * FROM @ResultSet

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptCertificateOfAnalysis_ThreeID]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Bravura
-- Create date: January 08, 2025
-- Description: Takes 3 Number of IdentifiedStockID  for Certificate Of Analysis
--				a;b;c
--				
-- N0te : separatedby ;
-- =============================================
CREATE     PROCEDURE [dbo].[SP_RptCertificateOfAnalysis_ThreeID]
	-- Add the parameters for the stored procedure here
	@IdentifiedStocksID	 varchar(256)					-- IdentifiedStockID
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	-- Container for This SP
	DECLARE @FinalResult TABLE (
				num					int,
			analysisInspection	varchar(64),
			unit				varchar(16),
			result				varchar(32),
			result2				varchar(32),
			result3				varchar(32),
			spec				varchar(32),
			method				varchar(32)
			);
	


	DECLARE @result TABLE (
			num					int,
			analysisInspection	varchar(64),
			unit				varchar(16),
			result				varchar(32),

			spec				varchar(32),
			method				varchar(32)
			);

	DECLARE @TEMPresult TABLE (
			num					int,
			analysisInspection	varchar(64),
			unit				varchar(16),
			result				varchar(32),
			spec				varchar(32),
			method				varchar(32)
			);

	DECLARE @TEMPresult2 TABLE (
			num					int,
			analysisInspection	varchar(64),
			unit				varchar(16),
			result				varchar(32),
			spec				varchar(32),
			method				varchar(32)
			);

	DECLARE @IdentifiedStockID	varchar(32),
		    @IdentifiedStockID2 varchar(32),
			@IdentifiedStockID3 varchar(32)



	DECLARE @IdentifiedStockTable  Table (IdentifiedStock varchar(32));

	-- Separating IdentifiedStcokID
	WHILE LEN(@IdentifiedStocksID) >  0
		BEGIN
			DECLARE @SEPLocation INT = CHARINDEX(';', @IdentifiedStocksID)
			

			IF @SEPLocation > 0 
				BEGIN
				INSERT INTO @IdentifiedStockTable (IdentifiedStock)
				SELECT LEFT(@IdentifiedStocksID, @SEPLocation-1)

				SELECT @IdentifiedStocksID = RIGHT(@IdentifiedStocksID, LEN(@IdentifiedStocksID)-CHARINDEX(';', @IdentifiedStocksID));
				END
			ELSE
			BEGIN
				INSERT INTO @IdentifiedStockTable (IdentifiedStock)
				SELECT @IdentifiedStocksID

				SELECT @IdentifiedStocksID = '';
			END
		END


	SELECT @IdentifiedStockID = (SELECT TOP(1) IdentifiedStock FROM @IdentifiedStockTable)
	DELETE FROM @IdentifiedStockTable WHERE IdentifiedStock = @IdentifiedStockID

	SELECT @IdentifiedStockID2 = (SELECT TOP(1) IdentifiedStock FROM @IdentifiedStockTable WHERE IdentifiedStock <> @IdentifiedStockID)
	DELETE FROM @IdentifiedStockTable WHERE IdentifiedStock = @IdentifiedStockID2
	
	SELECT @IdentifiedStockID3 = (SELECT TOP(1) IdentifiedStock 
								  FROM @IdentifiedStockTable 
								  WHERE IdentifiedStock <> @IdentifiedStockID 
								  OR   IdentifiedStock <> @IdentifiedStockID2)
    
	
	-- is The Finding Empty ?
	DECLARE @isFindingExist int = -1;


	-- Check is Finding Data Exist
	-- for afformentioned @IdentifiedStockID
	IF EXISTS(SELECT * 
			  FROM [dbo].[InspectionFinding] 
			  WHERE IdentifiedStockID = @IdentifiedStockID)
		BEGIN
			--INSERT INTO @tempTable (a, b, c, d)
			--SELECT a, b, c, d FROM @tablename WHERE a=1 and c=0
			SELECT @isFindingExist = 1;
			--INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
			--SELECT ;
		END;

	

	-- MAIN
	-- No 1 
	INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
	SELECT 1 AS num, 'Lot.No' AS analysisInspection,
		  '-' AS unit, @IdentifiedStockID AS result,
		  '-' AS spec, '-' AS method;

	-- No 2 : Grade
	INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
	SELECT 2 AS num, 'Grade' AS analysisInspection,
		  '-' AS unit, 
		  CASE
			WHEN EXISTS (SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID) THEN 
				(SELECT MaterialID FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID)
			ELSE 'ERROR'
		  END
		  AS result,
		  '-' AS spec, '-' AS method;

	-- No 3 : Quantity
	INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
	SELECT 3 AS num, 'Quantity' AS analysisInspection,
		  '-' AS unit, 
		  CASE
			WHEN EXISTS (SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID) THEN 
				(SELECT CONVERT(varchar, FORMAT(CONVERT(INT, InspectionQuantity),'N0', 'en-US'))  FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID)
			ELSE 'ERROR'
		  END
		  AS result,
		  '-' AS spec, '-' AS method;

	-- NO 4 :
	IF @isFindingExist > -1 
		BEGIN
			DECLARE @FindingIDProcessed table (FindingID varchar(32)
			);

			DECLARE @tempContainer table (
				FindingCode		varchar(32),
				FindingName		varchar(32),
				FindingValue	varchar(32),
				FindingStandard varchar(32),
				FindingMethod	varchar(32)
				)
			WHILE EXISTS(
				SELECT   *
				FROM	[dbo].[InspectionFinding]
				WHERE   FindingID NOT IN (SELECT FindingID FROM @FindingIDProcessed)
				AND		IdentifiedStockID = @IdentifiedStockID
			)
			BEGIN
				DECLARE @CURRENTFindingID varchar(32)= (SELECT TOP(1) FindingID 
														FROM	[dbo].[InspectionFinding] 
														WHERE	FindingID NOT IN (SELECT FindingID FROM @FindingIDProcessed)
														AND		IdentifiedStockID = @IdentifiedStockID
														ORDER   BY FindingCode);


				INSERT INTO @FindingIDProcessed (FindingID) 
				SELECT @CURRENTFindingID AS FindingID;

				INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
				SELECT 4 AS num, 
					CASE 
						WHEN EXISTS (SELECT * FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID) THEN 
							(SELECT FindingName FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID)
						ELSE 'ERROR'
					END				
					AS analysisInspection,
					CASE
						WHEN EXISTS(SELECT * 
									FROM [dbo].[tbInspectionMaster] 
									WHERE FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID))
						THEN (SELECT	FindingUOM
							  FROM		[dbo].[tbInspectionMaster] 
							  WHERE		FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID))
						ELSE '-'
					END
					AS unit, 
					CASE 
						WHEN EXISTS (SELECT * FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID) THEN 
							(SELECT FindingValue FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID)
						ELSE 'ERROR'
					END				
					AS result,
					CASE
						WHEN EXISTS(SELECT * 
									FROM [dbo].[tbInspectionMaster] 
									WHERE FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID))
						THEN (SELECT	FindingSpecification
							  FROM		[dbo].[tbInspectionMaster] 
							  WHERE		FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID))
						ELSE '-'
					END AS spec, '-' AS method;

			END;

		END

	-- Optional 
	ELSE 
		BEGIN
			INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
			SELECT 4 AS num, '-' AS analysisInspection,
				  '-' AS unit,'-' AS result,
				  '-' AS spec, '-' AS method;
		END;

	-- SUB -- TEMP
	-- for afformentioned @IdentifiedStockID
	IF EXISTS(SELECT * 
			  FROM [dbo].[InspectionFinding] 
			  WHERE IdentifiedStockID = @IdentifiedStockID2)
		BEGIN
			--INSERT INTO @tempTable (a, b, c, d)
			--SELECT a, b, c, d FROM @tablename WHERE a=1 and c=0
			SELECT @isFindingExist = 1;
			--INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
			--SELECT ;
		END;

	-- No 1 
	INSERT INTO @TEMPresult (num, analysisInspection, unit, result, spec, method)
	SELECT 1 AS num, 'Lot.No' AS analysisInspection,
		  '-' AS unit, @IdentifiedStockID2 AS result,
		  '-' AS spec, '-' AS method;

	-- No 2 : Grade
	INSERT INTO @TEMPresult (num, analysisInspection, unit, result, spec, method)
	SELECT 2 AS num, 'Grade' AS analysisInspection,
		  '-' AS unit, 
		  CASE
			WHEN EXISTS (SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID2) THEN 
				(SELECT MaterialID FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID2)
			ELSE 'ERROR'
		  END
		  AS result,
		  '-' AS spec, '-' AS method;

	-- No 3 : Quantity
	INSERT INTO @TEMPresult (num, analysisInspection, unit, result, spec, method)
	SELECT 3 AS num, 'Quantity' AS analysisInspection,
		  '-' AS unit, 
		  CASE
			WHEN EXISTS (SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID2) THEN 
				(SELECT CONVERT(varchar, FORMAT(CONVERT(INT, InspectionQuantity),'N0', 'en-US'))  
				 FROM [dbo].[Inspection] 
				 WHERE IdentifiedStockID = @IdentifiedStockID2)
			ELSE 'ERROR'
		  END
		  AS result,
		  '-' AS spec, '-' AS method;

	-- NO 4 :
	IF @isFindingExist > -1 
		BEGIN
			DECLARE @FindingIDProcessed2 table (FindingID varchar(32)
			);

			DECLARE @tempContainer2 table (
				FindingCode		varchar(32),
				FindingName		varchar(32),
				FindingValue	varchar(32),
				FindingStandard varchar(32),
				FindingMethod	varchar(32)
				)
			WHILE EXISTS(
				SELECT   *
				FROM	[dbo].[InspectionFinding]
				WHERE   FindingID NOT IN (SELECT FindingID FROM @FindingIDProcessed2)
				AND		IdentifiedStockID = @IdentifiedStockID2
			)
			BEGIN
				DECLARE @CURRENTFindingID2 varchar(32)= (SELECT TOP(1) FindingID 
														FROM	[dbo].[InspectionFinding] 
														WHERE	FindingID NOT IN (SELECT FindingID FROM @FindingIDProcessed2)
														AND		IdentifiedStockID = @IdentifiedStockID2
														ORDER   BY FindingCode);


				INSERT INTO @FindingIDProcessed2 (FindingID) 
				SELECT @CURRENTFindingID2 AS FindingID;

				INSERT INTO @TEMPresult (num, analysisInspection, unit, result, spec, method)
				SELECT 4 AS num, 
					CASE 
						WHEN EXISTS (SELECT * FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2) THEN 
							(SELECT FindingName FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2)
						ELSE 'ERROR'
					END				
					AS analysisInspection,
					CASE
						WHEN EXISTS(SELECT * 
									FROM [dbo].[tbInspectionMaster] 
									WHERE FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2))
						THEN (SELECT	FindingUOM
							  FROM		[dbo].[tbInspectionMaster] 
							  WHERE		FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2))
						ELSE '-'
					END
					AS unit, 
					CASE 
						WHEN EXISTS (SELECT * FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2) THEN 
							(SELECT FindingValue FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2)
						ELSE 'ERROR'
					END				
					AS result,
					CASE
						WHEN EXISTS(SELECT * 
									FROM [dbo].[tbInspectionMaster] 
									WHERE FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2))
						THEN (SELECT	FindingSpecification
							  FROM		[dbo].[tbInspectionMaster] 
							  WHERE		FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2))
						ELSE '-'
					END AS spec, '-' AS method;

			END;

		END

	-- Optional 
	ELSE 
		BEGIN
			INSERT INTO @TEMPresult (num, analysisInspection, unit, result, spec, method)
			SELECT 4 AS num, '-' AS analysisInspection,
				  '-' AS unit,'-' AS result,
				  '-' AS spec, '-' AS method;
		END;



-- SUB -- TEMP!!!!!!!!!!!!!!!!!!!3
	-- for afformentioned @IdentifiedStockID
	IF EXISTS(SELECT * 
			  FROM [dbo].[InspectionFinding] 
			  WHERE IdentifiedStockID = @IdentifiedStockID3)
		BEGIN
			--INSERT INTO @tempTable (a, b, c, d)
			--SELECT a, b, c, d FROM @tablename WHERE a=1 and c=0
			SELECT @isFindingExist = 1;
			--INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
			--SELECT ;
		END;

	-- No 1 
	INSERT INTO @TEMPresult2 (num, analysisInspection, unit, result, spec, method)
	SELECT 1 AS num, 'Lot.No' AS analysisInspection,
		  '-' AS unit, @IdentifiedStockID3 AS result,
		  '-' AS spec, '-' AS method;

	-- No 2 : Grade
	INSERT INTO @TEMPresult2 (num, analysisInspection, unit, result, spec, method)
	SELECT 2 AS num, 'Grade' AS analysisInspection,
		  '-' AS unit, 
		  CASE
			WHEN EXISTS (SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID3) THEN 
				(SELECT MaterialID FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID3)
			ELSE 'ERROR'
		  END
		  AS result,
		  '-' AS spec, '-' AS method;

	-- No 3 : Quantity
	INSERT INTO @TEMPresult2 (num, analysisInspection, unit, result, spec, method)
	SELECT 3 AS num, 'Quantity' AS analysisInspection,
		  '-' AS unit, 
		  CASE
			WHEN EXISTS (SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID3) THEN 
				(SELECT CONVERT(varchar, FORMAT(CONVERT(INT, InspectionQuantity),'N0', 'en-US'))  
				 FROM [dbo].[Inspection] 
				 WHERE IdentifiedStockID = @IdentifiedStockID3)
			ELSE 'ERROR'
		  END
		  AS result,
		  '-' AS spec, '-' AS method;

	-- NO 4 :
	IF @isFindingExist > -1 
		BEGIN
			--DECLARE @FindingIDProcessed2 table (FindingID varchar(32)
			--);

			DELETE FROM @FindingIDProcessed;
			DELETE FROM @tempContainer2;
			--DECLARE @tempContainer2 table (
			--	FindingCode		varchar(32),
			--	FindingName		varchar(32),
			--	FindingValue	varchar(32),
			--	FindingStandard varchar(32),
			--	FindingMethod	varchar(32)
			--	)
			WHILE EXISTS(
				SELECT   *
				FROM	[dbo].[InspectionFinding]
				WHERE   FindingID NOT IN (SELECT FindingID FROM @FindingIDProcessed2)
				AND		IdentifiedStockID = @IdentifiedStockID2
			)
			BEGIN
				SELECT @CURRENTFindingID2 = (SELECT TOP(1) FindingID 
														FROM	[dbo].[InspectionFinding] 
														WHERE	FindingID NOT IN (SELECT FindingID FROM @FindingIDProcessed2)
														AND		IdentifiedStockID = @IdentifiedStockID2
														ORDER   BY FindingCode);


				INSERT INTO @FindingIDProcessed2 (FindingID) 
				SELECT @CURRENTFindingID2 AS FindingID;

				INSERT INTO @TEMPresult2 (num, analysisInspection, unit, result, spec, method)
				SELECT 4 AS num, 
					CASE 
						WHEN EXISTS (SELECT * FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2) THEN 
							(SELECT FindingName FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2)
						ELSE 'ERROR'
					END				
					AS analysisInspection,
					CASE
						WHEN EXISTS(SELECT * 
									FROM [dbo].[tbInspectionMaster] 
									WHERE FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2))
						THEN (SELECT	FindingUOM
							  FROM		[dbo].[tbInspectionMaster] 
							  WHERE		FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2))
						ELSE '-'
					END
					AS unit, 
					CASE 
						WHEN EXISTS (SELECT * FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2) THEN 
							(SELECT FindingValue FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2)
						ELSE 'ERROR'
					END				
					AS result,
					CASE
						WHEN EXISTS(SELECT * 
									FROM [dbo].[tbInspectionMaster] 
									WHERE FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2))
						THEN (SELECT	FindingSpecification
							  FROM		[dbo].[tbInspectionMaster] 
							  WHERE		FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2))
						ELSE '-'
					END AS spec, '-' AS method;

			END;

		END

	-- Optional 
	ELSE 
		BEGIN
			INSERT INTO @TEMPresult2 (num, analysisInspection, unit, result, spec, method)
			SELECT 4 AS num, '-' AS analysisInspection,
				  '-' AS unit,'-' AS result,
				  '-' AS spec, '-' AS method;
		END;


	--FINAL OPERATION
	INSERT INTO @FinalResult (num, analysisInspection, unit, result,result2,result3, spec, method)
	SELECT 
		1		AS num, 
		(SELECT analysisInspection FROM @result WHERE num = 1)		AS analysisInspection,
		'-' AS unit,
		(SELECT result FROM @result WHERE num = 1) AS result,
		(SELECT result FROM @TEMPresult WHERE num = 1) AS result2,
		(SELECT result FROM @TEMPresult2 WHERE num = 1) AS result3,
		'-' AS spec, '-' AS method;

	INSERT INTO @FinalResult (num, analysisInspection, unit, result,result2,result3, spec, method)
	SELECT 
		2		AS num, 
		(SELECT analysisInspection FROM @result WHERE num = 2)		AS analysisInspection,
		'-' AS unit,
		(SELECT result FROM @result WHERE num = 2) AS result,
		(SELECT result FROM @TEMPresult WHERE num = 2) AS result2,
		(SELECT result FROM @TEMPresult2 WHERE num = 2) AS result3,
		'-' AS spec, '-' AS method;

	INSERT INTO @FinalResult (num, analysisInspection, unit, result,result2,result3, spec, method)
	SELECT 
		3		AS num, 
		(SELECT analysisInspection FROM @result WHERE num = 3)		AS analysisInspection,
		'-' AS unit,
		(SELECT result FROM @result WHERE num = 3) AS result,
		(SELECT result FROM @TEMPresult WHERE num = 3) AS result2,
		(SELECT result FROM @TEMPresult2 WHERE num = 3) AS result3,
		'-' AS spec, '-' AS method;

	
	

	--
	SELECT * FROM @FinalResult

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptCertificateOfAnalysis_TwoID]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Bravura
-- Create date: January 08, 2025
-- Description: Takes n Number of IdentifiedStockID  for Certificate Of Analysis
--				
--				
-- N0te : separatedby ;
-- =============================================
CREATE     PROCEDURE [dbo].[SP_RptCertificateOfAnalysis_TwoID]
	-- Add the parameters for the stored procedure here
	@IdentifiedStocksID	 varchar(256)					-- IdentifiedStockID
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
	-- Container for This SP
	DECLARE @result TABLE (
			num					int,
			analysisInspection	varchar(64),
			unit				varchar(16),
			result				varchar(32),

			spec				varchar(32),
			method				varchar(32)
			);

	DECLARE @TEMPresult TABLE (
			num					int,
			analysisInspection	varchar(64),
			unit				varchar(16),
			result				varchar(32),
			spec				varchar(32),
			method				varchar(32)
			);

	DECLARE @IdentifiedStockID	varchar(32),
		    @IdentifiedStockID2 varchar(32)



	DECLARE @IdentifiedStockTable  Table (IdentifiedStock varchar(32));

	-- Separating IdentifiedStcokID
	WHILE LEN(@IdentifiedStocksID) >  0
		BEGIN
			DECLARE @SEPLocation INT = CHARINDEX(';', @IdentifiedStocksID)
			

			IF @SEPLocation > 0 
				BEGIN
				INSERT INTO @IdentifiedStockTable (IdentifiedStock)
				SELECT LEFT(@IdentifiedStocksID, @SEPLocation-1)

				SELECT @IdentifiedStocksID = RIGHT(@IdentifiedStocksID, LEN(@IdentifiedStocksID)-CHARINDEX(';', @IdentifiedStocksID));
				END
			ELSE
			BEGIN
				INSERT INTO @IdentifiedStockTable (IdentifiedStock)
				SELECT @IdentifiedStocksID

				SELECT @IdentifiedStocksID = '';
			END
		END


	SELECT @IdentifiedStockID = (SELECT TOP(1) IdentifiedStock FROM @IdentifiedStockTable)
	SELECT @IdentifiedStockID2 = (SELECT TOP(1) IdentifiedStock FROM @IdentifiedStockTable WHERE IdentifiedStock <> @IdentifiedStockID)
    -- is The Finding Empty ?
	DECLARE @isFindingExist int = -1;


	-- Check is Finding Data Exist
	-- for afformentioned @IdentifiedStockID
	IF EXISTS(SELECT * 
			  FROM [dbo].[InspectionFinding] 
			  WHERE IdentifiedStockID = @IdentifiedStockID)
		BEGIN
			--INSERT INTO @tempTable (a, b, c, d)
			--SELECT a, b, c, d FROM @tablename WHERE a=1 and c=0
			SELECT @isFindingExist = 1;
			--INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
			--SELECT ;
		END;

	

	-- MAIN
	-- No 1 
	INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
	SELECT 1 AS num, 'Lot.No' AS analysisInspection,
		  '-' AS unit, @IdentifiedStockID AS result,
		  '-' AS spec, '-' AS method;

	-- No 2 : Grade
	INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
	SELECT 2 AS num, 'Grade' AS analysisInspection,
		  '-' AS unit, 
		  CASE
			WHEN EXISTS (SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID) THEN 
				(SELECT MaterialID FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID)
			ELSE 'ERROR'
		  END
		  AS result,
		  '-' AS spec, '-' AS method;

	-- No 3 : Quantity
	INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
	SELECT 3 AS num, 'Quantity' AS analysisInspection,
		  '-' AS unit, 
		  CASE
			WHEN EXISTS (SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID) THEN 
				(SELECT CONVERT(varchar, FORMAT(CONVERT(INT, InspectionQuantity),'N0', 'en-US'))  FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID)
			ELSE 'ERROR'
		  END
		  AS result,
		  '-' AS spec, '-' AS method;

	-- NO 4 :
	IF @isFindingExist > -1 
		BEGIN
			DECLARE @FindingIDProcessed table (FindingID varchar(32)
			);

			DECLARE @tempContainer table (
				FindingCode		varchar(32),
				FindingName		varchar(32),
				FindingValue	varchar(32),
				FindingStandard varchar(32),
				FindingMethod	varchar(32)
				)
			WHILE EXISTS(
				SELECT   *
				FROM	[dbo].[InspectionFinding]
				WHERE   FindingID NOT IN (SELECT FindingID FROM @FindingIDProcessed)
				AND		IdentifiedStockID = @IdentifiedStockID
			)
			BEGIN
				DECLARE @CURRENTFindingID varchar(32)= (SELECT TOP(1) FindingID 
														FROM	[dbo].[InspectionFinding] 
														WHERE	FindingID NOT IN (SELECT FindingID FROM @FindingIDProcessed)
														AND		IdentifiedStockID = @IdentifiedStockID
														ORDER   BY FindingCode);


				INSERT INTO @FindingIDProcessed (FindingID) 
				SELECT @CURRENTFindingID AS FindingID;

				INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
				SELECT 4 AS num, 
					CASE 
						WHEN EXISTS (SELECT * FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID) THEN 
							(SELECT FindingName FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID)
						ELSE 'ERROR'
					END				
					AS analysisInspection,
					CASE
						WHEN EXISTS(SELECT * 
									FROM [dbo].[tbInspectionMaster] 
									WHERE FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID))
						THEN (SELECT	FindingUOM
							  FROM		[dbo].[tbInspectionMaster] 
							  WHERE		FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID))
						ELSE '-'
					END
					AS unit, 
					CASE 
						WHEN EXISTS (SELECT * FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID) THEN 
							(SELECT FindingValue FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID)
						ELSE 'ERROR'
					END				
					AS result,
					CASE
						WHEN EXISTS(SELECT * 
									FROM [dbo].[tbInspectionMaster] 
									WHERE FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID))
						THEN (SELECT	FindingSpecification
							  FROM		[dbo].[tbInspectionMaster] 
							  WHERE		FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID))
						ELSE '-'
					END AS spec, '-' AS method;

			END;

		END

	-- Optional 
	ELSE 
		BEGIN
			INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
			SELECT 4 AS num, '-' AS analysisInspection,
				  '-' AS unit,'-' AS result,
				  '-' AS spec, '-' AS method;
		END;

	-- SUB -- TEMP
	-- for afformentioned @IdentifiedStockID
	IF EXISTS(SELECT * 
			  FROM [dbo].[InspectionFinding] 
			  WHERE IdentifiedStockID = @IdentifiedStockID2)
		BEGIN
			--INSERT INTO @tempTable (a, b, c, d)
			--SELECT a, b, c, d FROM @tablename WHERE a=1 and c=0
			SELECT @isFindingExist = 1;
			--INSERT INTO @result (num, analysisInspection, unit, result, spec, method)
			--SELECT ;
		END;

	-- No 1 
	INSERT INTO @TEMPresult (num, analysisInspection, unit, result, spec, method)
	SELECT 1 AS num, 'Lot.No' AS analysisInspection,
		  '-' AS unit, @IdentifiedStockID2 AS result,
		  '-' AS spec, '-' AS method;

	-- No 2 : Grade
	INSERT INTO @TEMPresult (num, analysisInspection, unit, result, spec, method)
	SELECT 2 AS num, 'Grade' AS analysisInspection,
		  '-' AS unit, 
		  CASE
			WHEN EXISTS (SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID2) THEN 
				(SELECT MaterialID FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID2)
			ELSE 'ERROR'
		  END
		  AS result,
		  '-' AS spec, '-' AS method;

	-- No 3 : Quantity
	INSERT INTO @TEMPresult (num, analysisInspection, unit, result, spec, method)
	SELECT 3 AS num, 'Quantity' AS analysisInspection,
		  '-' AS unit, 
		  CASE
			WHEN EXISTS (SELECT * FROM [dbo].[Inspection] WHERE IdentifiedStockID = @IdentifiedStockID2) THEN 
				(SELECT CONVERT(varchar, FORMAT(CONVERT(INT, InspectionQuantity),'N0', 'en-US'))  
				 FROM [dbo].[Inspection] 
				 WHERE IdentifiedStockID = @IdentifiedStockID2)
			ELSE 'ERROR'
		  END
		  AS result,
		  '-' AS spec, '-' AS method;

	-- NO 4 :
	IF @isFindingExist > -1 
		BEGIN
			DECLARE @FindingIDProcessed2 table (FindingID varchar(32)
			);

			DECLARE @tempContainer2 table (
				FindingCode		varchar(32),
				FindingName		varchar(32),
				FindingValue	varchar(32),
				FindingStandard varchar(32),
				FindingMethod	varchar(32)
				)
			WHILE EXISTS(
				SELECT   *
				FROM	[dbo].[InspectionFinding]
				WHERE   FindingID NOT IN (SELECT FindingID FROM @FindingIDProcessed2)
				AND		IdentifiedStockID = @IdentifiedStockID2
			)
			BEGIN
				DECLARE @CURRENTFindingID2 varchar(32)= (SELECT TOP(1) FindingID 
														FROM	[dbo].[InspectionFinding] 
														WHERE	FindingID NOT IN (SELECT FindingID FROM @FindingIDProcessed2)
														AND		IdentifiedStockID = @IdentifiedStockID2
														ORDER   BY FindingCode);


				INSERT INTO @FindingIDProcessed2 (FindingID) 
				SELECT @CURRENTFindingID2 AS FindingID;

				INSERT INTO @TEMPresult (num, analysisInspection, unit, result, spec, method)
				SELECT 4 AS num, 
					CASE 
						WHEN EXISTS (SELECT * FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2) THEN 
							(SELECT FindingName FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2)
						ELSE 'ERROR'
					END				
					AS analysisInspection,
					CASE
						WHEN EXISTS(SELECT * 
									FROM [dbo].[tbInspectionMaster] 
									WHERE FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2))
						THEN (SELECT	FindingUOM
							  FROM		[dbo].[tbInspectionMaster] 
							  WHERE		FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2))
						ELSE '-'
					END
					AS unit, 
					CASE 
						WHEN EXISTS (SELECT * FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2) THEN 
							(SELECT FindingValue FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2)
						ELSE 'ERROR'
					END				
					AS result,
					CASE
						WHEN EXISTS(SELECT * 
									FROM [dbo].[tbInspectionMaster] 
									WHERE FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2))
						THEN (SELECT	FindingSpecification
							  FROM		[dbo].[tbInspectionMaster] 
							  WHERE		FindingCode = (SELECT FindingCode FROM [dbo].[InspectionFinding] WHERE FindingID = @CURRENTFindingID2))
						ELSE '-'
					END AS spec, '-' AS method;

			END;

		END

	-- Optional 
	ELSE 
		BEGIN
			INSERT INTO @TEMPresult (num, analysisInspection, unit, result, spec, method)
			SELECT 4 AS num, '-' AS analysisInspection,
				  '-' AS unit,'-' AS result,
				  '-' AS spec, '-' AS method;
		END;



	--FINAL OPERATION

	IF (SELECT COUNT(*) FROM @result WHERE num = 4) >= 
	   (SELECT COUNT(*) FROM @TEMPresult WHERE num = 4)
		BEGIN
		-- REturn RESULT
		SELECT 
			rs.num,
			rs.analysisInspection,
			rs.result,
			ISNULL(rs2.result, '-') AS "result2",
			rs.spec,
			rs.unit,
			rs.method
		FROM @result AS rs
		LEFT JOIN @TEMPresult AS rs2
		ON rs.analysisInspection = rs2.analysisInspection;
		END
	ELSE
		BEGIN
		SELECT 
			rs.num,
			rs.analysisInspection,
			rs.result,
			ISNULL(rs2.result, '-') AS "result2",
			rs.spec,
			rs.unit,
			rs.method
		FROM @TEMPresult AS rs
		LEFT JOIN @result AS rs2
		ON rs.analysisInspection = rs2.analysisInspection;
		END


END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptListCustInv]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_RptListCustInv] 
  	@Start 		DateTime,    
  	@End 		DateTime,    
	@CurrencyType	INT,
	@ReportType	INT,
	@Str1 		VarChar(8000),    
  	@Str2 		VarChar(8000),    
	@UserId	VARCHAR(30)
AS

--[SP_RptListCustInv] '20240701','20240710',0,1,'','','Die'


DECLARE @Home	VarChar(10)

CREATE TABLE #Rpt
(
	TransNmbr	Varchar(20) NULL,
	TransDate	Date NULL,
	CustCode	VARCHAR(20) NULL,
	CustName	VARCHAR(180) NULL,	
	
	Term		VARCHAR(20) NULL,
	CurrCode	VarChar(10) NULL,
	ForexRate	Numeric(18,4) NULL,
	BaseForex	NUMERIC(18,4) NULL,
	PPNForex	NUMERIC(18,4) NULL,
	TotalForex	NUMERIC(18,4) NULL,
	
	DONo		VARCHAR(30) NULL,
	ProductCode	VARCHAR(30) NULL,
	ProductName	VARCHAR(180) NULL,
	Qty			NUMERIC(18,4) NULL,
	Unit		VARCHAR(10) NULL,
	PriceForex	NUMERIC(18,4) NULL,
	AmountForex	NUMERIC(18,4) NULL,
	RemarkDt	VARCHAR(255) NULL
)

DECLARE @SQL VarChar(8000)    
SELECT @SQL =    
'INSERT INTO #RPT(TransNmbr,TransDate, CustCode, CustName, CurrCode, Term, ForexRate ,BaseForex,  PPNForex, TotalForex)
 SELECT DISTINCT A.InvoiceID,A.InvoiceDate,A.CompanyCode,A.CustomerName,A.CurrencyCode,A.TermCode,0,A.TotalNetAmount,A.TotalTaxAmount,A.TotalGrossAmount
 FROM VW_RPTListCustInv A 
 WHERE A.InvoiceDate BETWEEN '''+Convert(Varchar(12),@Start,101)+''' and '''+Convert(Varchar(12),@End,101)+''' '+@Str1+@Str2+  
' ORDER BY A.InvoiceID' 
EXEC (@SQL)    



IF @ReportType = 0 BEGIN
	SELECT distinct TransNmbr,TransDate, CustCode + ' - ' + CustName AS Customer, 
	Term, CurrCode, ForexRate, BaseForex, PPNForex, TotalForex 
	FROM #Rpt	
	ORDER BY CurrCode, TransNmbr
END ELSE Begin
	SELECT *
	FROM #Rpt
	ORDER BY CurrCode, TransNmbr
END

DROP Table #RPT

GO
/****** Object:  StoredProcedure [dbo].[SP_RptPNL_CalculatePerFiscalPeriod]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author		  :	Bravura
-- Create date	  : Dec 23, 2024
-- Modified date  : Dec 27,2024
-- Description:	Calculate Monthly Profit and lost 
--				for prev and this month movement
--				Using 3 param, fiscal month, year, and a multipplier
--				Multiplier for starting fiscal year = 0;
--				otherwise its 1	

-- NOte			 : multiplie must always 1, or dnot included
-- =============================================
CREATE   PROCEDURE [dbo].[SP_RptPNL_CalculatePerFiscalPeriod] 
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



--- CurrentMonth

	SELECT			
					tpcm.GLText,
					tpcm.GLCode,
					tpcm.MajorGroupCode,
					tpcm.MajorGroupName,
					ISNULL(tPR.FiscalPeriod, 97) AS "FiscalPeriod",
					ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
					ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
					ISNULL(tPR.periodBalance, 0) AS "periodBalance",
					ISNULL(tPR.CalculationPosition, 'BCurrently') AS "CalculationPosition"
	FROM			dbo.tbPNLCoaMaster AS tpcm
	LEFT JOIN		(
						-- CurrentMonth
						SELECT	 
								97 AS FiscalPeriod,
								FiscalYear,
								GLCode,
								(SUBSTRING(GLCode, 1,4))AS GLGroup,
								MIN(currencyCode) AS currencyCode,
								MIN(GLText) AS GLText,
								SUM(currencyAmount) * @multiplier  AS periodBalance,
								'BCurrently' AS CalculationPosition
						FROM	 [dbo].[tbPNLReport] AS tPR
						WHERE	 tPR.FiscalPeriod = @FiscalPeriod
						AND		 tPR.FiscalYear = @FiscalYear
						GROUP BY GLCode,FiscalPeriod,FiscalYear
					) AS tPR
	ON				tPR.GLCode = tpcm.GLCode
	WHERE			tpcm.FgActive = 1
	--- END of Current Month

	UNION

	---- Year to Previous  Month 
	SELECT			
					tpcm.GLText,
					tpcm.GLCode,
					tpcm.MajorGroupCode,
					tpcm.MajorGroupName,
					ISNULL(tPR.FiscalPeriod, 98) AS "FiscalPeriod",
					ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
					ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
					ISNULL(tPR.periodBalance, 0) AS "periodBalance",
					ISNULL(tPR.CalculationPosition, 'AYearToPrevious') AS "CalculationPosition"
	FROM			dbo.tbPNLCoaMaster AS tpcm
	LEFT JOIN		(
					---- Year to Previous  Month 
					SELECT	 
							98 AS FiscalPeriod,
							FiscalYear,
							GLCode,
							(SUBSTRING(GLCode, 1,4))AS GLGroup,
							MIN(currencyCode) AS currencyCode,
							MIN(GLText) AS GLText,
							SUM(currencyAmount) * @prevMult  AS periodBalance,
							'AYearToPrevious' AS CalculationPosition
					FROM	 [dbo].[tbPNLReport] AS tPR
					WHERE	 tPR.FiscalPeriod <= @prevPeriod
					AND		 tPR.FiscalYear = @FiscalYear
					GROUP BY GLCode,FiscalYear
					) AS tPR
	ON				tPR.GLCode = tpcm.GLCode
	WHERE			tpcm.FgActive = 1

	--- END of Year to Previous  Month 
	
	UNION

	-- Year To Date
	SELECT			
					tpcm.GLText,
					tpcm.GLCode,
					tpcm.MajorGroupCode,
					tpcm.MajorGroupName,
					ISNULL(tPR.FiscalPeriod, 99) AS "FiscalPeriod",
					ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
					ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
					ISNULL(tPR.periodBalance, 0) AS "periodBalance",
					ISNULL(tPR.CalculationPosition, 'CYearToDate') AS "CalculationPosition"
	FROM			dbo.tbPNLCoaMaster AS tpcm
	LEFT JOIN		(
					---- YEAR TO DATE
						SELECT	 
								99 AS FiscalPeriod,
								FiscalYear,
								GLCode,
								(SUBSTRING(GLCode, 1,4))AS GLGroup,
								MIN(currencyCode) AS currencyCode,
								MIN(GLText) AS GLText,
								SUM(currencyAmount) * @multiplier  AS periodBalance,
								'CYearToDate' AS CalculationPosition
						FROM	 [dbo].[tbPNLReport] AS tPR
						WHERE	 tPR.FiscalPeriod <= @FiscalPeriod
						AND		 tPR.FiscalYear = @FiscalYear
						GROUP BY GLCode,FiscalYear
					) AS tPR
	ON				tPR.GLCode = tpcm.GLCode
	WHERE			tpcm.FgActive = 1


	-- END OF YEAR TO DATE
END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptPNL_CalculatePerFiscalPeriod_Interval]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author		  :	Bravura
-- Create date	  : Jan 3, 2025
-- Modified date  : Jan 3, 2025
-- Description:	Calculate Period Profit and lost 
--				for prev and this month movement
--				Using 4 param, fiscal month start, fiscal month End, 
--				year, divider, and a multipplier
--				Multiplier for starting fiscal year = 0;
--				otherwise its 1	
--
-- N0te			 : multiplie must always 1, or dnot included
-- =============================================
CREATE     PROCEDURE [dbo].[SP_RptPNL_CalculatePerFiscalPeriod_Interval] 
	-- Add the parameters for the stored procedure here
	@FiscalPeriodStart int,					-- Month Start
	@FiscalPeriodEnd int,					-- Month End
	@FiscalYear int,						-- Year
	@divider int = 1,						-- Divider
	@multiplier int = 1						-- Multiplier
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @prevMult int = 1;
	DECLARE @prevPeriod int = -1;

	-- Calculate	prevMult(Previous Month Multiplier)
	--				prevPeriod(Previous Month -> int)
	IF (@FiscalPeriodStart - 1 )= 0 
		BEGIN
			SELECT @prevMult = 0;
			SELECT @prevPeriod = 1;
		END
	ELSE 
		BEGIN
			SELECT @prevMult = 1;
			SELECT @prevPeriod = @FiscalPeriodStart - 1;
		END

	-- Whole Table
	SELECT
		Curr.GLText,
		Curr.GLCode,
		Curr.MajorGroupCode,
		Curr.MajorGroupName,
		@FiscalPeriodEnd AS "FiscalPeriod",
		Curr.FiscalYear,
		Curr.currencyCode,
		Curr.periodBalance / @divider AS "CurrentMonthBalance",
		Prev.periodBalance / @divider AS "YearToPreviousBalance",
		UPTODATE.periodBalance / @divider AS "YearToDateBalance"
	FROM	(
		--- CurrentMonth

		SELECT			
						tpcm.GLText,
						tpcm.GLCode,
						tpcm.MajorGroupCode,
						tpcm.MajorGroupName,
						ISNULL(tPR.FiscalPeriod, 97) AS "FiscalPeriod",
						ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
						ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
						ISNULL(tPR.periodBalance, 0) AS "periodBalance",
						ISNULL(tPR.CalculationPosition, 'BCurrently') AS "CalculationPosition"
		FROM			dbo.tbPNLCoaMaster AS tpcm
		LEFT JOIN		(
							-- CurrentMonth
							SELECT	 
									97 AS FiscalPeriod,
									FiscalYear,
									GLCode,
									(SUBSTRING(GLCode, 1,4))AS GLGroup,
									MIN(currencyCode) AS currencyCode,
									MIN(GLText) AS GLText,
									SUM(currencyAmount) * @multiplier  AS periodBalance,
									'BCurrently' AS CalculationPosition
							FROM	 [dbo].[tbPNLReport] AS tPR
							WHERE	 tPR.FiscalPeriod <= @FiscalPeriodEnd
								AND	 tPR.FiscalPeriod >= @FiscalPeriodStart
								AND	 tPR.FiscalYear = @FiscalYear
							GROUP BY GLCode,FiscalYear
						) AS tPR
		ON				tPR.GLCode = tpcm.GLCode
		WHERE			tpcm.FgActive = 1
	
	
	) AS Curr
	JOIN		(
		---- Year to Previous  Month 
		SELECT			
						tpcm.GLText,
						tpcm.GLCode,
						tpcm.MajorGroupCode,
						tpcm.MajorGroupName,
						ISNULL(tPR.FiscalPeriod, 98) AS "FiscalPeriod",
						ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
						ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
						ISNULL(tPR.periodBalance, 0) AS "periodBalance",
						ISNULL(tPR.CalculationPosition, 'AYearToPrevious') AS "CalculationPosition"
		FROM			dbo.tbPNLCoaMaster AS tpcm
		LEFT JOIN		(
						---- Year to Previous  Month 
						SELECT	 
								98 AS FiscalPeriod,
								FiscalYear,
								GLCode,
								(SUBSTRING(GLCode, 1,4))AS GLGroup,
								MIN(currencyCode) AS currencyCode,
								MIN(GLText) AS GLText,
								SUM(currencyAmount) * @prevMult  AS periodBalance,
								'AYearToPrevious' AS CalculationPosition
						FROM	 [dbo].[tbPNLReport] AS tPR
						WHERE	 tPR.FiscalPeriod <= @prevPeriod
						AND		 tPR.FiscalYear = @FiscalYear
						GROUP BY GLCode,FiscalYear
						) AS tPR
		ON				tPR.GLCode = tpcm.GLCode
		WHERE			tpcm.FgActive = 1

	----- END of Year to Previous  Month 
	
	) AS Prev
	ON	Curr.GLCode = Prev.GLCode
	JOIN (
		-- Year To Date
		SELECT			
						tpcm.GLText,
						tpcm.GLCode,
						tpcm.MajorGroupCode,
						tpcm.MajorGroupName,
						ISNULL(tPR.FiscalPeriod, 99) AS "FiscalPeriod",
						ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
						ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
						ISNULL(tPR.periodBalance, 0) AS "periodBalance",
						ISNULL(tPR.CalculationPosition, 'CYearToDate') AS "CalculationPosition"
		FROM			dbo.tbPNLCoaMaster AS tpcm
		LEFT JOIN		(
						---- YEAR TO DATE
							SELECT	 
									99 AS FiscalPeriod,
									FiscalYear,
									GLCode,
									(SUBSTRING(GLCode, 1,4))AS GLGroup,
									MIN(currencyCode) AS currencyCode,
									MIN(GLText) AS GLText,
									SUM(currencyAmount) * @multiplier  AS periodBalance,
									'CYearToDate' AS CalculationPosition
							FROM	 [dbo].[tbPNLReport] AS tPR
							WHERE	 tPR.FiscalPeriod <= @FiscalPeriodEnd
							AND		 tPR.FiscalYear = @FiscalYear
							GROUP BY GLCode,FiscalYear
						) AS tPR
		ON				tPR.GLCode = tpcm.GLCode
		WHERE			tpcm.FgActive = 1


	-- END OF YEAR TO DATE
	
	) AS UPTODATE
	ON	Curr.GLCode = UPTODATE.GLCode


	----- END of Current Month

	--UNION


	
	--UNION


END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptPNL_CalculatePerFiscalPeriod_Summary]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author		  :	Bravura
-- Create date	  : Dec 23, 2024
-- Modified date  : Dec 27,2024
-- Description:	Calculate Monthly Profit and lost Summary
--				for prev and this month movement
--				Using 4 param, fiscal month, year, divider, and a multipplier
--				Multiplier for starting fiscal year = 0;
--				otherwise its 1	
--
-- N0te			 : multiplie must always 1, or dnot included
-- =============================================
CREATE     PROCEDURE [dbo].[SP_RptPNL_CalculatePerFiscalPeriod_Summary] 
	-- Add the parameters for the stored procedure here
	@FiscalPeriod int,					-- Month
	@FiscalYear int,					-- Year
	@divider int = 1,					-- Divider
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


	SELECT 
		T.SummaryCategory,
		T.FiscalPeriod,
		T.FiscalYear,
		T.currencyCode,

		SUM(T.CurrentMonthBalance) AS "CurrentMonthBalance",
		SUM(T.YearToPreviousBalance) AS "YearToPreviousBalance",
		SUM(T.YearToDateBalance) AS "YearToDateBalance"
	FROM (
		-- Whole Table
			SELECT
				Curr.GLText,
				Curr.GLCode,
				Curr.MajorGroupCode,
				Curr.MajorGroupName,
				Curr.SummaryCategory,
				@FiscalPeriod AS "FiscalPeriod",
				Curr.FiscalYear,
				Curr.currencyCode,
				Curr.periodBalance / @divider AS "CurrentMonthBalance",
				Prev.periodBalance / @divider AS "YearToPreviousBalance",
				UPTODATE.periodBalance / @divider AS "YearToDateBalance"
			FROM	(
				--- CurrentMonth

				SELECT			
								tpcm.GLText,
								tpcm.GLCode,
								tpcm.MajorGroupCode,
								tpcm.MajorGroupName,
								tpcm.SummaryCategory,
								ISNULL(tPR.FiscalPeriod, 97) AS "FiscalPeriod",
								ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
								ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
								ISNULL(tPR.periodBalance, 0) AS "periodBalance",
								ISNULL(tPR.CalculationPosition, 'BCurrently') AS "CalculationPosition"
				FROM			dbo.tbPNLCoaMaster AS tpcm
				LEFT JOIN		(
									-- CurrentMonth
									SELECT	 
											97 AS FiscalPeriod,
											FiscalYear,
											GLCode,
											(SUBSTRING(GLCode, 1,4))AS GLGroup,
											MIN(currencyCode) AS currencyCode,
											MIN(GLText) AS GLText,
											SUM(currencyAmount) * @multiplier  AS periodBalance,
											'BCurrently' AS CalculationPosition
									FROM	 [dbo].[tbPNLReport] AS tPR
									WHERE	 tPR.FiscalPeriod = @FiscalPeriod
									AND		 tPR.FiscalYear = @FiscalYear
									GROUP BY GLCode,FiscalPeriod,FiscalYear
								) AS tPR
				ON				tPR.GLCode = tpcm.GLCode
				WHERE			tpcm.FgActive = 1
	
	
			) AS Curr
			JOIN		(
				---- Year to Previous  Month 
				SELECT			
								tpcm.GLText,
								tpcm.GLCode,
								tpcm.MajorGroupCode,
								tpcm.MajorGroupName,
								ISNULL(tPR.FiscalPeriod, 98) AS "FiscalPeriod",
								ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
								ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
								ISNULL(tPR.periodBalance, 0) AS "periodBalance",
								ISNULL(tPR.CalculationPosition, 'AYearToPrevious') AS "CalculationPosition"
				FROM			dbo.tbPNLCoaMaster AS tpcm
				LEFT JOIN		(
								---- Year to Previous  Month 
								SELECT	 
										98 AS FiscalPeriod,
										FiscalYear,
										GLCode,
										(SUBSTRING(GLCode, 1,4))AS GLGroup,
										MIN(currencyCode) AS currencyCode,
										MIN(GLText) AS GLText,
										SUM(currencyAmount) * @prevMult  AS periodBalance,
										'AYearToPrevious' AS CalculationPosition
								FROM	 [dbo].[tbPNLReport] AS tPR
								WHERE	 tPR.FiscalPeriod <= @prevPeriod
								AND		 tPR.FiscalYear = @FiscalYear
								GROUP BY GLCode,FiscalYear
								) AS tPR
				ON				tPR.GLCode = tpcm.GLCode
				WHERE			tpcm.FgActive = 1

			----- END of Year to Previous  Month 
	
			) AS Prev
			ON	Curr.GLCode = Prev.GLCode
			JOIN (
				-- Year To Date
				SELECT			
								tpcm.GLText,
								tpcm.GLCode,
								tpcm.MajorGroupCode,
								tpcm.MajorGroupName,
								ISNULL(tPR.FiscalPeriod, 99) AS "FiscalPeriod",
								ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
								ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
								ISNULL(tPR.periodBalance, 0) AS "periodBalance",
								ISNULL(tPR.CalculationPosition, 'CYearToDate') AS "CalculationPosition"
				FROM			dbo.tbPNLCoaMaster AS tpcm
				LEFT JOIN		(
								---- YEAR TO DATE
									SELECT	 
											99 AS FiscalPeriod,
											FiscalYear,
											GLCode,
											(SUBSTRING(GLCode, 1,4))AS GLGroup,
											MIN(currencyCode) AS currencyCode,
											MIN(GLText) AS GLText,
											SUM(currencyAmount) * @multiplier  AS periodBalance,
											'CYearToDate' AS CalculationPosition
									FROM	 [dbo].[tbPNLReport] AS tPR
									WHERE	 tPR.FiscalPeriod <= @FiscalPeriod
									AND		 tPR.FiscalYear = @FiscalYear
									GROUP BY GLCode,FiscalYear
								) AS tPR
				ON				tPR.GLCode = tpcm.GLCode
				WHERE			tpcm.FgActive = 1


			-- END OF YEAR TO DATE
	
			) AS UPTODATE
			ON	Curr.GLCode = UPTODATE.GLCode


			----- END of Current Month
	
	
	
	) AS T
	GROUP BY T.SummaryCategory, T.FiscalPeriod, T.FiscalYear, T.currencyCode;
	


END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptPNL_CalculatePerFiscalPeriod_Summary_Interval]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author		  :	Bravura
-- Create date	  : Jan 3, 2025
-- Modified date  : Jan 3, 2025
-- Description:	Calculate Period Profit and lost Summary
--				for prev and this period movement
--				Using 4 param, fiscal month start, fiscal month end, year, divider, and a multipplier
--				Multiplier for starting fiscal year = 0;
--				otherwise its 1	
--
-- N0te			 : multiplie must always 1, or dnot included
-- =============================================
CREATE      PROCEDURE [dbo].[SP_RptPNL_CalculatePerFiscalPeriod_Summary_Interval] 
	-- Add the parameters for the stored procedure here
	@FiscalPeriodStart int,					-- Month Start
	@FiscalPeriodEnd int,					-- Month Ending
	@FiscalYear int,						-- Year
	@divider int = 1,						-- Divider
	@multiplier int = 1						-- Multiplier
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @prevMult int = 1;
	DECLARE @prevPeriod int = -1;

	-- Calculate	prevMult(Previous Month Multiplier)
	--				prevPeriod(Previous Month -> int)
	IF (@FiscalPeriodStart - 1 )= 0 
		BEGIN
			SELECT @prevMult = 0;
			SELECT @prevPeriod = 1;
		END
	ELSE 
		BEGIN
			SELECT @prevMult = 1;
			SELECT @prevPeriod = @FiscalPeriodStart - 1;
		END


	SELECT 
		T.SummaryCategory,
		T.FiscalYear,
		T.currencyCode,

		SUM(T.CurrentMonthBalance) AS "CurrentMonthBalance",
		SUM(T.YearToPreviousBalance) AS "YearToPreviousBalance",
		SUM(T.YearToDateBalance) AS "YearToDateBalance",
		@prevPeriod AS "P"
	FROM (
		-- Whole Table
			SELECT
				Curr.GLText,
				Curr.GLCode,
				Curr.MajorGroupCode,
				Curr.MajorGroupName,
				Curr.SummaryCategory,
				@FiscalPeriodEnd AS "FiscalPeriod",
				Curr.FiscalYear,
				Curr.currencyCode,
				Curr.periodBalance / @divider AS "CurrentMonthBalance",
				Prev.periodBalance / @divider AS "YearToPreviousBalance",
				UPTODATE.periodBalance / @divider AS "YearToDateBalance"
			FROM	(
				--- CurrentMonth

				SELECT			
								tpcm.GLText,
								tpcm.GLCode,
								tpcm.MajorGroupCode,
								tpcm.MajorGroupName,
								tpcm.SummaryCategory,
								ISNULL(tPR.FiscalPeriod, 97) AS "FiscalPeriod",
								ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
								ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
								ISNULL(tPR.periodBalance, 0) AS "periodBalance",
								ISNULL(tPR.CalculationPosition, 'BCurrently') AS "CalculationPosition"
				FROM			dbo.tbPNLCoaMaster AS tpcm
				LEFT JOIN		(
									-- CurrentMonth
									SELECT	 
											97 AS FiscalPeriod,
											FiscalYear,
											GLCode,
											(SUBSTRING(GLCode, 1,4))AS GLGroup,
											MIN(currencyCode) AS currencyCode,
											MIN(GLText) AS GLText,
											SUM(currencyAmount) * @multiplier  AS periodBalance,
											'BCurrently' AS CalculationPosition
									FROM	 [dbo].[tbPNLReport] AS tPR
									WHERE	 tPR.FiscalPeriod <= @FiscalPeriodEnd
									AND		 tPR.FiscalPeriod >= @FiscalPeriodStart
									AND		 tPR.FiscalYear = @FiscalYear
									GROUP BY GLCode,FiscalYear
								) AS tPR
				ON				tPR.GLCode = tpcm.GLCode
				WHERE			tpcm.FgActive = 1
	
	
			) AS Curr
			JOIN		(
				---- Year to Previous  Month 
				SELECT			
								tpcm.GLText,
								tpcm.GLCode,
								tpcm.MajorGroupCode,
								tpcm.MajorGroupName,
								ISNULL(tPR.FiscalPeriod, 98) AS "FiscalPeriod",
								ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
								ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
								ISNULL(tPR.periodBalance, 0) AS "periodBalance",
								ISNULL(tPR.CalculationPosition, 'AYearToPrevious') AS "CalculationPosition"
				FROM			dbo.tbPNLCoaMaster AS tpcm
				LEFT JOIN		(
								---- Year to Previous  Month 
								SELECT	 
										98 AS FiscalPeriod,
										FiscalYear,
										GLCode,
										(SUBSTRING(GLCode, 1,4))AS GLGroup,
										MIN(currencyCode) AS currencyCode,
										MIN(GLText) AS GLText,
										SUM(currencyAmount) * @prevMult  AS periodBalance,
										'AYearToPrevious' AS CalculationPosition
								FROM	 [dbo].[tbPNLReport] AS tPR
								WHERE	 tPR.FiscalPeriod <= @prevPeriod
								AND		 tPR.FiscalYear = @FiscalYear
								GROUP BY GLCode,FiscalYear
								) AS tPR
				ON				tPR.GLCode = tpcm.GLCode
				WHERE			tpcm.FgActive = 1

			----- END of Year to Previous  Month 
	
			) AS Prev
			ON	Curr.GLCode = Prev.GLCode
			JOIN (
				-- Year To Date
				SELECT			
								tpcm.GLText,
								tpcm.GLCode,
								tpcm.MajorGroupCode,
								tpcm.MajorGroupName,
								ISNULL(tPR.FiscalPeriod, 99) AS "FiscalPeriod",
								ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
								ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
								ISNULL(tPR.periodBalance, 0) AS "periodBalance",
								ISNULL(tPR.CalculationPosition, 'CYearToDate') AS "CalculationPosition"
				FROM			dbo.tbPNLCoaMaster AS tpcm
				LEFT JOIN		(
								---- YEAR TO DATE
									SELECT	 
											99 AS FiscalPeriod,
											FiscalYear,
											GLCode,
											(SUBSTRING(GLCode, 1,4))AS GLGroup,
											MIN(currencyCode) AS currencyCode,
											MIN(GLText) AS GLText,
											SUM(currencyAmount) * @multiplier  AS periodBalance,
											'CYearToDate' AS CalculationPosition
									FROM	 [dbo].[tbPNLReport] AS tPR
									WHERE	 tPR.FiscalPeriod <= @FiscalPeriodEnd
									AND		 tPR.FiscalYear = @FiscalYear
									GROUP BY GLCode,FiscalYear
								) AS tPR
				ON				tPR.GLCode = tpcm.GLCode
				WHERE			tpcm.FgActive = 1


			-- END OF YEAR TO DATE
	
			) AS UPTODATE
			ON	Curr.GLCode = UPTODATE.GLCode


			----- END of Current Month
	
	
	
	) AS T
	GROUP BY T.SummaryCategory, T.FiscalYear, T.currencyCode;
	


END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptPNL_CalculatePerFiscalPeriod_v2]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author		  :	Bravura
-- Create date	  : Dec 23, 2024
-- Modified date  : Dec 27,2024
-- Description:	Calculate Monthly Profit and lost 
--				for prev and this month movement
--				Using 4 param, fiscal month, year, divider, and a multipplier
--				Multiplier for starting fiscal year = 0;
--				otherwise its 1	
--
-- N0te			 : multiplie must always 1, or dnot included
-- =============================================
CREATE   PROCEDURE [dbo].[SP_RptPNL_CalculatePerFiscalPeriod_v2] 
	-- Add the parameters for the stored procedure here
	@FiscalPeriod int,					-- Month
	@FiscalYear int,					-- Year
	@divider int = 1,					-- Divider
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

	-- Whole Table
	SELECT
		Curr.GLText,
		Curr.GLCode,
		Curr.MajorGroupCode,
		Curr.MajorGroupName,
		@FiscalPeriod AS "FiscalPeriod",
		Curr.FiscalYear,
		Curr.currencyCode,
		Curr.periodBalance / @divider AS "CurrentMonthBalance",
		Prev.periodBalance / @divider AS "YearToPreviousBalance",
		UPTODATE.periodBalance / @divider AS "YearToDateBalance"
	FROM	(
		--- CurrentMonth

		SELECT			
						tpcm.GLText,
						tpcm.GLCode,
						tpcm.MajorGroupCode,
						tpcm.MajorGroupName,
						ISNULL(tPR.FiscalPeriod, 97) AS "FiscalPeriod",
						ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
						ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
						ISNULL(tPR.periodBalance, 0) AS "periodBalance",
						ISNULL(tPR.CalculationPosition, 'BCurrently') AS "CalculationPosition"
		FROM			dbo.tbPNLCoaMaster AS tpcm
		LEFT JOIN		(
							-- CurrentMonth
							SELECT	 
									97 AS FiscalPeriod,
									FiscalYear,
									GLCode,
									(SUBSTRING(GLCode, 1,4))AS GLGroup,
									MIN(currencyCode) AS currencyCode,
									MIN(GLText) AS GLText,
									SUM(currencyAmount) * @multiplier  AS periodBalance,
									'BCurrently' AS CalculationPosition
							FROM	 [dbo].[tbPNLReport] AS tPR
							WHERE	 tPR.FiscalPeriod = @FiscalPeriod
							AND		 tPR.FiscalYear = @FiscalYear
							GROUP BY GLCode,FiscalPeriod,FiscalYear
						) AS tPR
		ON				tPR.GLCode = tpcm.GLCode
		WHERE			tpcm.FgActive = 1
	
	
	) AS Curr
	JOIN		(
		---- Year to Previous  Month 
		SELECT			
						tpcm.GLText,
						tpcm.GLCode,
						tpcm.MajorGroupCode,
						tpcm.MajorGroupName,
						ISNULL(tPR.FiscalPeriod, 98) AS "FiscalPeriod",
						ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
						ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
						ISNULL(tPR.periodBalance, 0) AS "periodBalance",
						ISNULL(tPR.CalculationPosition, 'AYearToPrevious') AS "CalculationPosition"
		FROM			dbo.tbPNLCoaMaster AS tpcm
		LEFT JOIN		(
						---- Year to Previous  Month 
						SELECT	 
								98 AS FiscalPeriod,
								FiscalYear,
								GLCode,
								(SUBSTRING(GLCode, 1,4))AS GLGroup,
								MIN(currencyCode) AS currencyCode,
								MIN(GLText) AS GLText,
								SUM(currencyAmount) * @prevMult  AS periodBalance,
								'AYearToPrevious' AS CalculationPosition
						FROM	 [dbo].[tbPNLReport] AS tPR
						WHERE	 tPR.FiscalPeriod <= @prevPeriod
						AND		 tPR.FiscalYear = @FiscalYear
						GROUP BY GLCode,FiscalYear
						) AS tPR
		ON				tPR.GLCode = tpcm.GLCode
		WHERE			tpcm.FgActive = 1

	----- END of Year to Previous  Month 
	
	) AS Prev
	ON	Curr.GLCode = Prev.GLCode
	JOIN (
		-- Year To Date
		SELECT			
						tpcm.GLText,
						tpcm.GLCode,
						tpcm.MajorGroupCode,
						tpcm.MajorGroupName,
						ISNULL(tPR.FiscalPeriod, 99) AS "FiscalPeriod",
						ISNULL(tPR.FiscalYear,  @FiscalYear) AS "FiscalYear",
						ISNULL(tPR.currencyCode,'USD') AS "currencyCode",
						ISNULL(tPR.periodBalance, 0) AS "periodBalance",
						ISNULL(tPR.CalculationPosition, 'CYearToDate') AS "CalculationPosition"
		FROM			dbo.tbPNLCoaMaster AS tpcm
		LEFT JOIN		(
						---- YEAR TO DATE
							SELECT	 
									99 AS FiscalPeriod,
									FiscalYear,
									GLCode,
									(SUBSTRING(GLCode, 1,4))AS GLGroup,
									MIN(currencyCode) AS currencyCode,
									MIN(GLText) AS GLText,
									SUM(currencyAmount) * @multiplier  AS periodBalance,
									'CYearToDate' AS CalculationPosition
							FROM	 [dbo].[tbPNLReport] AS tPR
							WHERE	 tPR.FiscalPeriod <= @FiscalPeriod
							AND		 tPR.FiscalYear = @FiscalYear
							GROUP BY GLCode,FiscalYear
						) AS tPR
		ON				tPR.GLCode = tpcm.GLCode
		WHERE			tpcm.FgActive = 1


	-- END OF YEAR TO DATE
	
	) AS UPTODATE
	ON	Curr.GLCode = UPTODATE.GLCode


	----- END of Current Month

	--UNION


	
	--UNION


END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptRawMaterial]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Bravura
-- Create date: January 02, 2025
-- Description: Takes fiscal period and fiscal year
--				Create a formated output for Raw Material Report
--				
-- N0te : Monthly Report (for Interval Later)
-- =============================================
CREATE   PROCEDURE [dbo].[SP_RptRawMaterial] 
	-- Add the parameters for the stored procedure here
	@FiscalPeriod	 int,					-- Month Ending
	@FiscalYear		int						-- Year
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	

	SELECT	
					ISNULL(T.FiscalPeriod, @FiscalPeriod) AS FiscalPeriod,
					ISNULL(T.FiscalYear, @FiscalYear) AS FiscalYear,
					tRM.ProductCategory,
					ISNULL(T.MaterialCode, tRM.MaterialID) AS MaterialCode,
					ISNULL(T.MaterialName, tRM.Description) AS MaterialName,

					ISNULL(T.OpeningBalAmount, 0) AS OpeningBalAmount,
					ISNULL(T.OpeningUnitPrice, 0) AS OpeningUnitPrice,
					ISNULL(T.OpeningBalQty, 0) AS OpeningBalQty,

					ISNULL(T.ReceiptBalAmount, 0) AS ReceiptBalAmount,
					ISNULL(T.ReceiptUnitPrice, 0) AS ReceiptUnitPrice,
					ISNULL(T.ReceiptBalQty, 0) AS ReceiptBalQty,

					ISNULL(T.ConsumeBalAmount, 0) AS ConsumeBalAmount,
					ISNULL(T.ConsumeUnitPrice, 0) AS ConsumeUnitPrice,
					ISNULL(T.ConsumeBalQty, 0) AS ConsumeBalQty,

					ISNULL(T.EndBalAmount, 0) AS EndBalAmount,
					ISNULL(T.EndUnitPrice, 0) AS EndUnitPrice,
					ISNULL(T.EndBalQty, 0) AS EndBalQty

					
	FROM			[dbo].[tbRawMaterialMaster] AS tRM
	LEFT JOIN			( 
					SELECT
							trmrd.FiscalPeriod, 
							trmrd.FiscalYear, 
							trmrd.MaterialCode,
							MAX(trmrd.MaterialText) AS "MaterialName",

							-- Opening
							SUM(trmrd.OpeningBalance_Amount) AS "OpeningBalAmount",
							CASE 
							WHEN  SUM(trmrd.OpeningBalance_Amount) = 0 THEN 0
							WHEN  SUM(trmrd.OpeningBalance_QTY) = 0 THEN 0
							ELSE SUM(trmrd.OpeningBalance_Amount) /  SUM(trmrd.OpeningBalance_QTY)
							END AS "OpeningUnitPrice",
							SUM(trmrd.OpeningBalance_QTY) AS "OpeningBalQty",

							-- Receipt
							SUM(trmrd.InBalance_Amount) AS "ReceiptBalAmount",
							CASE 
							WHEN  SUM(trmrd.InBalance_Amount) = 0 THEN 0
							WHEN  SUM(trmrd.InBalance_QTY) = 0 THEN 0
							ELSE SUM(trmrd.InBalance_Amount) /  SUM(trmrd.InBalance_QTY)
							END AS "ReceiptUnitPrice",
							SUM(trmrd.InBalance_QTY) AS "ReceiptBalQty",

							-- Consumption
							SUM(trmrd.OutBalance_Amount) AS "ConsumeBalAmount",
							CASE 
							WHEN  SUM(trmrd.OutBalance_Amount) = 0 THEN 0
							WHEN  SUM(trmrd.OutBalance_QTY) = 0 THEN 0
							ELSE SUM(trmrd.OutBalance_Amount) /  SUM(trmrd.OutBalance_QTY)
							END AS "ConsumeUnitPrice",
							SUM(trmrd.OutBalance_QTY) AS "ConsumeBalQty",

							-- Ending Balance
							SUM(trmrd.EndingBalance_Amount) AS "EndBalAmount",
							CASE 
							WHEN  SUM(trmrd.EndingBalance_Amount) = 0 THEN 0
							WHEN  SUM(trmrd.EndingBalance_QTY) = 0 THEN 0
							ELSE SUM(trmrd.EndingBalance_Amount) /  SUM(trmrd.EndingBalance_QTY)
							END AS "EndUnitPrice",
							SUM(trmrd.EndingBalance_QTY) AS "EndBalQty"

				FROM			[dbo].[tbRawMaterialReportData] AS trmrd
				WHERE			trmrd.FiscalPeriod = @FiscalPeriod
				AND				trmrd.FiscalYear = @FiscalYear
				GROUP BY		trmrd.FiscalPeriod, trmrd.FiscalYear, trmrd.MaterialCode
	) AS T
	ON T.materialCode = tRM.MaterialID;





END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptRawMaterial_Interval]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Bravura
-- Create date: January 06, 2025
-- Description: Takes fiscal period and fiscal year
--				Create a formated output for Raw Material Report
--				
-- N0te : Interval Report
-- =============================================
CREATE     PROCEDURE [dbo].[SP_RptRawMaterial_Interval] 
	-- Add the parameters for the stored procedure here
	@FiscalPeriodStart	 int,					-- Month Start
	@FiscalPeriodEnd	 int,					-- Month Ending
	@FiscalYearStart	 int,					-- YearStart
	@FiscalYearEnd		 int					-- YearEnd
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	
	SELECT	
				OpeningBalance.FiscalPeriod,
				OpeningBalance.FiscalYear,
				OpeningBalance.ProductCategory,
				OpeningBalance.MaterialCode,
				OpeningBalance.MaterialName,
				OpeningBalance.OpeningBalAmount,
				OpeningBalance.OpeningUnitPrice,
				OpeningBalance.OpeningBalQty,
				MovingBalance.ReceiptBalAmount,
				MovingBalance.ReceiptUnitPrice,
				MovingBalance.ReceiptBalQty,
				MovingBalance.ConsumeBalAmount,
				MovingBalance.ConsumeUnitPrice,
				MovingBalance.ConsumeBalQty,

				EndingBalance.EndBalAmount,
				EndingBalance.EndUnitPrice,
				EndingBalance.EndBalQty

	FROM (
				SELECT	
						99 AS FiscalPeriod,
						1999 AS FiscalYear,
						tRM.ProductCategory,
						ISNULL(T.MaterialCode, tRM.MaterialID) AS MaterialCode,
						ISNULL(T.MaterialName, tRM.Description) AS MaterialName,

						ISNULL(T.OpeningBalAmount, 0) AS OpeningBalAmount,
						ISNULL(T.OpeningUnitPrice, 0) AS OpeningUnitPrice,
						ISNULL(T.OpeningBalQty, 0) AS OpeningBalQty


					
		FROM			[dbo].[tbRawMaterialMaster] AS tRM
		LEFT JOIN			( 
						SELECT
								trmrd.FiscalPeriod, 
								trmrd.FiscalYear, 
								trmrd.MaterialCode,
								MAX(trmrd.MaterialText) AS "MaterialName",

								-- Opening
								SUM(trmrd.OpeningBalance_Amount) AS "OpeningBalAmount",
								CASE 
								WHEN  SUM(trmrd.OpeningBalance_Amount) = 0 THEN 0
								WHEN  SUM(trmrd.OpeningBalance_QTY) = 0 THEN 0
								ELSE SUM(trmrd.OpeningBalance_Amount) /  SUM(trmrd.OpeningBalance_QTY)
								END AS "OpeningUnitPrice",
								SUM(trmrd.OpeningBalance_QTY) AS "OpeningBalQty"



					FROM			[dbo].[tbRawMaterialReportData] AS trmrd
					WHERE			trmrd.FiscalPeriod = @FiscalPeriodStart
					AND				trmrd.FiscalYear = @FiscalYearStart
					GROUP BY		trmrd.FiscalPeriod, trmrd.FiscalYear, trmrd.MaterialCode
		) AS T
		ON T.materialCode = tRM.MaterialID
	
	) AS OpeningBalance
	JOIN (
				SELECT	
						99 AS FiscalPeriod,
						1999 AS FiscalYear,
						tRM.ProductCategory,
						ISNULL(T.MaterialCode, tRM.MaterialID) AS MaterialCode,
						ISNULL(T.MaterialName, tRM.Description) AS MaterialName,

						ISNULL(T.ReceiptBalAmount, 0) AS ReceiptBalAmount,
						ISNULL(T.ReceiptUnitPrice, 0) AS ReceiptUnitPrice,
						ISNULL(T.ReceiptBalQty, 0) AS ReceiptBalQty,

						ISNULL(T.ConsumeBalAmount, 0) AS ConsumeBalAmount,
						ISNULL(T.ConsumeUnitPrice, 0) AS ConsumeUnitPrice,
						ISNULL(T.ConsumeBalQty, 0) AS ConsumeBalQty

						--ISNULL(T.EndBalAmount, 0) AS EndBalAmount,
						--ISNULL(T.EndUnitPrice, 0) AS EndUnitPrice,
						--ISNULL(T.EndBalQty, 0) AS EndBalQty

					
				FROM			[dbo].[tbRawMaterialMaster] AS tRM
				LEFT JOIN			(

								SELECT 
									99 AS FiscalPeriod,
									1999 AS FiscalYear, 
									C.MaterialCode,
									MAX(C.MaterialText) AS "MaterialName",
										
									---- Receipt

									SUM(C.InBalance_Amount) AS "ReceiptBalAmount",
									CASE 
										WHEN  SUM(C.InBalance_Amount) = 0 THEN 0
										WHEN  SUM(C.InBalance_QTY) = 0 THEN 0
										ELSE SUM(C.InBalance_Amount) /  SUM(C.InBalance_QTY)
										END AS "ReceiptUnitPrice",
									SUM(C.InBalance_QTY) AS "ReceiptBalQty",

									---- Consumption
									SUM(C.OutBalance_Amount) AS "ConsumeBalAmount",
									CASE 
										WHEN  SUM(C.OutBalance_Amount) = 0 THEN 0
										WHEN  SUM(C.OutBalance_QTY) = 0 THEN 0
										ELSE SUM(C.OutBalance_Amount) /  SUM(C.OutBalance_QTY)
									END AS "ConsumeUnitPrice",
									SUM(C.OutBalance_QTY) AS "ConsumeBalQty"

								FROM (
									SELECT
												trmrd.MaterialCode,
												trmrd.MaterialText AS MaterialText,
										
												---- Receipt
												trmrd.InBalance_Amount AS  InBalance_Amount,
												trmrd.InBalance_QTY AS InBalance_QTY,

												---- Consumption
												trmrd.OutBalance_Amount AS OutBalance_Amount,
												trmrd.OutBalance_QTY AS OutBalance_QTY


									FROM			[dbo].[tbRawMaterialReportData] AS trmrd
									WHERE			(trmrd.FiscalPeriod >= @FiscalPeriodStart
									AND				 trmrd.FiscalPeriod <= @FiscalPeriodEnd)
									AND				(trmrd.FiscalYear >= @FiscalYearStart
									AND				 trmrd.FiscalYear <= @FiscalYearEnd)
								
								) AS C
							GROUP BY		C.MaterialCode
				) AS T
				ON T.materialCode = tRM.MaterialID
	
	) AS MovingBalance
	ON OpeningBalance.MaterialCode = MovingBalance.MaterialCode
	JOIN (
				SELECT	
						99 AS FiscalPeriod,
						1999 AS FiscalYear,
						tRM.ProductCategory,
						ISNULL(T.MaterialCode, tRM.MaterialID) AS MaterialCode,
						ISNULL(T.MaterialName, tRM.Description) AS MaterialName,

						--ISNULL(T.ReceiptBalAmount, 0) AS ReceiptBalAmount,
						--ISNULL(T.ReceiptUnitPrice, 0) AS ReceiptUnitPrice,
						--ISNULL(T.ReceiptBalQty, 0) AS ReceiptBalQty,

						--ISNULL(T.ConsumeBalAmount, 0) AS ConsumeBalAmount,
						--ISNULL(T.ConsumeUnitPrice, 0) AS ConsumeUnitPrice,
						--ISNULL(T.ConsumeBalQty, 0) AS ConsumeBalQty,

						ISNULL(T.EndBalAmount, 0) AS EndBalAmount,
						ISNULL(T.EndUnitPrice, 0) AS EndUnitPrice,
						ISNULL(T.EndBalQty, 0) AS EndBalQty

					
		FROM			[dbo].[tbRawMaterialMaster] AS tRM
		LEFT JOIN			( 
						SELECT
								trmrd.FiscalPeriod, 
								trmrd.FiscalYear, 
								trmrd.MaterialCode,
								MAX(trmrd.MaterialText) AS "MaterialName",

								-- Ending Balance
								SUM(trmrd.EndingBalance_Amount) AS "EndBalAmount",
								CASE 
								WHEN  SUM(trmrd.EndingBalance_Amount) = 0 THEN 0
								WHEN  SUM(trmrd.EndingBalance_QTY) = 0 THEN 0
								ELSE SUM(trmrd.EndingBalance_Amount) /  SUM(trmrd.EndingBalance_QTY)
								END AS "EndUnitPrice",
								SUM(trmrd.EndingBalance_QTY) AS "EndBalQty"



					FROM			[dbo].[tbRawMaterialReportData] AS trmrd
					WHERE			trmrd.FiscalPeriod = @FiscalPeriodEnd
					AND				trmrd.FiscalYear = @FiscalYearEnd
					GROUP BY		trmrd.FiscalPeriod, trmrd.FiscalYear, trmrd.MaterialCode
		) AS T
		ON T.materialCode = tRM.MaterialID
	
	
	) AS EndingBalance
	ON OpeningBalance.MaterialCode = EndingBalance.MaterialCode

;





END


GO
/****** Object:  StoredProcedure [dbo].[SP_RptSalesDetails_Customer_NormalProduct]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Admin Bravura
-- Create date: Nov 21, 2024
-- Modified On: Nov 26, 2024
-- Description:	Procedure to create required data for 
--				Report Detail grouped by Customer
--				For Product Group NOT OFF GRADE
-- =============================================
CREATE   PROCEDURE [dbo].[SP_RptSalesDetails_Customer_NormalProduct]
	-- Add the parameters for the stored procedure here
	@FromDate datetime2, 
	@ToDate datetime2
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;


	-- Query
	SELECT
					T.CustomerName,
					T.TermCode,
					T.ProductGroup,
					SUM(T.Quantity) AS Quantity,
					SUM(T.TotalPriceUSD) AS TotalUSD,
					SUM(T.TotalPriceUSD) / SUM(T.Quantity) AS AVGUSD,
					SUM(T.TotalGrossAmountUSD) AS TotalGrossUSD,
					SUM(T.TotalTaxAmountUSD) as TotalTaxUSD,
					SUM(T.TotalPrice) AS TotalIDR,
					SUM(T.TotalPrice) / SUM(T.Quantity) AS AVGIDR,
					SUM(T.TotalGrossAmountIDR) AS TotalGrossIDR,
					SUM(T.TotalTaxAmountIDR) as TotalTaxIDR
	FROM			(SELECT		    
										PCI.CustomerID,
										PCI.CustomerName,
										PCII.InvoiceID,
										PCI.TermCode,
										PCI.TotalTaxAmount * PCI.exchangeRate as TotalTaxAmountUSD,
										PCI.TotalGrossAmount * PCI.exchangeRate as TotalGrossAmountUSD,
										PCI.TotalTaxAmount AS TotalTaxAmountIDR,
										PCI.TotalGrossAmount AS TotalGrossAmountIDR,
										PCI.exchangeRate,

										-- Product Name (for Summary of Sales)
										CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'ZOther'
										ELSE TGM.MaterialGroup + ' - '+TGM.MaterialDesc END AS ProductName,

										CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'Other'
										ELSE TGM.MaterialGroup END AS ProductGroup,
										PCII.Quantity,
										(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = PCII.QuantityUnitCode) AS UnitCode,
										PCII.TotalPrice,
										PCII.unitPrice,
										PCII.TotalPrice * PCI.exchangeRate AS TotalPriceUSD
										--exchangeRate

						FROM			dbo.P_CustInvoiceItem AS PCII
						LEFT JOIN		tbProductGroupMaster AS TGM
						ON				(tgm.MaterialID = PCII.MaterialID)
						LEFT JOIN		P_CustInvoice AS PCI
						ON				PCI.InvoiceID = PCII.InvoiceID

						-- Filter Invoice that made in spesified date thats active
						-- 
						WHERE			PCII.InvoiceID IN (		SELECT   	[InvoiceID]
																FROM		[Report.Data].[dbo].[P_CustInvoice] AS PCI
																WHERE		PCI.InvoiceDate >= @FromDate					--Inclusive
																AND			PCI.InvoiceDate < DATEADD(D, 1, @ToDate)		--Exclusive
																AND			PCI.StatusCode LIKE '3')						--isActive
						AND				(tgm.fgActive = 'y')			--isProductActive
						-- Stop Other from getting in
						AND				(PCII.MaterialID <> Null OR PCII.MaterialID != '')			-- Valid Material ID Only
											
	) AS T
	GROUP BY T.CustomerName, T.ProductGroup, T.TermCode
END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptSalesDetails_Customer_OFFGrade]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Admin Bravura
-- Create date: Nov 21, 2024
-- Description:	Procedure to create required data for 
--				Report Detail grouped by Customer
--				For Off Grade Product Group NOT NORMAL PRODUCT
-- =============================================
CREATE   PROCEDURE [dbo].[SP_RptSalesDetails_Customer_OFFGrade]
	-- Add the parameters for the stored procedure here
	@FromDate datetime2, 
	@ToDate datetime2
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	-- OFF Grade
	SELECT
					T.CustomerName,
					T.TermCode,
					T.ProductGroup,
					SUM(T.Quantity) AS Quantity,
					SUM(T.TotalPriceUSD) AS TotalUSD,
					SUM(T.TotalPriceUSD) / SUM(T.Quantity) AS AVGUSD,
					SUM(T.TotalGrossAmountUSD) AS TotalGrossUSD,
					SUM(T.TotalTaxAmountUSD) as TotalTaxUSD,
					SUM(T.TotalPrice) AS TotalIDR,
					SUM(T.TotalPrice) / SUM(T.Quantity) AS AVGIDR,
					SUM(T.TotalGrossAmountIDR) AS TotalGrossIDR,
					SUM(T.TotalTaxAmountIDR) as TotalTaxIDR
	FROM			(SELECT		    
										PCI.CustomerID,
										PCI.CustomerName,
										PCII.InvoiceID,
										PCI.TermCode,
										PCI.TotalTaxAmount * PCI.exchangeRate as TotalTaxAmountUSD,
										PCI.TotalGrossAmount * PCI.exchangeRate as TotalGrossAmountUSD,
										PCI.TotalTaxAmount AS TotalTaxAmountIDR,
										PCI.TotalGrossAmount AS TotalGrossAmountIDR,
										PCI.exchangeRate,
										CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'ZOther'
										ELSE TGM.MaterialGroup + ' - '+TGM.MaterialDesc END AS ProductName,
										CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'Other'
										ELSE TGM.MaterialGroup END AS ProductGroup,
										PCII.Quantity,
										(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = PCII.QuantityUnitCode) AS UnitCode,
										PCII.TotalPrice,
										PCII.unitPrice,
										PCII.TotalPrice * PCI.exchangeRate AS TotalPriceUSD
										--exchangeRate

						FROM			dbo.P_CustInvoiceItem AS PCII
						LEFT JOIN		tbProductGroupMaster AS TGM
						ON				(tgm.MaterialID = PCII.MaterialID)
						LEFT JOIN		P_CustInvoice AS PCI
						ON				PCI.InvoiceID = PCII.InvoiceID
						WHERE			PCII.InvoiceID IN (		SELECT   	[InvoiceID]
																FROM		[Report.Data].[dbo].[P_CustInvoice] AS PCI
																WHERE		PCI.InvoiceDate >= @FromDate   
																AND			PCI.InvoiceDate < DATEADD(D, 1, @ToDate)
																AND			PCI.StatusCode LIKE '3')
						-- Stop Other from getting in
						-- Get Only no MaterialID n NOT a Lease
						AND				(PCII.MaterialID IS NULL OR PCII.MaterialID = '')
						AND				(UPPER(PCII.ItemDescription) NOT LIKE '%LEASE%')) AS T
	GROUP BY T.CustomerName, T.ProductGroup, T.TermCode

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptSalesDetails_Invoice_NormalProduct]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Admin Bravura
-- Create date: Nov 21, 2024
-- Modified On: Nov 26, 2024
-- Description:	Procedure to create required data for 
--				Report Detail grouped by Invoice
--				For Product Group NOT OFF GRADE
-- =============================================
CREATE     PROCEDURE [dbo].[SP_RptSalesDetails_Invoice_NormalProduct]
	-- Add the parameters for the stored procedure here
	@FromDate datetime2, 
	@ToDate datetime2
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	-- Per Invoice
	SELECT
					T.CustomerName,
					T.TermCode,
					T.SalesOrderID,
					T.InvoiceID,
					T.InvoiceDate,
					T.ProductGroup,
					SUM(T.Quantity) AS Quantity,
					SUM(T.TotalPriceUSD) AS TotalUSD,
					SUM(T.TotalPriceUSD) / SUM(T.Quantity) AS AVGUSD,
					SUM(T.TotalGrossAmountUSD) AS TotalGrossUSD,
					SUM(T.TotalTaxAmountUSD) as TotalTaxUSD,
					SUM(T.TotalPrice) AS TotalIDR,
					SUM(T.TotalPrice) / SUM(T.Quantity) AS AVGIDR,
					SUM(T.TotalGrossAmountIDR) AS TotalGrossIDR,
					SUM(T.TotalTaxAmountIDR) as TotalTaxIDR
	FROM			(SELECT		    
										PCI.CustomerID,
										PCI.TermCode,
										PCI.CustomerName,
										PCII.InvoiceID,
										PCI.SalesOrderID,
										PCI.InvoiceDate,
										PCI.TotalTaxAmount * PCI.exchangeRate as TotalTaxAmountUSD,
										PCI.TotalGrossAmount * PCI.exchangeRate as TotalGrossAmountUSD,
										PCI.TotalTaxAmount AS TotalTaxAmountIDR,
										PCI.TotalGrossAmount AS TotalGrossAmountIDR,
										PCI.exchangeRate,
										CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'ZOther'
										ELSE TGM.MaterialGroup + ' - '+TGM.MaterialDesc END AS ProductName,
										CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'PVC Off Grade & Block'
										ELSE TGM.MaterialGroup END AS ProductGroup,
										PCII.Quantity,
										(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = PCII.QuantityUnitCode) AS UnitCode,
										PCII.TotalPrice,
										PCII.unitPrice,
										PCII.TotalPrice * PCI.exchangeRate AS TotalPriceUSD
										--exchangeRate

						-- Filter Invoice that made in spesified date thats active
						-- 
						FROM			dbo.P_CustInvoiceItem AS PCII
						LEFT JOIN		tbProductGroupMaster AS TGM
						ON				(tgm.MaterialID = PCII.MaterialID)
						LEFT JOIN		P_CustInvoice AS PCI
						ON				PCI.InvoiceID = PCII.InvoiceID
						WHERE			PCII.InvoiceID IN (		SELECT   	[InvoiceID]
																FROM		[Report.Data].[dbo].[P_CustInvoice] AS PCI
																WHERE		PCI.InvoiceDate >= @FromDate					--Inclusive
																AND			PCI.InvoiceDate < DATEADD(D, 1, @ToDate)		--Exclusive
																AND			PCI.StatusCode LIKE '3')						--isActive
						-- isProductActive
						AND				(tgm.fgActive = 'y')								
						-- Stop Other from getting in
						AND				(PCII.MaterialID <> Null OR PCII.MaterialID != '')) AS T
	GROUP BY T.CustomerName,T.TermCode,T.SalesOrderID,T.InvoiceID, T.ProductGroup, T.InvoiceDate

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptSalesDetails_Invoice_OFFGrade]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Admin Bravura
-- Create date: Nov 21, 2024
-- Description:	Procedure to create required data for 
--				Report Detail grouped by Invoice
--				For Off Grade Product Group NOT NORMAL PRODUCT
-- =============================================
CREATE   PROCEDURE [dbo].[SP_RptSalesDetails_Invoice_OFFGrade]
	-- Add the parameters for the stored procedure here
	@FromDate datetime2, 
	@ToDate datetime2
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;



	-- Per Invoice OffGrade


	SELECT
					T.CustomerName,
					T.TermCode,
					T.SalesOrderID,
					T.InvoiceID,
					T.InvoiceDate,
					T.ProductGroup,
					SUM(T.Quantity) AS Quantity,
					SUM(T.TotalPriceUSD) AS TotalUSD,
					SUM(T.TotalPriceUSD) / SUM(T.Quantity) AS AVGUSD,
					SUM(T.TotalGrossAmountUSD) AS TotalGrossUSD,
					SUM(T.TotalTaxAmountUSD) as TotalTaxUSD,
					SUM(T.TotalPrice) AS TotalIDR,
					SUM(T.TotalPrice) / SUM(T.Quantity) AS AVGIDR,
					SUM(T.TotalGrossAmountIDR) AS TotalGrossIDR,
					SUM(T.TotalTaxAmountIDR) as TotalTaxIDR
	FROM			(SELECT		    
										PCI.CustomerID,
										PCI.TermCode,
										PCI.CustomerName,
										PCII.InvoiceID,
										PCI.SalesOrderID,
										PCI.InvoiceDate,
										PCI.TotalTaxAmount * PCI.exchangeRate as TotalTaxAmountUSD,
										PCI.TotalGrossAmount * PCI.exchangeRate as TotalGrossAmountUSD,
										PCI.TotalTaxAmount AS TotalTaxAmountIDR,
										PCI.TotalGrossAmount AS TotalGrossAmountIDR,
										PCI.exchangeRate,
										CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'ZOther'
										ELSE TGM.MaterialGroup + ' - '+TGM.MaterialDesc END AS ProductName,
										CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'PVC Off Grade & Block'
										ELSE TGM.MaterialGroup END AS ProductGroup,
										PCII.Quantity,
										(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = PCII.QuantityUnitCode) AS UnitCode,
										PCII.TotalPrice,
										PCII.unitPrice,
										PCII.TotalPrice * PCI.exchangeRate AS TotalPriceUSD
										--exchangeRate

						FROM			dbo.P_CustInvoiceItem AS PCII
						LEFT JOIN		tbProductGroupMaster AS TGM
						ON				(tgm.MaterialID = PCII.MaterialID)
						LEFT JOIN		P_CustInvoice AS PCI
						ON				PCI.InvoiceID = PCII.InvoiceID
						WHERE			PCII.InvoiceID IN (		SELECT   	[InvoiceID]
																FROM		[Report.Data].[dbo].[P_CustInvoice] AS PCI
																WHERE		PCI.InvoiceDate >= @FromDate   
																AND			PCI.InvoiceDate < DATEADD(D, 1, @ToDate)
																AND			PCI.StatusCode LIKE '3')
						-- Stop Other from getting in
						AND				(PCII.MaterialID IS Null OR PCII.MaterialID = '')
						AND				UPPER(PCII.ItemDescription) NOT LIKE '%LEASE%') AS T
	GROUP BY T.CustomerName,T.TermCode,T.SalesOrderID,T.InvoiceID, T.ProductGroup, T.InvoiceDate

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptSummarySales_Export]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Admin@Bravura
-- Create date: Nov 25,2024
-- Modified On: Nov 26, 2024
-- Description: This Procedure will be used in
--				Report Summary of Sales
--				Export Trading 3 of 7 part
-- =============================================
CREATE PROCEDURE [dbo].[SP_RptSummarySales_Export]
	-- Add the parameters for the stored procedure here
	@FromDate datetime2, 
	@ToDate datetime2
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here

	-- Export

	SELECT			
		MIN(T.ProductName) AS ProductName,
		SUM(T.Quantity) AS Quantity,
		MIN(T.UnitCode) AS "UnitCode",
		MIN(T.unitPrice) AS "MinPrice",
		MAX(T.unitPrice) AS "MaxPrice",
		SUM(T.TotalPriceUSD) AS "TotalPriceUSD",
		SUM(T.TotalPriceUSD) / SUM(T.Quantity) AS "AVGUSD",
		SUM(T.TotalPrice) AS "TotalPriceIDR",
		SUM(T.TotalPrice) / SUM(T.Quantity) AS "AVGIDR"
	FROM		   (SELECT		    
									PCII.InvoiceID,
									CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'ZOther'
									ELSE TGM.MaterialGroup + ' - '+TGM.MaterialDesc END AS ProductName,
									CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'Other'
									ELSE TGM.MaterialGroup END AS ProductGroup,
									PCII.Quantity,
									(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = PCII.QuantityUnitCode) AS UnitCode,
									PCII.TotalPrice,
									PCII.unitPrice,
									PCII.TotalPrice * PCI.exchangeRate AS TotalPriceUSD
									--exchangeRate

					FROM			dbo.P_CustInvoiceItem AS PCII
					LEFT JOIN		tbProductGroupMaster AS TGM
					ON				(tgm.MaterialID = PCII.MaterialID)
					LEFT JOIN		P_CustInvoice AS PCI
					ON				PCI.InvoiceID = PCII.InvoiceID
					WHERE			PCII.InvoiceID IN (  SELECT   	[InvoiceID]
														 FROM		[dbo].[P_CustInvoice] AS PCI
														 WHERE		PCI.InvoiceDate >= @FromDate   
														 AND		PCI.InvoiceDate < DATEADD("D", 1, @ToDate)
														 AND		PCI.StatusCode LIKE '3')
				-- Stop Other from getting in
					AND				(PCII.MaterialID <> Null OR PCII.MaterialID != '')
				-- Material Group is Active
					AND				(TGM.fgActive = 'y')
				-- Export
					AND				TGM.[Group] LIKE 'Export'  ) AS T
	GROUP BY T.ProductGroup
	ORDER BY ProductName ASC

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptSummarySales_NonSTMImport]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Admin@Bravura
-- Create date: Nov 20,2024
-- Modified On: Nov 26, 2024
-- Description: This Procedure will be used in
--				Report Summary of Sales
--				NON STM Imppport  4 of 7 part
-- =============================================
CREATE     PROCEDURE [dbo].[SP_RptSummarySales_NonSTMImport]
	-- Add the parameters for the stored procedure here
	@FromDate datetime2, 
	@ToDate datetime2
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here

	-- NON STM IMPORT

	SELECT			
		MIN(T.ProductName) AS ProductName,
		SUM(T.Quantity) AS Quantity,
		MIN(T.UnitCode) AS "UnitCode",
		MIN(T.unitPrice) AS "MinPrice",
		MAX(T.unitPrice) AS "MaxPrice",
		SUM(T.TotalPriceUSD) AS "TotalPriceUSD",
		SUM(T.TotalPriceUSD) / SUM(T.Quantity) AS "AVGUSD",
		SUM(T.TotalPrice) AS "TotalPriceIDR",
		SUM(T.TotalPrice) / SUM(T.Quantity) AS "AVGIDR"
	FROM		   (SELECT		    
									PCII.InvoiceID,
									CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'ZOther'
									ELSE TGM.MaterialGroup + ' - '+TGM.MaterialDesc END AS ProductName,
									CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'Other'
									ELSE TGM.MaterialGroup END AS ProductGroup,
									PCII.Quantity,
									(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = PCII.QuantityUnitCode) AS UnitCode,
									PCII.TotalPrice,
									PCII.unitPrice,
									PCII.TotalPrice * PCI.exchangeRate AS TotalPriceUSD
									--exchangeRate

					FROM			dbo.P_CustInvoiceItem AS PCII
					LEFT JOIN		tbProductGroupMaster AS TGM
					ON				(tgm.MaterialID = PCII.MaterialID)
					LEFT JOIN		P_CustInvoice AS PCI
					ON				PCI.InvoiceID = PCII.InvoiceID
					WHERE			PCII.InvoiceID IN (  SELECT   	[InvoiceID]
														 FROM		[dbo].[P_CustInvoice] AS PCI
														 WHERE		PCI.InvoiceDate >= @FromDate   
														 AND		PCI.InvoiceDate < DATEADD("D", 1, @ToDate)
														 AND		PCI.StatusCode LIKE '3')
				-- Stop Other from getting in
					AND				(PCII.MaterialID <> Null OR PCII.MaterialID != '')
				-- Material Group is Active
					AND				(TGM.fgActive = 'y')
				-- Non STM Import
					AND				TGM.[Group] LIKE 'Non STM Resin - Import'  ) AS T
	GROUP BY T.ProductGroup
	ORDER BY ProductName ASC

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptSummarySales_NonSTMTrading]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Admin@Bravura
-- Create date: Nov 20,2024
-- Modified On: Nov 26, 2024
-- Description: This Procedure will be used in
--				Report Summary of Sales
--				NON STM Trading 5 of 7 part
-- =============================================
CREATE PROCEDURE [dbo].[SP_RptSummarySales_NonSTMTrading]
	-- Add the parameters for the stored procedure here
	@FromDate datetime2, 
	@ToDate datetime2
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here

	-- NON STM IMPORT

	SELECT			
		MIN(T.ProductName) AS ProductName,
		SUM(T.Quantity) AS Quantity,
		MIN(T.UnitCode) AS "UnitCode",
		MIN(T.unitPrice) AS "MinPrice",
		MAX(T.unitPrice) AS "MaxPrice",
		SUM(T.TotalPriceUSD) AS "TotalPriceUSD",
		SUM(T.TotalPriceUSD) / SUM(T.Quantity) AS "AVGUSD",
		SUM(T.TotalPrice) AS "TotalPriceIDR",
		SUM(T.TotalPrice) / SUM(T.Quantity) AS "AVGIDR"
	FROM		   (SELECT		    
									PCII.InvoiceID,
									CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'ZOther'
									ELSE TGM.MaterialGroup + ' - '+TGM.MaterialDesc END AS ProductName,
									CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'Other'
									ELSE TGM.MaterialGroup END AS ProductGroup,
									PCII.Quantity,
									(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = PCII.QuantityUnitCode) AS UnitCode,
									PCII.TotalPrice,
									PCII.unitPrice,
									PCII.TotalPrice * PCI.exchangeRate AS TotalPriceUSD
									--exchangeRate

					FROM			dbo.P_CustInvoiceItem AS PCII
					LEFT JOIN		tbProductGroupMaster AS TGM
					ON				(tgm.MaterialID = PCII.MaterialID)
					LEFT JOIN		P_CustInvoice AS PCI
					ON				PCI.InvoiceID = PCII.InvoiceID
					WHERE			PCII.InvoiceID IN (  SELECT   	[InvoiceID]
														 FROM		[dbo].[P_CustInvoice] AS PCI
														 WHERE		PCI.InvoiceDate >= @FromDate   
														 AND		PCI.InvoiceDate < DATEADD("D", 1, @ToDate)
														 AND		PCI.StatusCode LIKE '3')
				-- Stop Other from getting in
					AND				(PCII.MaterialID <> Null OR PCII.MaterialID != '')
				-- Material Group is Active
					AND				(TGM.fgActive = 'y')
				-- Non STM Import
					AND				TGM.[Group] LIKE 'Non STM Resin - Trading'  ) AS T
	GROUP BY T.ProductGroup
	ORDER BY ProductName ASC

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptSummarySales_PaymentType]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Admin@Bravura
-- Create date: Nov 21,2024
-- Modified On: Nov 26, 2024
-- Description: This Procedure will be used in
--				Report Summary of Sales
--				PaymentType 7 of 7 part
-- =============================================
CREATE     PROCEDURE [dbo].[SP_RptSummarySales_PaymentType]
	-- Add the parameters for the stored procedure here
	@FromDate datetime2, 
	@ToDate datetime2
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	-- Cash Credit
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
													 FROM        [dbo].[P_CustInvoice] AS PCI
													 WHERE       PCI.InvoiceDate >= @FromDate   
													 AND		 PCI.InvoiceDate < DATEADD(D, 1, @ToDate)
													 --AND		 PCI.StatusCode LIKE '3'
													 AND		 PCI.TermName IN (SELECT [ComboDisplay] FROM dbo.tbCombo WHERE ComboCode LIKE '71%' AND FgActive = 'y'))
							THEN 'Cash'
							ELSE 'Credit'
							END AS PaymentType
				FROM		dbo.P_CustInvoiceItem AS PCII

				--			JOIN Invoice
				JOIN		dbo.P_CustInvoice AS PCI
				ON			PCI.InvoiceID = PCII.InvoiceID
				

				--			JOIN TGM
				JOIN		dbo.tbProductGroupMaster AS TGM
				ON			TGM.MaterialID = PCII.MaterialID


				WHERE		PCI.InvoiceDate >= @FromDate 
				AND			PCI.InvoiceDate <  DATEADD("D", 1, @ToDate)

				-- Filter Offgrade Item
				AND			PCII.MaterialID != ''
				AND			PCII.MaterialID IS NOT NULL

				-- Material Group is Active
				-- Only Active productGroup is Calculated
				AND			(TGM.fgActive = 'y')
				--	Released
				AND			PCI.StatusCode LIKE '3'
				
				) AS T
	GROUP BY	T.PaymentType;


END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptSummarySales_PVCOffGrade]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Admin@Bravura
-- Create date: Nov 21,2024
-- Modified On: Nov 26, 2024
-- Description: This Procedure will be used in
--				Report Summary of Sales
--				PVC Off Grade and Block 6 of 7 part
-- =============================================
CREATE     PROCEDURE [dbo].[SP_RptSummarySales_PVCOffGrade]
	-- Add the parameters for the stored procedure here
	@FromDate datetime2, 
	@ToDate datetime2
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	-- Off Grade n Block
	SELECT			
		MIN(T.ProductName) AS ProductName,
		SUM(T.Quantity) AS Quantity,
		MIN(T.UnitCode) AS "UnitCode",
		MIN(T.unitPrice) AS "MinPrice",
		MAX(T.unitPrice) AS "MaxPrice",
		SUM(T.TotalPriceUSD) AS "TotalPriceUSD",
		SUM(T.TotalPriceUSD) / SUM(T.Quantity) AS "AVGUSD",
		SUM(T.TotalPrice) AS "TotalPriceIDR",
		SUM(T.TotalPrice) / SUM(T.Quantity) AS "AVGIDR"
	FROM		   (SELECT		    
									PCII.InvoiceID,
									CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'ZOther'
									ELSE TGM.MaterialGroup + ' - '+TGM.MaterialDesc END AS ProductName,
									CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'Other'
									ELSE TGM.MaterialGroup END AS ProductGroup,
									PCII.Quantity,
									(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = PCII.QuantityUnitCode) AS UnitCode,
									PCII.TotalPrice,
									PCII.unitPrice,
									PCII.TotalPrice * PCI.exchangeRate AS TotalPriceUSD
									--exchangeRate

					FROM			dbo.P_CustInvoiceItem AS PCII
					LEFT JOIN		tbProductGroupMaster AS TGM
					ON				(tgm.MaterialID = PCII.MaterialID)
					LEFT JOIN		P_CustInvoice AS PCI
					ON				PCI.InvoiceID = PCII.InvoiceID
					WHERE			PCII.InvoiceID IN (  SELECT   	[InvoiceID]
														 FROM		[dbo].[P_CustInvoice] AS PCI
														 WHERE		PCI.InvoiceDate >= @FromDate   
														 AND		PCI.InvoiceDate < DATEADD("D", 1, @ToDate)
														 AND		PCI.StatusCode LIKE '3')
				-- Stop Other from getting in
				-- No Material ID and Not Lease
					AND				(PCII.MaterialID = Null OR PCII.MaterialID = '')
					AND				UPPER(PCII.ItemDescription) NOT LIKE '%LEASE%'
					) AS T
	GROUP BY T.ProductGroup
	ORDER BY ProductName ASC


END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptSummarySales_STMOffSpec]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Admin@Bravura
-- Create date: Nov 20,2024
-- Modified On: Nov 26, 2024
-- Description: This Procedure will be used in
--				Report Summary of Sales
--				STM Off Spec 2 of 7 part
-- =============================================
CREATE   PROCEDURE [dbo].[SP_RptSummarySales_STMOffSpec]
	-- Add the parameters for the stored procedure here
	@FromDate datetime2, 
	@ToDate datetime2
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here

	-- STM Off Spec

	SELECT			
		MIN(T.ProductName) AS ProductName,
		SUM(T.Quantity) AS Quantity,
		MIN(T.UnitCode) AS "UnitCode",
		MIN(T.unitPrice) AS "MinPrice",
		MAX(T.unitPrice) AS "MaxPrice",
		SUM(T.TotalPriceUSD) AS "TotalPriceUSD",
		SUM(T.TotalPriceUSD) / SUM(T.Quantity) AS "AVGUSD",
		SUM(T.TotalPrice) AS "TotalPriceIDR",
		SUM(T.TotalPrice) / SUM(T.Quantity) AS "AVGIDR"
	FROM		   (SELECT		    
							PCII.InvoiceID,
							CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'ZOther'
							ELSE TGM.MaterialGroup + ' - '+TGM.MaterialDesc END AS ProductName,
							CASE WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'Other'
							ELSE TGM.MaterialGroup END AS ProductGroup,
							PCII.Quantity,
							(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = PCII.QuantityUnitCode) AS UnitCode,
							PCII.TotalPrice,
							PCII.unitPrice,
							PCII.TotalPrice * PCI.exchangeRate AS TotalPriceUSD
							--exchangeRate

					FROM			dbo.P_CustInvoiceItem AS PCII
					LEFT JOIN		tbProductGroupMaster AS TGM
					ON				(tgm.MaterialID = PCII.MaterialID)
					LEFT JOIN		P_CustInvoice AS PCI
					ON				PCI.InvoiceID = PCII.InvoiceID
					WHERE			PCII.InvoiceID IN (  SELECT   	[InvoiceID]
														 FROM		[dbo].[P_CustInvoice] AS PCI
														 WHERE		PCI.InvoiceDate >= @FromDate   
														 AND		PCI.InvoiceDate < DATEADD("D", 1, @ToDate)
														 AND		PCI.StatusCode LIKE '3')
				-- Stop Other from getting in
					AND				(PCII.MaterialID <> Null OR PCII.MaterialID != '')
				-- Material Group is Active
					AND				(TGM.fgActive = 'y')
				-- STM not non OFF spec
					AND				TGM.[Group] LIKE 'STM Resin Off Spec'
					) AS T
	GROUP BY T.ProductGroup
	ORDER BY ProductName ASC

END
GO
/****** Object:  StoredProcedure [dbo].[SP_RptSummarySales_STMOri]    Script Date: 1/13/2025 10:46:21 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Admin@Bravura
-- Create date: Nov 20,2024
-- Modified On: Nov 26, 2024
-- Description: This Procedure will be used in
--				Report Summary of Sales
--				STM Original 1 of 7 part
-- =============================================
CREATE   PROCEDURE [dbo].[SP_RptSummarySales_STMOri]
	-- Add the parameters for the stored procedure here
	@FromDate datetime2, 
	@ToDate datetime2
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here

	-- STM Original Resin
	SELECT			
		MIN(T.ProductName) AS ProductName,
		SUM(T.Quantity) AS Quantity,
		MIN(T.UnitCode) AS "UnitCode",
		MIN(T.unitPrice) AS "MinPrice",
		MAX(T.unitPrice) AS "MaxPrice",
		SUM(T.TotalPriceUSD) AS "TotalPriceUSD",
		SUM(T.TotalPriceUSD) / SUM(T.Quantity) AS "AVGUSD",
		SUM(T.TotalPrice) AS "TotalPriceIDR",
		SUM(T.TotalPrice) / SUM(T.Quantity) AS "AVGIDR"
	FROM		   (SELECT		    
									PCII.InvoiceID,
									CASE 
										WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'ZOther'
										ELSE TGM.MaterialGroup + ' - '+TGM.MaterialDesc END AS ProductName,
									CASE 
										WHEN (PCII.MaterialID = NULL OR PCII.MaterialID = '') THEN 'Other'
										ELSE TGM.MaterialGroup END AS ProductGroup,
									PCII.Quantity,
									(SELECT USER_UOM FROM uomMapping WHERE SAP_UOM = PCII.QuantityUnitCode) AS UnitCode,
									PCII.TotalPrice,
									PCII.unitPrice,
									PCII.TotalPrice * PCI.exchangeRate AS TotalPriceUSD
									--exchangeRate

					FROM			dbo.P_CustInvoiceItem AS PCII
					LEFT JOIN		tbProductGroupMaster AS TGM
					ON				(tgm.MaterialID = PCII.MaterialID)
					LEFT JOIN		P_CustInvoice AS PCI
					ON				PCI.InvoiceID = PCII.InvoiceID
					WHERE			PCII.InvoiceID IN (  SELECT   	[InvoiceID]
														 FROM		[dbo].[P_CustInvoice] AS PCI
														 WHERE		PCI.InvoiceDate >= @FromDate   
														 AND		PCI.InvoiceDate < DATEADD("D", 1, @ToDate)
														 AND		PCI.StatusCode LIKE '3')
				-- Stop Other from getting in
					AND				(PCII.MaterialID <> Null OR PCII.MaterialID != '')
				-- Material Group is Active
					AND				(TGM.fgActive = 'y')
				-- STM Original
					AND				TGM.[Group] LIKE 'STM Resin'
					) AS T
	GROUP BY T.ProductGroup
	ORDER BY ProductName ASC


END
GO
