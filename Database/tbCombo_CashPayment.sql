USE [Report.Data]
GO

INSERT INTO [dbo].[tbCombo]
           ([ComboCode]
           ,[ComboName]
           ,[ComboDisplay]
           ,[FgActive])
     VALUES
           ('71001'
           ,'CashPaymentType'
           ,'Cash'
           ,'y')

INSERT INTO [dbo].[tbCombo]
           ([ComboCode]
           ,[ComboName]
           ,[ComboDisplay]
           ,[FgActive])
     VALUES
           ('71002'
           ,'CashPaymentType'
           ,'Cash Before Delivery'
           ,'y')

INSERT INTO [dbo].[tbCombo]
           ([ComboCode]
           ,[ComboName]
           ,[ComboDisplay]
           ,[FgActive])
     VALUES
           ('71003'
           ,'CashPaymentType'
           ,'Immediately'
           ,'y')
GO


