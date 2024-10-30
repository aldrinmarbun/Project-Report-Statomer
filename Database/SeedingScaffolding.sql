
-- Combo Scaffolding
SELECT	'new Combo {ComboCode = "' + ComboCode + '", ' + 
		'ComboName = "' + ComboName + '", ' + 
		'ComboDisplay = "' + ComboDisplay + '", ' +
		'FgActive = "' + FgActive + '"},'
FROM tbCombo;



-- PayType Scaff
SELECT * FROM tbPayType;

SELECT	'new PayType {PayCode = "' + PayCode + '", ' +
		'PayName = "' + PayName + '", ' +
		'CurrCode = "' + CurrCode  + '", ' +
		'Bank = "' + Bank + '", ' +
		'NoRekening = "' + NoRekening + '", ' +
		'NamaRekening = "' + NamaRekening + '", ' +
		'BankBranch = "' + BankBranch + '", ' +
		'BankAddr = "' + BankAddr + '", ' +
		'FgNotes = "' + FgNotes + '", ' +
		'UserID = "' + UserID + '", ' +
		'UserDate = DateTime.Parse("' + convert(varchar(25), UserDate, 120)  + '")}, '


FROM tbPayType;


-- Product Group Scaff
go
SELECT * FROM tbProductGroupMaster;

SELECT	'new ProductGroup { ID = ' + convert(varchar(12), ID) + ', ' +
		'MaterialID = "' + MaterialID + '", ' +
		'MaterialGroup = "' + MaterialGroup + '", ' +
		'MaterialDesc = "' + MaterialDesc + '", ' +
		'ProductCat = "' + ProductCat + '", ' +
		'fgActive = "' + fgActive + '"}, '


FROM tbProductGroupMaster;


--- TermDT Scaff

SELECT * FROM tbTermDt;

SELECT 
		'new TermDt { TermCode = "' + TermCode + '", ' +
		'Period = ' + CONVERT(varchar(12), Period) + ', ' +
		'TypeRange = "' + TypeRange + '", ' +
		'XRange = ' + CONVERT(varchar(12), XRange) + ', ' +
		'Percentage = (decimal?)' + CONVERT(varchar(12), Percentage) + ', ' +
		'PPn = (decimal?)' + CONVERT(varchar(12), PPn) +'}, '


FROM tbTermDt;


-- TermHD Scaff

Select * from tbTermHd;

SELECT		
			'new TermHd { TermCode = "' + TermCode + '", ' +
			'TermName = "' + TermName + '", ' +
			'TypeRange = "' + TypeRange + '", ' +
			'XPeriod = ' + CONVERT(varchar(12), XPeriod) + ', ' +
			'XRange = ' + CONVERT(varchar(12), XRange) + ', ' +
			'Condition = "' + Condition + '", ' +
			'AddDay = ' + CONVERT(varchar(12), AddDay) + ', ' +
			'UserID = "' + UserID + '", ' +

FROM		tbTermHd;
