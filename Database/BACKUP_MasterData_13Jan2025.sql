USE [Report.Data]
GO
/****** Object:  Table [dbo].[tbInspectionMaster]    Script Date: 1/13/2025 10:42:25 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbInspectionMaster](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[FindingCode] [varchar](32) NULL,
	[FindingName] [varchar](32) NOT NULL,
	[FindingUOM] [varchar](32) NULL,
	[FindingSpecification] [varchar](32) NOT NULL,
	[FindingMethod] [varchar](32) NOT NULL,
	[fgActive] [varchar](1) NULL,
 CONSTRAINT [PK_tbInspectionMaster] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tbPNLCoaMaster]    Script Date: 1/13/2025 10:42:25 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbPNLCoaMaster](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[GLText] [varchar](128) NOT NULL,
	[GLCode] [varchar](16) NOT NULL,
	[FormatedGLAcc] [varchar](128) NOT NULL,
	[MajorGroupCode] [varchar](16) NOT NULL,
	[MajorGroupName] [varchar](128) NOT NULL,
	[Note] [varchar](128) NULL,
	[FgActive] [int] NULL,
	[CreationDateTime] [datetime2](7) NULL,
	[SummaryCategory] [varchar](50) NULL,
 CONSTRAINT [PK_tbPNLCoaMaster] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tbProductGroupMaster]    Script Date: 1/13/2025 10:42:25 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbProductGroupMaster](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[MaterialID] [varchar](32) NULL,
	[MaterialGroup] [varchar](32) NULL,
	[MaterialDesc] [varchar](64) NULL,
	[ProductCat] [varchar](32) NULL,
	[Group] [varchar](32) NULL,
	[fgActive] [varchar](1) NULL,
 CONSTRAINT [PK_tbProductGroupMaster] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tbRawMaterialMaster]    Script Date: 1/13/2025 10:42:25 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbRawMaterialMaster](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[MaterialID] [varchar](32) NULL,
	[Description] [varchar](128) NULL,
	[ProductCategory] [varchar](128) NULL,
	[fgActive] [varchar](1) NULL,
 CONSTRAINT [PK_tbRawMaterialMaster] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[tbInspectionMaster] ON 
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (1, N'S57_1', N'K-Value', N'-', N'55.0 - 63.0', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (2, N'S57_10', N'Plasticizer Absorption', N'PHR', N'17.66 - 20.24', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (3, N'S57_2', N'Volatile Matter (w %)', N'( wt % )', N'Max 0,5', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (4, N'S57_3', N'Bulk Density (g / cc)', N'( g / cc )', N'0.41 - 0.60', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (5, N'S57_4', N'42 Mesh Pass (wt %)', N'( wt % )', N'Min. 99.0', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (6, N'S57_5', N'Residual VCM (Wt pmm)', N'( Wt pmm )', N'Max. 5.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (7, N'S57_6', N'Foreign Matter', N'-', N'0 - 10', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (8, N'S57_7', N'Fish Eye', N'pcs/ 50 cm2', N'', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (9, N'S57_8', N'100 Mesh Pass', N'100 MP %', N'98.00 - 99.80', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (10, N'S57_9', N'Color of Powder, YI', N'-', N'0 - 5.0', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (11, N'57_1', N'K-Value', N'-', N'55.0 - 63.0', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (12, N'57_10', N'Plasticizer Absorption', N'PHR', N'17.66 - 20.24', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (13, N'57_2', N'Volatile Matter (w %)', N'( wt % )', N'Max. 0.50', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (14, N'57_3', N'Bulk Density (g / cc)', N'( g / cc )', N'0.45 - 0.60', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (15, N'57_4', N'42 Mesh Pass (wt %)', N'( wt % )', N'Min. 99.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (16, N'57_5', N'Residual VCM (Wt pmm)', N'( Wt pmm )', N'Max. 5.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (17, N'57_6', N'Foreign Matter', N'-', N'0 - 10', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (18, N'57_7', N'Fish Eye ( 3", 5", 7", 9")', N'pcs/ 50 cm2', N'9 Minutes : Max.2', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (19, N'57_8', N'100 Mesh Pass (100 MP %)', N'100 MP %', N'98.00 - 99.80', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (20, N'57_9', N'Color of Powder, YI', N'-', N'0 - 5.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (21, N'65S_1', N'K-Value', N'-', N'63.1 - 69.0', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (22, N'65S_10', N'Plasticizer Absorption', N'PHR', N'Min. 23.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (23, N'65S_2', N'Volatile Matter (w %)', N'( wt % )', N'Max. 0.50', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (24, N'65S_3', N'Bulk Density (g / cc)', N'( g / cc )', N'0.45 - 0.65', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (25, N'65S_4', N'42 Mesh Pass (wt %)', N'( wt % )', N'Min. 99.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (26, N'65S_5', N'Residual VCM (Wt pmm)', N'( Wt pmm )', N'Max. 5.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (27, N'65S_6', N'Foreign Matter', N'-', N'0 - 10', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (28, N'65S_8', N'100 Mesh Pass', N'100 MP %', N'Min. 75%', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (29, N'65S_9', N'Color of Powder, YI', N'-', N'0 - 5.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (30, N'65_1', N'K-Value', N'-', N'63.1 - 69.0', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (31, N'65_10', N'Plasticizer Absorption', N'PHR', N'19.82 - 24.08', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (32, N'65_2', N'Volatile Matter (w %)', N'( wt % )', N'Max. 0.50', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (33, N'65_3', N'Bulk Density (g / cc)', N'( g / cc )', N'0.45 - 0.60', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (34, N'65_4', N'42 Mesh Pass (wt %)', N'( wt % )', N'Min. 99.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (35, N'65_5', N'Residual VCM (Wt pmm)', N'( Wt pmm )', N'Max. 5.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (36, N'65_6', N'Foreign Matter', N'-', N'0 - 10', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (37, N'65_7', N'Fish Eye ( 3", 5", 7", 9")', N'pcs/ 50 cm2', N'9 Minutes : Max.2', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (38, N'65_8', N'100 Mesh Pass', N'100 MP %', N'33.76 - 60.34', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (39, N'65_9', N'Color of Powder, YI', N'-', N'0 - 5.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (40, N'70_1', N'K-Value', N'-', N'69.1 - 75.0', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (41, N'70_10', N'Plasticizer Absorption', N'PHR', N'27.13 - 32.35', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (42, N'70_2', N'Volatile Matter (w %)', N'( wt % )', N'Max. 0.50', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (43, N'70_3', N'Bulk Density (g / cc)', N'( g / cc )', N'0.45 - 0.60', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (44, N'70_4', N'42 Mesh Pass (wt %)', N'( wt % )', N'Min. 99.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (45, N'70_5', N'Residual VCM (Wt pmm)', N'( Wt pmm )', N'Max. 5.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (46, N'70_6', N'Foreign Matter', N'-', N'0 - 10', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (47, N'70_7', N'Fish Eye ( 3", 5", 7", 9")', N'pcs/ 50 cm2', N'9 Minutes : Max.2', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (48, N'70_8', N'100 Mesh Pass', N'100 MP %', N'86.06 - 99.26', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (49, N'70_9', N'Color of Powder, YI', N'-', N'0 - 5.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (50, N'CA_38', N'Fish Eye ( 3", 5", 7", 9")', N'pcs/ 50 cm2', N'9 Minutes : Max.2', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (51, N'CA_43', N'Moisture Content', N'-', N'Max. 0.5%', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (52, N'CA_44', N'60 Mesh On', N'60 MO %', N'0.00', N'-', N'y')
GO
INSERT [dbo].[tbInspectionMaster] ([ID], [FindingCode], [FindingName], [FindingUOM], [FindingSpecification], [FindingMethod], [fgActive]) VALUES (53, N'CA_45', N'80 Mesh On', N'80 MO %', N'Max 2%', N'-', N'y')
GO
SET IDENTITY_INSERT [dbo].[tbInspectionMaster] OFF
GO
SET IDENTITY_INSERT [dbo].[tbPNLCoaMaster] ON 
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (1, N'Sales Domestic', N'311101 ', N'311101 - Sales Domestic', N'3111', N'Sales', NULL, 1, NULL, N'Net Sales')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (2, N'Sales Export', N'311102 ', N'311102 - Sales Export', N'3111', N'Sales', NULL, 1, NULL, N'Net Sales')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (3, N'Sales Offgrade', N'311103 ', N'311103 - Sales Offgrade', N'3111', N'Sales', NULL, 1, NULL, N'Net Sales')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (4, N'Sales Return', N'311104 ', N'311104 - Sales Return', N'3111', N'Sales', NULL, 1, NULL, N'Net Sales')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (5, N'Interest-Jasa Giro', N'321101 ', N'321101 - Interest-Jasa Giro', N'3211', N'Non Operating Income', NULL, 1, NULL, N'Other Income')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (6, N'Interest-Time Deposit', N'321102 ', N'321102 - Interest-Time Deposit', N'3211', N'Non Operating Income', NULL, 1, NULL, N'Other Income')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (7, N'Interest-Employee Loan', N'321103 ', N'321103 - Interest-Employee Loan', N'3211', N'Non Operating Income', NULL, 1, NULL, N'Other Income')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (8, N'Gain/(Loss) Sold of  F/A', N'321201 ', N'321201 - Gain/(Loss) Sold of  F/A', N'3212', N'NOI Other', NULL, 1, NULL, N'Other Income')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (9, N'Gain/(Loss) Sold of  -Land', N'321202 ', N'321202 - Gain/(Loss) Sold of  -Land', N'3212', N'NOI Other', NULL, 1, NULL, N'Other Income')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (10, N'Interest-Delayed Payment', N'321301 ', N'321301 - Interest-Delayed Payment', N'3213', N'NOI Other', NULL, 1, NULL, N'Other Income')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (11, N'Sold Of Pvc Under Off Grade', N'321302 ', N'321302 - Sold Of Pvc Under Off Grade', N'3213', N'NOI Other', NULL, 1, NULL, N'Other Income')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (12, N'Sold Of Scrap(Brng Bekas)', N'321303 ', N'321303 - Sold Of Scrap(Brng Bekas)', N'3213', N'NOI Other', NULL, 1, NULL, N'Other Income')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (13, N'Claim Insurance', N'321304 ', N'321304 - Claim Insurance', N'3213', N'NOI Other', NULL, 1, NULL, N'Other Income')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (14, N'Deviden', N'321305 ', N'321305 - Deviden', N'3213', N'NOI Other', NULL, 1, NULL, N'Other Income')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (15, N'Ball Tank Lease Income', N'321306 ', N'321306 - Ball Tank Lease Income', N'3213', N'NOI Other', NULL, 1, NULL, N'Other Income')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (16, N'Transportation Domestic', N'411101 ', N'411101 - Transportation Domestic', N'4111', N'Seling Expenses (Domestic)', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (17, N'Insurance Inland Cargo', N'411102 ', N'411102 - Insurance Inland Cargo', N'4111', N'Seling Expenses (Domestic)', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (18, N'Claim Insurance Inland', N'411103 ', N'411103 - Claim Insurance Inland', N'4111', N'Seling Expenses (Domestic)', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (19, N'Advertisement For Greeting', N'411104 ', N'411104 - Advertisement For Greeting', N'4111', N'Seling Expenses (Domestic)', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (20, N'Transport And Rent Of WH PVC', N'411106 ', N'411106 - Transport And Rent Of WH PVC', N'4111', N'Seling Expenses (Domestic)', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (21, N'Other Selling Exp(Domestic)', N'411199 ', N'411199 - Other Selling Exp(Domestic)', N'4111', N'Seling Expenses (Domestic)', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (22, N'Repairing and Sparepart of Truck', N'411201 ', N'411201 - Repairing and Sparepart of Truck', N'4112', N'Truck  Statomer Expense', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (23, N'License ( STNK) of Truck', N'411202 ', N'411202 - License ( STNK) of Truck', N'4112', N'Truck  Statomer Expense', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (24, N'Insurance of Truck', N'411203 ', N'411203 - Insurance of Truck', N'4112', N'Truck  Statomer Expense', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (25, N'Other Exp of Truck', N'411299 ', N'411299 - Other Exp of Truck', N'4112', N'Truck  Statomer Expense', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (26, N'Selling Export  Commission', N'411301 ', N'411301 - Selling Export  Commission', N'4113', N'Seling Expense (Export)', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (27, N'Ocean Freight', N'411302 ', N'411302 - Ocean Freight', N'4113', N'Seling Expense (Export)', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (28, N'Trucking,Forwarding of Export', N'411303 ', N'411303 - Trucking,Forwarding of Export', N'4113', N'Seling Expense (Export)', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (29, N'Insurance Marine Cargo-Export', N'411304 ', N'411304 - Insurance Marine Cargo-Export', N'4113', N'Seling Expense (Export)', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (30, N'Other Selling Export', N'411399 ', N'411399 - Other Selling Export', N'4113', N'Seling Expense (Export)', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (31, N'Trucking.Expense For Pvc Import', N'411401 ', N'411401 - Trucking.Expense For Pvc Import', N'4114', N'Seling Expense - PVC Import', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (32, N'Handling And Clearance And Trucking To Wh Of Pvc Import', N'411402 ', N'411402 - Handling And Clearance And Trucking To Wh Of Pvc Import', N'4114', N'Seling Expense - PVC Import', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (33, N'Trucking Expense For Pvc Local', N'411501 ', N'411501 - Trucking Expense For Pvc Local', N'4115', N'Seling Expense - PVC Local', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (34, N'Other Selling Exp For Pvc Local', N'411599 ', N'411599 - Other Selling Exp For Pvc Local', N'4115', N'Seling Expense - PVC Local', NULL, 1, NULL, N'Selling Expense')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (35, N'Salary (Gp+Jbt+Gol+T.Kml)', N'421101 ', N'421101 - Salary (Gp+Jbt+Gol+T.Kml)', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (36, N'BPJS- Jht & Pension', N'421102 ', N'421102 - BPJS- Jht & Pension', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (37, N'Overtime', N'421103 ', N'421103 - Overtime', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (38, N'Transport Allowance', N'421104 ', N'421104 - Transport Allowance', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (39, N'Meal Allowance', N'421105 ', N'421105 - Meal Allowance', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (40, N'Attendance', N'421106 ', N'421106 - Attendance', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (41, N'Housing & Family Allowance', N'421107 ', N'421107 - Housing & Family Allowance', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (42, N'Bonus', N'421108 ', N'421108 - Bonus', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (43, N'Tunjangan Hari Raya (THR)', N'421109 ', N'421109 - Tunjangan Hari Raya (THR)', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (44, N'Pph 21 Salary Expenses', N'421110 ', N'421110 - Pph 21 Salary Expenses', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (45, N'Contract Employee', N'421111 ', N'421111 - Contract Employee', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (46, N'Pension Charges', N'421112 ', N'421112 - Pension Charges', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (47, N'Pph Pasal 21 Dtp ( Tax Incentive)', N'421113 ', N'421113 - Pph Pasal 21 Dtp ( Tax Incentive)', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (48, N'Other Salary Exp', N'421199 ', N'421199 - Other Salary Exp', N'4211', N'Salary Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (49, N'DPLK BNI', N'421201 ', N'421201 - DPLK BNI', N'4212', N'DPLK', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (50, N'Medical Expenses', N'421301 ', N'421301 - Medical Expenses', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (51, N'Spectacles Reimbursement', N'421302 ', N'421302 - Spectacles Reimbursement', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (52, N'Hospitalize', N'421303 ', N'421303 - Hospitalize', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (53, N'BPJS JKM & JKK', N'421304 ', N'421304 - BPJS JKM & JKK', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (54, N'Snack', N'421305 ', N'421305 - Snack', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (55, N'Medical Check Up', N'421306 ', N'421306 - Medical Check Up', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (56, N'Recreation', N'421307 ', N'421307 - Recreation', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (57, N'Lunch', N'421308 ', N'421308 - Lunch', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (58, N'Statomer Anniversary & Other Party', N'421309 ', N'421309 - Statomer Anniversary & Other Party', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (59, N'Gift( Welding & Birth Of Baby)', N'421310 ', N'421310 - Gift( Welding & Birth Of Baby)', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (60, N'Donation (Death Of Family Recognazed)', N'421311 ', N'421311 - Donation (Death Of Family Recognazed)', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (61, N'Sympathetic & Other Gift', N'421312 ', N'421312 - Sympathetic & Other Gift', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (62, N'Long Service Employee', N'421313 ', N'421313 - Long Service Employee', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (63, N'E D U C A T I O N', N'421314 ', N'421314 - E D U C A T I O N', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (64, N'BPJS Kesehatan', N'421315 ', N'421315 - BPJS Kesehatan', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (65, N'Covid-19 Expense', N'421316 ', N'421316 - Covid-19 Expense', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (66, N'Welfare Expenses Other', N'421399 ', N'421399 - Welfare Expenses Other', N'4213', N'Wellfare Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (67, N'Stationary', N'421401 ', N'421401 - Stationary', N'4214', N'Office Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (68, N'Uniform', N'421402 ', N'421402 - Uniform', N'4214', N'Office Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (69, N'Mailing Posted & Courier Servi', N'421403 ', N'421403 - Mailing Posted & Courier Servi', N'4214', N'Office Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (70, N'Printing   Office', N'421404 ', N'421404 - Printing   Office', N'4214', N'Office Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (71, N'Maitenance Office(Equipment)', N'421405 ', N'421405 - Maitenance Office(Equipment)', N'4214', N'Office Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (72, N'IT Expense', N'421406 ', N'421406 - IT Expense', N'4214', N'Office Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (73, N'Photo Copy(Art.23)', N'421407 ', N'421407 - Photo Copy(Art.23)', N'4214', N'Office Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (74, N'Out Sourcing', N'421408 ', N'421408 - Out Sourcing', N'4214', N'Office Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (75, N'Electricity Office & Overtime(Art.4(1))', N'421409 ', N'421409 - Electricity Office & Overtime(Art.4(1))', N'4214', N'Office Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (76, N'Book, Magazine, Newspaper', N'421410 ', N'421410 - Book, Magazine, Newspaper', N'4214', N'Office Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (77, N'Training', N'421411 ', N'421411 - Training', N'4214', N'Office Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (78, N'General Accecories Expenses', N'421412 ', N'421412 - General Accecories Expenses', N'4214', N'Office Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (79, N'Others Office Expenses', N'421499 ', N'421499 - Others Office Expenses', N'4214', N'Office Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (80, N'Nominative List', N'421501 ', N'421501 - Nominative List', N'4215', N'Entertaintment Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (81, N'Anual Fee', N'421502 ', N'421502 - Anual Fee', N'4215', N'Entertaintment Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (82, N'Charitable', N'421503 ', N'421503 - Charitable', N'4215', N'Entertaintment Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (83, N'Other Entertainment Exp.', N'421599 ', N'421599 - Other Entertainment Exp.', N'4215', N'Entertaintment Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (84, N'Post Employment Benefit', N'421601 ', N'421601 - Post Employment Benefit', N'4216', N'Post Employment Benefit', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (85, N'Telephone Office & Faximile', N'421701 ', N'421701 - Telephone Office & Faximile', N'4217', N'Communication Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (86, N'Phone Cellular Card', N'421702 ', N'421702 - Phone Cellular Card', N'4217', N'Communication Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (87, N'Communication By Internet', N'421703 ', N'421703 - Communication By Internet', N'4217', N'Communication Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (88, N'Others Comunication Exp.', N'421709 ', N'421709 - Others Comunication Exp.', N'4217', N'Communication Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (89, N'Gasoline', N'421801 ', N'421801 - Gasoline', N'4218', N'Vehicle Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (90, N'Parking', N'421802 ', N'421802 - Parking', N'4218', N'Vehicle Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (91, N'Toll Fee', N'421803 ', N'421803 - Toll Fee', N'4218', N'Vehicle Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (92, N'Repairing - Sparepart of Cars', N'421804 ', N'421804 - Repairing - Sparepart of Cars', N'4218', N'Vehicle Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (93, N'Other Acessories of Cars', N'421805 ', N'421805 - Other Acessories of Cars', N'4218', N'Vehicle Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (94, N'Insurance', N'421806 ', N'421806 - Insurance', N'4218', N'Vehicle Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (95, N'Vehicles Tax (Stnk)', N'421807 ', N'421807 - Vehicles Tax (Stnk)', N'4218', N'Vehicle Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (96, N'Inspection Fee (Kir)', N'421808 ', N'421808 - Inspection Fee (Kir)', N'4218', N'Vehicle Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (97, N'Cars Rental & Leasing', N'421809 ', N'421809 - Cars Rental & Leasing', N'4218', N'Vehicle Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (98, N'Other Vehicles Exp', N'421899 ', N'421899 - Other Vehicles Exp', N'4218', N'Vehicle Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (99, N'Travelling Allowance', N'421901 ', N'421901 - Travelling Allowance', N'4219', N'Travelling Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (100, N'Hotel And Accomodation', N'421902 ', N'421902 - Hotel And Accomodation', N'4219', N'Travelling Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (101, N'Air Ticket', N'421903 ', N'421903 - Air Ticket', N'4219', N'Travelling Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (102, N'Others Travelling Exp.', N'421999 ', N'421999 - Others Travelling Exp.', N'4219', N'Travelling Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (103, N'Factory General  Supplies', N'422001 ', N'422001 - Factory General  Supplies', N'4220', N'Factory Supplies', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (104, N'Others Factory Supplies', N'422099 ', N'422099 - Others Factory Supplies', N'4220', N'Factory Supplies', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (105, N'Repairing Exp By Work Order(Art.23)', N'422101 ', N'422101 - Repairing Exp By Work Order(Art.23)', N'4221', N'Repairing Exp (Work Order)', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (106, N'Repairing Exp By Work Order(Material)', N'422102 ', N'422102 - Repairing Exp By Work Order(Material)', N'4221', N'Repairing Exp (Work Order)', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (107, N'Repairing Exp-Civil (No Wo) - (Art23)', N'422103 ', N'422103 - Repairing Exp-Civil (No Wo) - (Art23)', N'4221', N'Repairing Exp (Work Order)', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (108, N'Repairing Expense Other', N'422109 ', N'422109 - Repairing Expense Other', N'4221', N'Repairing Exp (Work Order)', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (109, N'Sparepart-Machinery', N'422201 ', N'422201 - Sparepart-Machinery', N'4222', N'Repairing Exp (Spare-Part)', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (110, N'Sparepart-Electricity', N'422202 ', N'422202 - Sparepart-Electricity', N'4222', N'Repairing Exp (Spare-Part)', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (111, N'Sparepart-Instrument', N'422203 ', N'422203 - Sparepart-Instrument', N'4222', N'Repairing Exp (Spare-Part)', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (112, N'Sparepart-Civil', N'422204 ', N'422204 - Sparepart-Civil', N'4222', N'Repairing Exp (Spare-Part)', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (113, N'Sparepart-Inspection', N'422205 ', N'422205 - Sparepart-Inspection', N'4222', N'Repairing Exp (Spare-Part)', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (114, N'General Sparepart Expense', N'422209 ', N'422209 - General Sparepart Expense', N'4222', N'Repairing Exp (Spare-Part)', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (115, N'Factory Insurance', N'422301 ', N'422301 - Factory Insurance', N'4223', N'Insurance Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (116, N'Health Insurance', N'422302 ', N'422302 - Health Insurance', N'4223', N'Insurance Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (117, N'Office Insurance', N'422303 ', N'422303 - Office Insurance', N'4223', N'Insurance Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (118, N'Employee Insurance', N'422304 ', N'422304 - Employee Insurance', N'4223', N'Insurance Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (119, N'Ball Tank Rental', N'422401 ', N'422401 - Ball Tank Rental', N'4224', N'Rental Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (120, N'Amort-Japanese Apartment', N'422402 ', N'422402 - Amort-Japanese Apartment', N'4224', N'Rental Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (121, N'Amort-Office Building', N'422403 ', N'422403 - Amort-Office Building', N'4224', N'Rental Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (122, N'Rental Building -Not Amortization', N'422405 ', N'422405 - Rental Building -Not Amortization', N'4224', N'Rental Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (123, N'Rental Japanese- Not Amortization', N'42244 ', N'42244 - Rental Japanese- Not Amortization', N'4224', N'Rental Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (124, N'Depreciation Exp-Buildings', N'422501 ', N'422501 - Depreciation Exp-Buildings', N'4225', N'Depreciation Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (125, N'Depreciation Exp-Office Equipments', N'422502 ', N'422502 - Depreciation Exp-Office Equipments', N'4225', N'Depreciation Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (126, N'Depreciation Exp-Machines & Equipments', N'422503 ', N'422503 - Depreciation Exp-Machines & Equipments', N'4225', N'Depreciation Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (127, N'Depreciation Exp-Vehicles', N'422504 ', N'422504 - Depreciation Exp-Vehicles', N'4225', N'Depreciation Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (128, N'Amortization Exp-Software', N'422506 ', N'422506 - Amortization Exp-Software', N'4225', N'Depreciation Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (129, N'Amortization Exp-H.G.B (Land)', N'422507 ', N'422507 - Amortization Exp-H.G.B (Land)', N'4225', N'Depreciation Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (130, N'Amortization Exp-Certificate', N'422508 ', N'422508 - Amortization Exp-Certificate', N'4225', N'Depreciation Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (131, N'Depreciation Exp- Right Of Use Asset', N'422509 ', N'422509 - Depreciation Exp- Right Of Use Asset', N'4225', N'Depreciation Expenses', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (132, N'Bank Charge Of Remittance', N'422601 ', N'422601 - Bank Charge Of Remittance', N'4226', N'Bank Charges', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (133, N'Bank Chargeof  Incoming', N'422602 ', N'422602 - Bank Chargeof  Incoming', N'4226', N'Bank Charges', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (134, N'Other Bank Charge', N'422609 ', N'422609 - Other Bank Charge', N'4226', N'Bank Charges', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (135, N'Audit Fee (Art.23)', N'422701 ', N'422701 - Audit Fee (Art.23)', N'4227', N'Professional Fee', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (136, N'Law & Other Fee ( Art.23)', N'422702 ', N'422702 - Law & Other Fee ( Art.23)', N'4227', N'Professional Fee', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (137, N'Matter Non Tax Base', N'422703 ', N'422703 - Matter Non Tax Base', N'4227', N'Professional Fee', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (138, N'Technical Assistant Fee', N'422704 ', N'422704 - Technical Assistant Fee', N'4227', N'Professional Fee', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (139, N'Mess Expense', N'423001 ', N'423001 - Mess Expense', N'4230', N'Misc. Expense', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (140, N'Local Employee Charge', N'423002 ', N'423002 - Local Employee Charge', N'4230', N'Misc. Expense', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (141, N'Government Appli. Charges', N'423003 ', N'423003 - Government Appli. Charges', N'4230', N'Misc. Expense', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (142, N'Pajak Bumi & Bangunan/PBB', N'423004 ', N'423004 - Pajak Bumi & Bangunan/PBB', N'4230', N'Misc. Expense', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (143, N'Foreign Expatriate Charge', N'423005 ', N'423005 - Foreign Expatriate Charge', N'4230', N'Misc. Expense', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (144, N'Conference Fee', N'423006 ', N'423006 - Conference Fee', N'4230', N'Misc. Expense', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (145, N'Environment Fee', N'423007 ', N'423007 - Environment Fee', N'4230', N'Misc. Expense', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (146, N'Expatriate School Charge', N'423008 ', N'423008 - Expatriate School Charge', N'4230', N'Misc. Expense', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (147, N'Labour Supply-Merak', N'423009 ', N'423009 - Labour Supply-Merak', N'4230', N'Misc. Expense', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (148, N'Others Miscellaneous Expenses', N'423010 ', N'423010 - Others Miscellaneous Expenses', N'4230', N'Misc. Expense', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (149, N'Corporate Social Responsibility (CSR)', N'423011 ', N'423011 - Corporate Social Responsibility (CSR)', N'4230', N'Misc. Expense', NULL, 1, NULL, N'Administration Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (150, N'Interest Of Lease Obligation FA', N'431001 ', N'431001 - Interest Of Lease Obligation FA', N'4310', N'Intrest of Lease Obligation', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (151, N'Interest of bank Loan', N'431101 ', N'431101 - Interest of bank Loan', N'4311', N'Intrest Bank Loan', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (152, N'Interest Exp-Others', N'431109 ', N'431109 - Interest Exp-Others', N'4311', N'Intrest Bank Loan', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (153, N'Exchange Rate Gain/(Loss)-Cash & Bank', N'431201 ', N'431201 - Exchange Rate Gain/(Loss)-Cash & Bank', N'4312', N'Exchange Loss/Gain', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (154, N'Exchange Rate Gain/(Loss)-ACC Receivable', N'431202 ', N'431202 - Exchange Rate Gain/(Loss)-ACC Receivable', N'4312', N'Exchange Loss/Gain', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (155, N'Exchange Rate Gain/(Loss)-Acc Payable', N'431203 ', N'431203 - Exchange Rate Gain/(Loss)-Acc Payable', N'4312', N'Exchange Loss/Gain', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (156, N'Exchange Rate Gain/(Loss)-Tax', N'431204 ', N'431204 - Exchange Rate Gain/(Loss)-Tax', N'4312', N'Exchange Loss/Gain', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (157, N'Exchange Rate Gain/(Loss)-Others', N'431205 ', N'431205 - Exchange Rate Gain/(Loss)-Others', N'4312', N'Exchange Loss/Gain', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (158, N'Exchange Rate Realized Gain/(Loss)-ACC Receivable', N'431206 ', N'431206 - Exchange Rate Realized Gain/(Loss)-ACC Receivable', N'4312', N'Exchange Loss/Gain', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (159, N'Exchange Rate Realized Gain/(Loss)-ACC Payable', N'431207 ', N'431207 - Exchange Rate Realized Gain/(Loss)-ACC Payable', N'4312', N'Exchange Loss/Gain', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (160, N'Exchange Rate Realized Gain/(Loss)-Cash & Bank', N'431208 ', N'431208 - Exchange Rate Realized Gain/(Loss)-Cash & Bank', N'4312', N'Exchange Loss/Gain', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (161, N'Exchange Rate Realized Gain/(Loss)-Others', N'431209 ', N'431209 - Exchange Rate Realized Gain/(Loss)-Others', N'4312', N'Exchange Loss/Gain', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (162, N'Tax Finalty & Other', N'431401 ', N'431401 - Tax Finalty & Other', N'4314', N'NOE Other', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (163, N'Lost Of Inventories Or Damaged', N'431402 ', N'431402 - Lost Of Inventories Or Damaged', N'4314', N'NOE Other', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (164, N'Damaged Pvc-Become Off Grade', N'431403 ', N'431403 - Damaged Pvc-Become Off Grade', N'4314', N'NOE Other', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (165, N'Service and facility charges', N'431404 ', N'431404 - Service and facility charges', N'4314', N'NOE Other', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (166, N'Scrapping Asset', N'431405 ', N'431405 - Scrapping Asset', N'4314', N'NOE Other', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (167, N'Rounding', N'431406 ', N'431406 - Rounding', N'4314', N'NOE Other', NULL, 1, NULL, N'Non Operating Expenses')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (168, N'Current Income Tax', N'441101 ', N'441101 - Current Income Tax', N'4411', N'Provision For Deff. Income Tax', NULL, 1, NULL, N'Income Tax')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (169, N'Deffered Income Tax', N'441102 ', N'441102 - Deffered Income Tax', N'4411', N'Provision For Deff. Income Tax', NULL, 1, NULL, N'Income Tax')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (170, N'Oci-Actuarial Gain/(Loss)', N'441201 ', N'441201 - Oci-Actuarial Gain/(Loss)', N'4412', N'Comprehensive Income for The Year', NULL, 1, NULL, N'Comprehensive Income for the Year')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (171, N'Cost Of Goods Sold (Manufacturing)', N'451101 ', N'451101 - Cost Of Goods Sold (Manufacturing)', N'4511', N'Cost Of Goods Sold', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (172, N'Cost Of Goods Sold (Trading)', N'451102 ', N'451102 - Cost Of Goods Sold (Trading)', N'4511', N'Cost Of Goods Sold', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (173, N'Cogs-From Sales Return', N'451103 ', N'451103 - Cogs-From Sales Return', N'4511', N'Cost Of Goods Sold', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (174, N'Cogs-From Difference Standard Quantity and Actual', N'451104 ', N'451104 - Cogs-From Difference Standard Quantity and Actual', N'4511', N'Cost Of Goods Sold', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (175, N'Standard Cost FOH', N'451105 ', N'451105 - Standard Cost FOH', N'4511', N'Cost Of Goods Sold', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (176, N'Difference Landed Cost', N'451106 ', N'451106 - Difference Landed Cost', N'4511', N'Cost Of Goods Sold', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (177, N'Price Adjustment', N'451107 ', N'451107 - Price Adjustment', N'4511', N'Cost Of Goods Sold', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (178, N'Cogs-From Audit Adjustment', N'451108 ', N'451108 - Cogs-From Audit Adjustment', N'4511', N'Cost Of Goods Sold', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (179, N'Corr COGS Purchase Price Adjustment', N'451109 ', N'451109 - Corr COGS Purchase Price Adjustment', N'4511', N'Cost Of Goods Sold', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (180, N'Cogs From Difference Standard Cost and Actual FOH', N'451110 ', N'451110 - Cogs From Difference Standard Cost and Actual FOH', N'4511', N'Cost Of Goods Sold', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (181, N'Actual Cost FOH', N'451150', N'451150 - Actual Cost FOH', N'4511', N'Cost Of Goods Sold', N'LOCAL G/L MERAK COST', 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (182, N'Cogs From Adj Calculation SAP 2024', N'451198 ', N'451198 - Cogs From Adj Calculation SAP 2024', N'4511', N'Cost Of Goods Sold', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (183, N'Cogs From Adj Calculation SAP 2023', N'451199 ', N'451199 - Cogs From Adj Calculation SAP 2023', N'4511', N'Cost Of Goods Sold', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (184, N'Raw Material Consumption', N'451201 ', N'451201 - Raw Material Consumption', N'4511', N'Cost Of Goods Sold', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
INSERT [dbo].[tbPNLCoaMaster] ([ID], [GLText], [GLCode], [FormatedGLAcc], [MajorGroupCode], [MajorGroupName], [Note], [FgActive], [CreationDateTime], [SummaryCategory]) VALUES (185, N'Fixed Cost', N'451301 ', N'451301 - Fixed Cost', N'4513', N'Fixed Cost', NULL, 1, NULL, N'Cost Of Goods Sold')
GO
SET IDENTITY_INSERT [dbo].[tbPNLCoaMaster] OFF
GO
SET IDENTITY_INSERT [dbo].[tbProductGroupMaster] ON 
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (1, N'PR-1000', N'PR-1000', N'PVC PR-1000', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (2, N'PR-1000-JMB', N'PR-1000', N'PVC PR-1000', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (3, N'PR-1000-WRP', N'PR-1000', N'PVC PR-1000', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (4, N'PR-1000R', N'PR-1000', N'PVC PR-1000R', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (5, N'PR-1000S', N'PR-1000S', N'PVC PR-1000S', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (6, N'PR-1000S-JMB', N'PR-1000S', N'PVC PR-1000', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (7, N'PR-1000S-WRP', N'PR-1000S', N'PVC PR-1000S', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (8, N'PR-1300', N'PR-1300', N'PVC PR-1300', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (9, N'PR-700', N'PR-700', N'PVC PR-700', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (10, N'S57-JMB', N'STM-57', N'PVC RESIN STM-57', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (11, N'S57-OOS', N'STM-57', N'PVC RESIN STM-57 Off Spec', N'Local', N'STM Resin Off Spec', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (12, N'S57-WRP', N'STM-57', N'PVC RESIN STM-57', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (13, N'S57-WVN', N'STM-57', N'PVC RESIN STM-57', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (14, N'S65-OOS', N'STM-65', N'PVC RESIN STM-65 Off Spec', N'Local', N'STM Resin Off Spec', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (15, N'S65G-JMB', N'STM-65', N'PVC RESIN STM-65', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (16, N'S65G-OOS', N'STM-65', N'PVC RESIN STM-65 Off Spec', N'Local', N'STM Resin Off Spec', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (17, N'S65G-WRP', N'STM-65', N'PVC RESIN STM-65', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (18, N'S65G-WVN', N'STM-65', N'PVC RESIN STM-65', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (19, N'S65P-JMB', N'STM-65', N'PVC RESIN STM-65', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (20, N'S65P-OOS', N'STM-65', N'PVC RESIN STM-65 Off Spec', N'Local', N'STM Resin Off Spec', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (21, N'S65P-WRP', N'STM-65', N'PVC RESIN STM-65', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (22, N'S65P-WVN', N'STM-65', N'PVC RESIN STM-65', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (23, N'S65S-JMB', N'STM-65S', N'PVC RESIN STM-65 S', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (24, N'S65S-OOS', N'STM-65S', N'PVC RESIN STM-65 S Off Spec', N'Local', N'STM Resin Off Spec', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (25, N'S65S-WRP', N'STM-65S', N'PVC RESIN STM-65 S', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (26, N'S65S-WVN', N'STM-65S', N'PVC RESIN STM-65 S', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (27, N'S70-JMB', N'STM-70', N'PVC RESIN STM-70', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (28, N'S70-OOS', N'STM-70', N'PVC RESIN STM-70 Off Spec', N'Local', N'STM Resin Off Spec', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (29, N'S70-WRP', N'STM-70', N'PVC RESIN STM-70', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (30, N'S70-WVN', N'STM-70', N'PVC RESIN STM-70', N'Local', N'STM Resin', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (31, N'SP-660', N'SP-660', N'PVC SP-660', N'Trading', N'Non STM Resin - Trading', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (32, N'TH-1000', N'TH-1000', N'PVC TH-1000', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (33, N'TH-1000R', N'TH-1000', N'PVC TH-1000R', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (34, N'TH-1000S', N'TH-1000S', N'PVC TH-1000S', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (35, N'TH-1300', N'TH-1300', N'PVC TH-1300', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (36, N'TH-800', N'TH-800', N'PVC TH-800', N'Import', N'Non STM Resin - Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [Group], [fgActive]) VALUES (37, N'S57-JMB-EX', N'STM-57', N'PVC RESIN STM-57', N'Export', N'Export', N'y')
GO
SET IDENTITY_INSERT [dbo].[tbProductGroupMaster] OFF
GO
SET IDENTITY_INSERT [dbo].[tbRawMaterialMaster] ON 
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (1, N'SE-0045', N'Semen Gresik', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (2, N'SE-1009-24', N'Semen Tiga Roda', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (3, N'W-AG1-29', N'TARTARIC  ACID (TTA)', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (4, N'W-AG7-27', N'AMMONIUM HYDROKSIDA  AQ.25%', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (5, N'W-BGP-57-01', N'WOVEN BAG STM-57', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (6, N'W-BGP-57-03', N'WOVEN BAG STM-65', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (7, N'W-BGP-57-04', N'WOVEN BAG STM-65S', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (8, N'W-BGP-57-05', N'WOVEN BAG STM-70', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (9, N'W-BGP-57-07', N'WOVEN BAG STM-67', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (10, N'W-BGP-57A-01', N'INK BLACK 1240', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (11, N'W-BGP-57A-02', N'ADDITIVE / SOLVENT 1512', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (12, N'W-BGP-57A-03', N'CLEANER', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (13, N'W-CA3-06', N'CATALYST PERBUTYL PV-75 (CAT-3)', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (14, N'W-CA5-05', N'CATALYST PERBUTYL ND-75 (CAT-N)', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (15, N'W-CND-07', N'CATALYST PERCUMYL ND-75 (CAT-C)', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (16, N'W-COAL-09-01', N'COAL', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (17, N'W-COAL-09A', N'SILICA SAND', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (18, N'W-CSF-16', N'BULAB 9566 (PHOSPHATE)', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (19, N'W-DA7-10A', N'POLYVINYL ALCOHOL DA-7', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (20, N'W-DA7-10C', N'PVA JL 25 E', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (21, N'W-DAL-08', N'PVA DA1 LM-10.S2', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (22, N'W-DMN-44A', N'STRONG BASE ANION RESIN', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (23, N'W-DMN-44B', N'STRONG ACID CATION RESIN', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (24, N'W-DOP-37', N'DIOCTHYL PHTHALATE  (DOP)', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (25, N'W-F22-42', N'FREON R-22', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (26, N'W-F22-42-01', N'FREON R-123', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (27, N'W-F22-42-02', N'PROPAN / FREON 134A / R-290', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (28, N'W-GAS-04', N'G A S', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (29, N'W-GRS-49-02', N'MOBILUX GREASE NO.02', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (30, N'W-HCL-14', N'HYDRO CHLORIDE ACID (HCL)', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (31, N'W-INW-64', N'INDUSTRIAL WATER', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (32, N'W-JMB-56-01', N'JUMBO BAG "BIASA"  (LOGO STATOMER)', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (33, N'W-JMB-56-02', N'JUMBO BAG "STRIP HIJAU" (LOGO STATOMER)', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (34, N'W-JMB-56-03', N'JUMBO BAG "STRIP MERAH" (LOGO STATOMER)', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (35, N'W-JMB-56A', N'PE INNER LINER', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (36, N'W-JMB-56B', N'STRAPPING PLASTIC', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (37, N'W-JMB-56C', N'CLAMP STRAPPING', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (38, N'W-JMB-56D', N'ROPE PLASTIK/BRAIDET ROPE/POLYSTER ROPE', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (39, N'W-KRF-08', N'SOLAR', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (40, N'W-KUR-26', N'BULAB 8301 / NALCO D-4242', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (41, N'W-KUR-27', N'KURILEX L107 / L 111 HN', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (42, N'W-KUR-27-01', N'POLYCRIN A 511', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (43, N'W-LBG-48-01', N'MEDITRAN OIL  SAE-40', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (44, N'W-LBG-48-03', N'MESRAN SAE-10W', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (45, N'W-LBG-48-04', N'TURBOLUBE OIL T-32', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (46, N'W-LBG-48-05', N'TURBOLUBE OIL T-68', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (47, N'W-LBG-48-12', N'MESRAN SUPER OIL  SAE-20W-50', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (48, N'W-LBG-48-13', N'RORED OIL HDA  SAE-90', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (49, N'W-LBG-48-14', N'RORED OIL HDA  SAE-140', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (50, N'W-LBG-48-17', N'SHELL TELLUS OIL C - 150', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (51, N'W-LBG-48-18', N'TURALIC OIL  C-220', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (52, N'W-LBG-48-20', N'COMPEN OIL  68 / 46', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (53, N'W-LBG-48-22', N'CORENA OIL  P-150', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (54, N'W-MEA-20', N'METHANOL', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (55, N'W-MGB-47', N'MEDRIPAL 412', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (56, N'W-NAOH-15', N'SODIUM HYDROKSIDE (NAOH)', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (57, N'W-NIT-01', N'NITROGEN N2', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (58, N'W-NLD-25', N'BULAB 6057', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (59, N'W-NPC-68', N'AC CHEM 305 / BULAB 7034', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (60, N'W-NPC-68-01', N'NAOCL', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (61, N'W-NXL-60-02', N'EVICAS 90 H (ANTI FOULING)', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (62, N'W-NXP-24', N'AC CHEM 304 / BULAB 9181', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (63, N'W-OXN-22A', N'OXYNON H-104/RASCHEM RB-369/BULAB 9622', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (64, N'W-OXN-22B', N'OXYNON M-201/RASCHEM RB-302/BULAB 9708', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (65, N'W-PFE-66-02', N'PALLET FOR JUMBO BAG', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (66, N'W-PFE-66-08', N'PALLET WRAPPING', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (67, N'W-PLN-02', N'P L N', N'Raw Material Utilities', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (68, N'W-SB15-39', N'Q-1300', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (69, N'W-SB16-32', N'HYDROQUINONE', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (70, N'W-SB23-62', N'IRGANOX 245 / SONGNOX 2450PW (GAMMA)', N'Sub Raw Material', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (71, N'W-STF-67', N'STRECH FILM', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (72, N'W-VCM-001', N'VINYL CHLORIDE MONOMER', N'Raw Material Main', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (73, N'W-VYR-59-01', N'VINYL YARN RED (ROLL BESAR)', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (74, N'W-VYR-59-02', N'VINYL YARN RED (ROLL KECIL)', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (75, N'W-VYW-58', N'VINYL YARN WHITE (NEOLIN)', N'Raw Material Packaging', N'y')
GO
INSERT [dbo].[tbRawMaterialMaster] ([ID], [MaterialID], [Description], [ProductCategory], [fgActive]) VALUES (76, N'W-ZA3-53', N'ZEOLUMN A-3 CGS-IV', N'Sub Raw Material', N'y')
GO
SET IDENTITY_INSERT [dbo].[tbRawMaterialMaster] OFF
GO
