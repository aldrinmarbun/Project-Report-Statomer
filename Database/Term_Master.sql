USE [Report.Data]
GO
/****** Object:  Table [dbo].[tbTermDt]    Script Date: 10/30/2024 1:27:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbTermDt](
	[TermCode] [varchar](8) NOT NULL,
	[Period] [int] NULL,
	[TypeRange] [varchar](10) NULL,
	[XRange] [int] NULL,
	[Percentage] [decimal](18, 2) NULL,
	[PPn] [decimal](18, 2) NULL,
 CONSTRAINT [PK_tbTermDt] PRIMARY KEY CLUSTERED 
(
	[TermCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tbTermHd]    Script Date: 10/30/2024 1:27:57 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbTermHd](
	[TermCode] [varchar](8) NOT NULL,
	[TermName] [varchar](200) NULL,
	[TypeRange] [varchar](10) NULL,
	[XPeriod] [int] NULL,
	[XRange] [int] NULL,
	[Condition] [varchar](20) NULL,
	[AddDay] [int] NULL,
	[UserID] [varchar](30) NULL,
	[UserDate] [datetime] NULL,
 CONSTRAINT [PK_tbTermHd] PRIMARY KEY CLUSTERED 
(
	[TermCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z001', 1, N'day', 14, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z002', 1, N'day', 150, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z003', 1, N'day', 1, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z004', 1, N'day', 180, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z005', 1, N'week', 1, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z006', 1, N'day', 21, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z007', 1, N'month', 2, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z008', 1, N'month', 2, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z009', 1, N'day', 30, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z010', 1, N'day', 3, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z011', 1, N'month', 3, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z012', 1, N'month', 3, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z013', 1, N'day', 45, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z014', 1, N'day', 5, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z015', 1, N'day', 60, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z016', 1, N'day', 7, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z017', 1, N'day', 90, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z018', 1, N'day', 1, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z019', 1, N'day', 0, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z020', 1, N'day', 0, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z021', 1, N'day', 10, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z022', 1, N'day', 30, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z023', 1, N'day', 5, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z024', 1, N'day', 5, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z025', 1, N'day', 5, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z026', 1, N'day', 30, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z027', 1, N'day', 45, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z028', 1, N'day', 60, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z029', 1, N'day', 60, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z030', 1, N'day', 60, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z031', 1, N'day', 1, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermDt] ([TermCode], [Period], [TypeRange], [XRange], [Percentage], [PPn]) VALUES (N'Z032', 1, N'day', 1, CAST(100.00 AS Decimal(18, 2)), CAST(100.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z001', N'14 Days', N'day', 1, 14, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z002', N'150 Hari setelah tanggal Surat Jalan Terakhir', N'day', 1, 150, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z003', N'Date Of 15 Next Month', N'day', 1, 1, N'End of Month', 15, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z004', N'180 Hari Dari Tanggal Surat Jalan', N'day', 1, 180, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z005', N'Date Of 20 Next Month', N'week', 1, 1, N'End of Month', 20, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z006', N'21 Days', N'day', 1, 21, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z007', N'2 Months', N'month', 1, 2, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z008', N'2 Months Ending', N'month', 1, 2, N'End of Month', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z009', N'30 Days', N'day', 1, 30, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z010', N'3 Days', N'day', 1, 3, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z011', N'3 Months Ending', N'month', 1, 3, N'End of Month', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z012', N'3 Months', N'month', 1, 3, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z013', N'45 Days', N'day', 1, 45, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z014', N'5 Days', N'day', 1, 5, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z015', N'60 Days', N'day', 1, 60, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z016', N'7 Days', N'day', 1, 7, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z017', N'90 Days', N'day', 1, 90, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z018', N'Cash Before Delivery', N'day', 1, 1, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z019', N'Cash As PO Note', N'day', 1, 0, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z020', N'Cash', N'day', 1, 0, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z021', N'T/T Remittance 10 Days After B/L Date', N'day', 1, 10, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z022', N'T/T 30 Days After B/L Date', N'day', 1, 30, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z023', N'T.T. Remittance At 5 Days After B/L Date', N'day', 1, 5, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z024', N'T.T. Remittance In 5 Days After Receipt Of S/Docs.', N'day', 1, 5, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z025', N'LC At Sight', N'day', 1, 5, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z026', N'LC 30 Days', N'day', 1, 30, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z027', N'LC 45 Days', N'day', 1, 45, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z028', N'60 Hari Dari Tgl Surat Jalan Terakhir', N'day', 1, 60, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z029', N'60 Hari Setelah Tanggal Terakhir Surat Jalan', N'day', 1, 60, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z030', N'LC 60 Days', N'day', 1, 60, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z031', N'T/T Before Shipment', N'day', 1, 1, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
INSERT [dbo].[tbTermHd] ([TermCode], [TermName], [TypeRange], [XPeriod], [XRange], [Condition], [AddDay], [UserID], [UserDate]) VALUES (N'Z032', N'T/T Remittance', N'day', 1, 1, N'Same With Range', 0, N'Yedi', CAST(N'2024-10-30T13:00:14.747' AS DateTime))
GO
