USE [Report.Data]
GO
/****** Object:  UserDefinedFunction [dbo].[FloatToStr]    Script Date: 10/30/2024 9:44:45 AM ******/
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
/****** Object:  StoredProcedure [dbo].[SP_FindDueDate]    Script Date: 10/30/2024 9:44:45 AM ******/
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
/****** Object:  StoredProcedure [dbo].[SP_GetDateEnd]    Script Date: 10/30/2024 9:44:45 AM ******/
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
/****** Object:  StoredProcedure [dbo].[SP_GetDateStart]    Script Date: 10/30/2024 9:44:45 AM ******/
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
/****** Object:  StoredProcedure [dbo].[SP_MKTRptSalesDetailInv]    Script Date: 10/30/2024 9:44:45 AM ******/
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
/****** Object:  StoredProcedure [dbo].[SP_MKTRptSalesMonthly]    Script Date: 10/30/2024 9:44:45 AM ******/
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
/****** Object:  StoredProcedure [dbo].[SP_RptListCustInv]    Script Date: 10/30/2024 9:44:45 AM ******/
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
