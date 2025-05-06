-- _metadata is for any additional data eg: _isPaidFull, and any unaccounted data in design phase
-- ReceiptData = a Json -> {
--								_r: [	{
--											receiptNo: "string",
	--										receiptDate: "Date", --> MM/DD/YYYY
	--										receiptAmount: decimal(32,30)
	--									},
	--									{
	--										receiptNo: "string",
	--										receiptDate: "Date", --> MM/DD/YYYY
	--										receiptAmount: decimal(32,30)
	--									},
--									]
--}
--
--
USE [Report.Data]
GO
/****** Object:  Table [dbo].[tbF_DeliveryNote]    Script Date: 5/6/2025 9:11:51 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbF_DeliveryNote](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[DeliveryNoteID] [nvarchar](8) NOT NULL,
	[InvoiceID] [varchar](64) NULL,
	[CustomerCode] [nvarchar](128) NULL,
	[CustomerName] [nvarchar](128) NULL,
	[DeliveryDate] [datetime2](7) NULL,
	[TransporterCode] [nvarchar](128) NULL,
	[TransporterName] [nvarchar](128) NULL,
	[ReceiveDate] [datetime2](7) NULL,
	[DeliveryInterval] [int] NULL,
	[Remark] [nvarchar](max) NULL,
	[LastChangeDateTime] [datetime2](7) NULL,
	[CancellationStatusText] [nvarchar](128) NULL,
	[ReleaseStatusText] [nvarchar](128) NULL,
	[_metadata] [varchar](max) NULL,
	
	
 CONSTRAINT [PK_F_DeliveryNote] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tbF_Invoice]    Script Date: 5/6/2025 9:11:51 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbF_Invoice](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[InvoiceNumber] [varchar](8) NOT NULL,
	[CustomerCode] [nvarchar](128) NULL,
	[CustomerName] [nvarchar](128) NULL,
	[InvoiceDate] [datetime2](7) NULL,
	[InvoiceDueDate] [datetime2](7) NULL,
	[InvoicePrintDate] [datetime2](7) NULL,
	[TermCode] [varchar](128) NULL,
	[TermName] [varchar](128) NULL,
	[CurrencyCode] [varchar](32) NULL,
	[ExchangeRate] [decimal](32, 25) NULL,
	[Amount] [decimal](21, 4) NULL,
	[InvoiceFPPrintDate] [datetime2](7) NULL,
	[InvoiceSentEmailDate] [datetime2](7) NULL,
	[InvoiceConfirmedSentEmailDate] [datetime2](7) NULL,
	[InvoiceSentLetterDate] [datetime2](7) NULL,
	[Remark] [nvarchar](max) NULL,
	[SAPLastChangeDateTime] [datetime2](7) NULL,
	[LocalLastChangeDateTime] [datetime2](7) NULL,
	[CancellationIndicator] [varchar](512) NULL,
	[ReleaseStatusCode] [varchar](512) NULL,
	[ReleaseStatus] [varchar](512) NULL,
	[fgPrint] [int] NULL,
	[ReceiptData] [varchar](max) NULL,
	[_metadata] [varchar](max) NULL,
 CONSTRAINT [PK_F_Invoice] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
