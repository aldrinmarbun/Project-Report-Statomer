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
-- Author:			Admin@Bravura
-- Create date:		May 11, 2025
-- Description:		For Finance Report Export
-- =============================================
CREATE OR ALTER PROCEDURE  SP_RptFinanceExport
	-- Add the parameters for the stored procedure here
	@StartDate		datetime2(7),
	@EndDate		datetime2(7),
	@PaymentStatus	varchar(64),
	@PartialDate	datetime2(7)

AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	-- Final container 
	-- this one will be returned
	DECLARE @financeReportResult TABLE(
		ReceiptNumber				varchar(128),
		-- INVOICE --
		CustomerName				varchar(256),
		InvoiceNumber				varchar(256),
		InvoiceDate					datetime2(7),
		Term						varchar(256), -- Term Alias
		InvoiceDueDate				datetime2(7),
		InvoicePrintDate			datetime2(7),
		FPPrintDate					datetime2(7),		
		ReceiptPODate				datetime2(7),
		SentEmailDate				datetime2(7),
		ConfirmEmailDate			datetime2(7),
		-- Delivery Note
		DeliveryNoteNumber			varchar(256),
		DeliveryDate				datetime2(7),
		DeliveryReceiveDate			datetime2(7),
		PaymentDate					datetime2(7),	-- ReceiptDate	$._r.[*].receiptDate
		SentDate					datetime2(7),	-- INVOICE TOO
		SJDateTilReceiveSJDate		int,			-- Kalkulasi		Tanggal SJ			-> Tanngal SJ Received 
		InvoiceDateTilPrintDate		int,			-- Kalkulasi		Invoice Date		-> Invoice Print Date
		InvoicePrintDateTilFPDate	int,			-- Kalkulasi		Invoice Print Date 	-> FP Print Date
		InvoicePrintTilSentDate		int,			-- Kalkulasi		Invoice Print Date  -> SentDate
		FPDateTilSentDate			int,			-- Kalkulasi		FP Print Date  		-> SentDate
		DelayPayment				int,			-- Kalkulasi		paymentDate-DueDate
		DelayPayment2				int,			-- Kalkulasi		??
		AmountInvoice				decimal(32,12),	
		AmountPaid					decimal(32,12),	-- ReceiptDate	$._r.[*].receiptAmount
		IsPaidInFull				BIT
	);

	-- Will contain separate receipt for all invoice within selected date
	DECLARE @receiptContainer	TABLE(
		InvoiceNumber				varchar(128),
		IsPaidInFull				Bit,
		ReceiptNumber				varchar(128),
		ReceiptDate					datetime2(7),
		ReceiptAmount				decimal(32,12),
		ReceiptDescription			varchar(256),
		CurrencyCode				varchar(256)
	);

	-- F_Invoice and F_DeliveryNote Container
	DECLARE @FInvoiceCont		TABLE(
		InvoiceNumber				varchar(128),
		CustomerName				varchar(512),
		InvoiceDate					datetime2(7),
		InvoiceDueDate				datetime2(7),
		InvoicePrintDate			datetime2(7),
		InvoiceTerm					varchar(256),
		InvoiceFPPrintDate			datetime2(7),
		InvoiceSentEmailDate		datetime2(7),
		InvoiceConfirmEmailDate		datetime2(7),
		InvoiceSentLetterDate		datetime2(7),
		InvoiceReceiptPODate		datetime2(7),
		InvoiceAmount				decimal(32,12)
	);

	DECLARE @FDeliveryNoteCont	TABLE(
		DeliveryNoteNumber			varchar(128),
		InvoiceNumber				varchar(128),
		DeliveryDate				datetime2(7),
		ReceiveDate					datetime2(7)
	);

	DECLARE		@ValidFInvoices TABLE (
		InvoiceNumber				varchar(128),
		ReceiptData					varchar(MAX)
	);



	-- START 
	INSERT INTO @FInvoiceCont
	SELECT		
				TFI.InvoiceNumber,
				TFI.CustomerName,
				TFI.InvoiceDate,
				TFI.InvoiceDueDate,
				TFI.InvoicePrintDate,
				TFI.TermName,
				TFI.InvoiceFPPrintDate,
				TFI.InvoiceSentEmailDate,
				TFI.InvoiceConfirmedSentEmailDate,
				TFI.InvoiceSentLetterDate,
				TFI.ReceiptPODate,
				TFI.Amount
	FROM		tbF_Invoice AS TFI
	-- FILTER DATE
	WHERE		TFI.InvoiceDate > @StartDate
	AND			TFI.InvoiceDate < DATEADD(DAY, 1, @EndDate)
	-- FILTER ACTIVE Invoice
	AND			UPPER(TFI.CancellationIndicator) LIKE UPPER('False')
	AND			TFI.ReleaseStatusCode LIKE '3';

	INSERT INTO @ValidFInvoices
	SELECT		
				TFI.InvoiceNumber,
				TFI.ReceiptData
	FROM		tbF_Invoice AS TFI
	WHERE		TFI.InvoiceDate > @StartDate
	AND			TFI.InvoiceDate < DATEADD(DAY, 1, @EndDate);

	-- THIS ONE IS FOR THE LOOP BELOW
	-- !!! DONT USE AGAIN
	-- !!! IT Ethereal
	DECLARE @CurrInvoiceNumber	varchar(256),
		    @CurrIsPaidInFull	BIT,
			@CurrReceiptData	varchar(MAX);

	WHILE EXISTS(SELECT * FROM @ValidFInvoices)
		BEGIN
			SELECT TOP 1
						@CurrInvoiceNumber = VFI.InvoiceNumber,
						@CurrIsPaidInFull  = (SELECT COALESCE(CAST(JSON_VALUE(VFI.ReceiptData, '$.isPaidInFull') AS BIT), 0)),
						@CurrReceiptData   = VFI.ReceiptData
			FROM		@ValidFInvoices AS VFI
			ORDER BY	VFI.InvoiceNumber


			INSERT INTO @FDeliveryNoteCont 
			SELECT
						TFD.DeliveryNoteID,
						TFD.InvoiceID,
						TFD.DeliveryDate,
						TFD.ReceiveDate
			FROM		tbF_DeliveryNote AS TFD
			WHERE		TFD.InvoiceID = @CurrInvoiceNumber
			AND			UPPER(TFD.CancellationStatusText) LIKE UPPER('Not Canceled')
			AND			UPPER(TFD.ReleaseStatusText) LIKE UPPER('Released');




			INSERT INTO @receiptContainer
			SELECT		
						J.InvoiceNumber,
						J.IsPaidInFull,
						J.ReceiptNumber,
						J.ReceiptDate,
						J.ReceiptAmount,
						J.ReceiptDescription,
						J.CurrencyCode
			FROM		(
					SELECT 
						@CurrInvoiceNumber AS InvoiceNumber,
						@CurrIsPaidInFull AS IsPaidInFull,
						receiptNumber AS ReceiptNumber,
						receiptDate AS ReceiptDate,
						receiptAmount AS ReceiptAmount,
						receiptDescription AS ReceiptDescription,
						currencyCode AS CurrencyCode
					FROM OPENJSON(@CurrReceiptData, '$._r')
					WITH (
							receiptNumber		varchar(16) '$.receiptNumber',
							receiptDate			datetime2(7) '$.receiptDate',
							receiptDescription	varchar(MAX) '$.receiptDescription',
							receiptAmount		decimal(32,12) '$.receiptAmount',
							currencyCode		varchar(256)'$.currencyCode'
					) 
				
			
			) AS J

			DELETE FROM @ValidFInvoices 
			WHERE		InvoiceNumber	= @CurrInvoiceNumber
			AND			ReceiptData		= @CurrReceiptData
		END

	-- LOGIC FOR JOINING 
	-- FROM INVOICE -> SJ -> Receipt
	-- 1 Invoice -> n SJ
	-- 1 Invoice -> m Receipt
	-- 1 Invoice -> n.m entry


	--SELECT * FROM @FInvoiceCont AS FIC
	INSERT INTO @financeReportResult
		(ReceiptNumber, CustomerName, InvoiceNumber, InvoiceDate, Term, InvoiceDueDate, InvoicePrintDate, FPPrintDate, ReceiptPODate,
		SentEmailDate, ConfirmEmailDate, DeliveryNoteNumber, DeliveryDate, DeliveryReceiveDate, PaymentDate, SentDate, AmountInvoice, AmountPaid,IsPaidInFull)
	SELECT		
				REC.ReceiptNumber,
				FIC.CustomerName,
				FIC.InvoiceNumber,
				FIC.InvoiceDate,
				FIC.InvoiceTerm,
				FIC.InvoiceDueDate,
				FIC.InvoicePrintDate,
				FIC.InvoiceFPPrintDate,
				FIC.InvoiceReceiptPODate,
				FIC.InvoiceSentEmailDate,
				FIC.InvoiceConfirmEmailDate,


				FDC.DeliveryNoteNumber,
				FDC.DeliveryDate,
				FDC.ReceiveDate,
				
				REC.ReceiptDate,
				FIC.InvoiceSentLetterDate,
				FIC.InvoiceAmount,
				REC.ReceiptAmount,
				REC.IsPaidInFull

	FROM		@FInvoiceCont AS FIC
	LEFT JOIN	@FDeliveryNoteCont AS FDC
	ON			FDC.InvoiceNumber = FIC.InvoiceNumber
	LEFT JOIN   @receiptContainer AS REC
	ON			REC.InvoiceNumber = FIC.InvoiceNumber

	

	IF UPPER(@PaymentStatus) = 'PARTIAL'
		BEGIN
			UPDATE	@financeReportResult
			SET		SentDate = SentDate 
		END
	ELSE
		BEGIN

			DELETE FROM @financeReportResult
			WHERE	IsPaidInFull = 0				-- Remove the partial	
		END
	
	
	UPDATE	@financeReportResult
	SET		SJDateTilReceiveSJDate = dbo.SF_IntervalDate(DeliveryDate, DeliveryReceiveDate, 0),
			InvoiceDateTilPrintDate = dbo.SF_IntervalDate(InvoiceDate, InvoicePrintDate, 0),
			InvoicePrintDateTilFPDate = dbo.SF_IntervalDate(InvoicePrintDate, FPPrintDate, 0),
			InvoicePrintTilSentDate = dbo.SF_IntervalDate(InvoicePrintDate, SentDate, 0),
			FPDateTilSentDate = dbo.SF_IntervalDate(FPPrintDate, SentDate, 0),
			DelayPayment = dbo.SF_IntervalDate(InvoiceDueDate, PaymentDate, 0),
			DelayPayment2 = dbo.SF_IntervalDate(InvoiceDueDate, PaymentDate, 1)

	
	SELECT * FROM @financeReportResult
	-- SP_RptFinanceExport '01-01-2025', '01-07-2025', 'FULL', null
END
GO
SP_RptFinanceExport '01-01-2025', '01-07-2025', 'FULL', null