USE [Report.Data]
GO
/****** Object:  Table [dbo].[tbProductGroupMaster]    Script Date: 10/29/2024 3:48:51 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[tbProductGroupMaster](
	[ID] [int] NOT NULL,
	[MaterialID] [varchar](32) NULL,
	[MaterialGroup] [varchar](32) NULL,
	[MaterialDesc] [varchar](64) NULL,
	[ProductCat] [varchar](32) NULL,
	[fgActive] [varchar](1) NULL
) ON [PRIMARY]
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (1, N'PR-1000', N'PR-1000', N'PVC PR-1000', N'Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (2, N'PR-1000-JMB', N'PR-1000', N'PVC PR-1000', N'Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (3, N'PR-1000-WRP', N'PR-1000', N'PVC PR-1000', N'Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (4, N'PR-1000R', N'PR-1000', N'PVC PR-1000R', N'Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (5, N'PR-1000S', N'PR-1000S', N'PVC PR-1000S', N'Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (6, N'PR-1000S-JMB', N'PR-1000S', N'PVC PR-1000', N'Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (7, N'PR-1000S-WRP', N'PR-1000S', N'PVC PR-1000S', N'Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (8, N'PR-1300', N'PR-1300', N'PVC PR-1300', N'Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (9, N'PR-700', N'PR-700', N'PVC PR-700', N'Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (10, N'S57-JMB', N'STM-57', N'PVC RESIN STM-57', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (11, N'S57-OOS', N'STM-57', N'PVC RESIN STM-57 Off Spec', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (12, N'S57-WRP', N'STM-57', N'PVC RESIN STM-57', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (13, N'S57-WVN', N'STM-57', N'PVC RESIN STM-57', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (14, N'S65-OOS', N'STM-65', N'PVC RESIN STM-65 Off Spec', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (15, N'S65G-JMB', N'STM-65', N'PVC RESIN STM-65', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (16, N'S65G-OOS', N'STM-65', N'PVC RESIN STM-65 Off Spec', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (17, N'S65G-WRP', N'STM-65', N'PVC RESIN STM-65', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (18, N'S65G-WVN', N'STM-65', N'PVC RESIN STM-65', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (19, N'S65P-JMB', N'STM-65', N'PVC RESIN STM-65', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (20, N'S65P-OOS', N'STM-65', N'PVC RESIN STM-65 Off Spec', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (21, N'S65P-WRP', N'STM-65', N'PVC RESIN STM-65', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (22, N'S65P-WVN', N'STM-65', N'PVC RESIN STM-65', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (23, N'S65S-JMB', N'STM-65S', N'PVC RESIN STM-65 S', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (24, N'S65S-OOS', N'STM-65S', N'PVC RESIN STM-65 S Off Spec', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (25, N'S65S-WRP', N'STM-65S', N'PVC RESIN STM-65 S', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (26, N'S65S-WVN', N'STM-65S', N'PVC RESIN STM-65 S', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (27, N'S70-JMB', N'STM-70', N'PVC RESIN STM-70', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (28, N'S70-OOS', N'STM-70', N'PVC RESIN STM-70 Off Spec', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (29, N'S70-WRP', N'STM-70', N'PVC RESIN STM-70', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (30, N'S70-WVN', N'STM-70', N'PVC RESIN STM-70', N'Local', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (31, N'SP-660', N'SP-660', N'PVC SP-660', N'Trading', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (32, N'TH-1000', N'TH-1000', N'PVC TH-1000', N'Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (33, N'TH-1000R', N'TH-1000', N'PVC TH-1000R', N'Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (34, N'TH-1000S', N'TH-1000S', N'PVC TH-1000S', N'Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (35, N'TH-1300', N'TH-1300', N'PVC TH-1300', N'Import', N'y')
GO
INSERT [dbo].[tbProductGroupMaster] ([ID], [MaterialID], [MaterialGroup], [MaterialDesc], [ProductCat], [fgActive]) VALUES (36, N'TH-800', N'TH-800', N'PVC TH-800', N'Import', N'y')
GO
