USE [TrainingManagement2]
GO
/****** Object:  User [bindhya]    Script Date: 29-Jul-25 4:46:47 PM ******/
CREATE USER [bindhya] WITHOUT LOGIN WITH DEFAULT_SCHEMA=[dbo]
GO
/****** Object:  Table [dbo].[BatchDetails]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BatchDetails](
	[BatchDetailId] [int] IDENTITY(1,1) NOT NULL,
	[BatchId] [int] NULL,
	[Date] [date] NULL,
	[HoursTaken] [float] NULL,
	[TopicsTaken] [text] NULL,
	[Remarks] [text] NULL,
PRIMARY KEY CLUSTERED 
(
	[BatchDetailId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Batches]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Batches](
	[BatchId] [int] IDENTITY(1,1) NOT NULL,
	[BatchName] [varchar](40) NULL,
	[StartDate] [date] NULL,
	[TentativeEndDate] [date] NULL,
	[EndDate] [date] NULL,
	[Fees] [float] NULL,
	[FeesPaid] [float] NULL,
	[Duration] [float] NULL,
	[HoursTaken] [float] NULL,
	[Status] [varchar](200) NULL,
	[Details] [text] NULL,
	[Remarks] [text] NULL,
	[BatchImageUrl] [varchar](300) NULL,
 CONSTRAINT [PK__Batches__5D55CE588452714E] PRIMARY KEY CLUSTERED 
(
	[BatchId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Cart]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Cart](
	[CartId] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NULL,
	[Quantity] [int] NULL,
	[Amount] [decimal](10, 2) NULL,
	[TotalPrice] [decimal](10, 2) NULL,
	[CreatedDate] [datetime] NULL,
	[BatchId] [int] NULL,
 CONSTRAINT [PK_Cart] PRIMARY KEY CLUSTERED 
(
	[CartId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Colleges]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Colleges](
	[CollegeId] [int] IDENTITY(1,1) NOT NULL,
	[CollegeName] [varchar](100) NULL,
	[Location] [varchar](100) NULL,
	[Remarks] [text] NULL,
PRIMARY KEY CLUSTERED 
(
	[CollegeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Evaluations]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Evaluations](
	[EvaluationId] [int] IDENTITY(1,1) NOT NULL,
	[BatchId] [int] NULL,
	[EvaluationName] [varchar](50) NULL,
	[Date] [date] NULL,
	[Topic] [varchar](50) NULL,
	[Question] [text] NULL,
	[Description] [text] NULL,
PRIMARY KEY CLUSTERED 
(
	[EvaluationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Faculties]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Faculties](
	[FacultyId] [int] IDENTITY(1,1) NOT NULL,
	[FacultyName] [varchar](40) NULL,
	[Remarks] [text] NULL,
	[Discontinue] [char](1) NULL,
 CONSTRAINT [PK__Facultie__306F630EFF9EE777] PRIMARY KEY CLUSTERED 
(
	[FacultyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FacultiesSubjects]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FacultiesSubjects](
	[FacultySubjectId] [int] IDENTITY(1,1) NOT NULL,
	[FacultyId] [int] NULL,
	[SubjectId] [int] NULL,
	[Remarks] [text] NULL,
	[Discontinue] [char](1) NULL,
PRIMARY KEY CLUSTERED 
(
	[FacultySubjectId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FeesDetails]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FeesDetails](
	[FeesId] [int] IDENTITY(1,1) NOT NULL,
	[BatchId] [int] NULL,
	[Date] [date] NULL,
	[Amount] [float] NULL,
	[Remarks] [text] NULL,
PRIMARY KEY CLUSTERED 
(
	[FeesId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Order]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Order](
	[OrderId] [int] IDENTITY(1,1) NOT NULL,
	[PaymentMethod] [varchar](50) NULL,
	[SessionId] [varchar](600) NULL,
	[PaymentIntentId] [varchar](450) NULL,
	[UserId] [int] NULL,
	[TotalAmount] [decimal](15, 0) NULL,
	[OrderStatus] [int] NULL,
	[IsDeleted] [int] NULL,
	[CreatedDate] [datetime] NULL,
	[CustomerEmail] [varchar](50) NULL,
 CONSTRAINT [PK_Order] PRIMARY KEY CLUSTERED 
(
	[OrderId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderDetails]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderDetails](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NULL,
	[BatchId] [int] NULL,
	[Quantity] [int] NULL,
	[UnitPrice] [decimal](15, 2) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[OrderStatus]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderStatus](
	[OrderStatusId] [int] IDENTITY(1,1) NOT NULL,
	[OrderStatus] [varchar](50) NULL,
 CONSTRAINT [PK_OrderStatus] PRIMARY KEY CLUSTERED 
(
	[OrderStatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PointDetails]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PointDetails](
	[PointDetailsId] [int] IDENTITY(1,1) NOT NULL,
	[TraineeId] [int] NULL,
	[Date] [date] NULL,
	[Points] [int] NULL,
	[Remarks] [varchar](100) NULL,
 CONSTRAINT [PK_PointDetails] PRIMARY KEY CLUSTERED 
(
	[PointDetailsId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Subjects]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Subjects](
	[SubjectId] [int] IDENTITY(1,1) NOT NULL,
	[SubjectName] [varchar](40) NULL,
	[Remarks] [text] NULL,
PRIMARY KEY CLUSTERED 
(
	[SubjectId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TestTable]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TestTable](
	[Id] [int] NOT NULL,
	[Name] [varchar](50) NULL,
	[newcol] [nchar](10) NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TraineeAssignments]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TraineeAssignments](
	[AssignmentId] [int] IDENTITY(1,1) NOT NULL,
	[TraineeId] [int] NULL,
	[Asssignment] [varchar](50) NULL,
	[Score] [float] NULL,
	[Remarks] [text] NULL,
	[Status] [varchar](200) NULL,
PRIMARY KEY CLUSTERED 
(
	[AssignmentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TraineeEvaluations]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TraineeEvaluations](
	[TraineeEvaluationId] [int] IDENTITY(1,1) NOT NULL,
	[EvaluationId] [int] NULL,
	[TraineeId] [int] NULL,
	[Score] [float] NULL,
	[Remarks] [text] NULL,
PRIMARY KEY CLUSTERED 
(
	[TraineeEvaluationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TraineeFees]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TraineeFees](
	[TraineeFeesId] [int] NOT NULL,
 CONSTRAINT [PK_TraineeFees] PRIMARY KEY CLUSTERED 
(
	[TraineeFeesId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Trainees]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Trainees](
	[TraineeId] [int] IDENTITY(1,1) NOT NULL,
	[BatchId] [int] NULL,
	[CollegeId] [int] NULL,
	[TraineeName] [varchar](40) NULL,
	[TraineeLocation] [varchar](40) NULL,
	[Email] [varchar](40) NULL,
	[Phone] [varchar](15) NULL,
	[Points] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[TraineeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 29-Jul-25 4:46:47 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserId] [int] IDENTITY(1,1) NOT NULL,
	[UserName] [varchar](40) NOT NULL,
	[Password] [varchar](40) NOT NULL,
	[Role] [varchar](40) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Batches] ON 
GO
INSERT [dbo].[Batches] ([BatchId], [BatchName], [StartDate], [TentativeEndDate], [EndDate], [Fees], [FeesPaid], [Duration], [HoursTaken], [Status], [Details], [Remarks], [BatchImageUrl]) VALUES (1, N'Full Stack .NET Training', CAST(N'2025-01-06' AS Date), CAST(N'2025-01-10' AS Date), CAST(N'2025-01-10' AS Date), 20000, 200, 45, 120, N'Ongoing', N'Includes ASP.NET Core, EF Core, and Angular basics.', N'Students are responsive and progressing well', N'Image1.WEBP')
GO
INSERT [dbo].[Batches] ([BatchId], [BatchName], [StartDate], [TentativeEndDate], [EndDate], [Fees], [FeesPaid], [Duration], [HoursTaken], [Status], [Details], [Remarks], [BatchImageUrl]) VALUES (2, N'Python Data Science Bootcamp', CAST(N'2025-06-10' AS Date), CAST(N'2025-07-20' AS Date), CAST(N'2025-07-18' AS Date), 18000, 18000, 40, 100, N'Completed', N'Covers Python, Pandas, NumPy, and Machine Learning basics.', N'All students successfully completed the course.', N'Image2.WEBP')
GO
INSERT [dbo].[Batches] ([BatchId], [BatchName], [StartDate], [TentativeEndDate], [EndDate], [Fees], [FeesPaid], [Duration], [HoursTaken], [Status], [Details], [Remarks], [BatchImageUrl]) VALUES (3, N'Full Stack Web Development', CAST(N'2025-05-01' AS Date), CAST(N'2025-06-15' AS Date), CAST(N'2025-06-12' AS Date), 25000, 20000, 45, 120, N'Ongoing', N'HTML, CSS, JavaScript, Node.js, React', N'Final project pending.', N'Image3.WEBP')
GO
INSERT [dbo].[Batches] ([BatchId], [BatchName], [StartDate], [TentativeEndDate], [EndDate], [Fees], [FeesPaid], [Duration], [HoursTaken], [Status], [Details], [Remarks], [BatchImageUrl]) VALUES (4, N'Java with Spring Boot', CAST(N'2025-04-10' AS Date), CAST(N'2025-06-01' AS Date), CAST(N'2025-05-30' AS Date), 22000, 22000, 40, 100, N'Completed', N'Java Core, Spring Boot, REST APIs', N'Good performance overall.', N'Image4.WEBP')
GO
INSERT [dbo].[Batches] ([BatchId], [BatchName], [StartDate], [TentativeEndDate], [EndDate], [Fees], [FeesPaid], [Duration], [HoursTaken], [Status], [Details], [Remarks], [BatchImageUrl]) VALUES (5, N'UI/UX Design Basics', CAST(N'2025-06-01' AS Date), CAST(N'2025-07-10' AS Date), NULL, 15000, 10000, 30, 60, N'Ongoing', N'Figma, Adobe XD, Design Principles', N'3 trainees yet to complete modules.', N'Image5.jpg')
GO
INSERT [dbo].[Batches] ([BatchId], [BatchName], [StartDate], [TentativeEndDate], [EndDate], [Fees], [FeesPaid], [Duration], [HoursTaken], [Status], [Details], [Remarks], [BatchImageUrl]) VALUES (6, N'C# .NET Core Training', CAST(N'2025-03-20' AS Date), CAST(N'2025-05-05' AS Date), CAST(N'2025-05-04' AS Date), 20000, 20000, 35, 90, N'Completed', N'C#, Entity Framework, ASP.NET Core', N'Successfully completed on time.', N'Image6.jpg')
GO
INSERT [dbo].[Batches] ([BatchId], [BatchName], [StartDate], [TentativeEndDate], [EndDate], [Fees], [FeesPaid], [Duration], [HoursTaken], [Status], [Details], [Remarks], [BatchImageUrl]) VALUES (7, N'Data Analytics with Power BI', CAST(N'2025-07-01' AS Date), CAST(N'2025-08-10' AS Date), NULL, 18000, 8000, 30, 40, N'Ongoing', N'Excel, Power BI, Data Visualization', N'Midterm test scheduled.', N'Image7.jpg')
GO
SET IDENTITY_INSERT [dbo].[Batches] OFF
GO
SET IDENTITY_INSERT [dbo].[Order] ON 
GO
INSERT [dbo].[Order] ([OrderId], [PaymentMethod], [SessionId], [PaymentIntentId], [UserId], [TotalAmount], [OrderStatus], [IsDeleted], [CreatedDate], [CustomerEmail]) VALUES (2, N'card', N'cs_test_a1y6qm3ja5q7iA0vdFPJc2NfcDYzn67RgqScyH8PmSYFrf456OAN0VPKX1', N'pi_3RpxeY9DaRCeHs9V00xFoI1e', 1, CAST(89000 AS Decimal(15, 0)), 1, NULL, CAST(N'2025-07-28T13:28:21.217' AS DateTime), N'bindhyac@gmail.com')
GO
INSERT [dbo].[Order] ([OrderId], [PaymentMethod], [SessionId], [PaymentIntentId], [UserId], [TotalAmount], [OrderStatus], [IsDeleted], [CreatedDate], [CustomerEmail]) VALUES (3, N'card', N'cs_test_a1MdSQUyPVWTZ9e0XuXhQcGrFYlSn8w7GvCpe2hgC3sHbzVptOBA6ueRQo', N'pi_3RpxjC9DaRCeHs9V09hcGB1n', 1, CAST(89000 AS Decimal(15, 0)), 1, NULL, CAST(N'2025-07-28T13:33:04.367' AS DateTime), N'bindhyac@gmail.com')
GO
INSERT [dbo].[Order] ([OrderId], [PaymentMethod], [SessionId], [PaymentIntentId], [UserId], [TotalAmount], [OrderStatus], [IsDeleted], [CreatedDate], [CustomerEmail]) VALUES (4, N'card', N'cs_test_a138rhFEqXjps8j48Ja4niGIBw1FVgTTbi5ehR4QWOf1xMvhTwtw4owXLD', N'pi_3RpxmK9DaRCeHs9V0yPR6XOm', 1, CAST(18000 AS Decimal(15, 0)), 1, NULL, CAST(N'2025-07-28T13:36:17.827' AS DateTime), N'bindhyac56@gmail.com')
GO
INSERT [dbo].[Order] ([OrderId], [PaymentMethod], [SessionId], [PaymentIntentId], [UserId], [TotalAmount], [OrderStatus], [IsDeleted], [CreatedDate], [CustomerEmail]) VALUES (5, N'card', N'cs_test_a1afMs2TCTn8Z5rBMkjONYp9l2LYyw29yjFopDaimTUVrFTtBPJvLz5jem', N'pi_3RpxqV9DaRCeHs9V1IZEIDau', 1, CAST(22000 AS Decimal(15, 0)), 1, NULL, CAST(N'2025-07-28T13:43:15.527' AS DateTime), N'bindhyac56@gmail.com')
GO
INSERT [dbo].[Order] ([OrderId], [PaymentMethod], [SessionId], [PaymentIntentId], [UserId], [TotalAmount], [OrderStatus], [IsDeleted], [CreatedDate], [CustomerEmail]) VALUES (6, N'card', N'cs_test_a1afMs2TCTn8Z5rBMkjONYp9l2LYyw29yjFopDaimTUVrFTtBPJvLz5jem', N'pi_3RpxqV9DaRCeHs9V1IZEIDau', NULL, CAST(22000 AS Decimal(15, 0)), 1, NULL, CAST(N'2025-07-28T13:51:53.647' AS DateTime), N'bindhyac56@gmail.com')
GO
INSERT [dbo].[Order] ([OrderId], [PaymentMethod], [SessionId], [PaymentIntentId], [UserId], [TotalAmount], [OrderStatus], [IsDeleted], [CreatedDate], [CustomerEmail]) VALUES (7, N'card', N'cs_test_a1afMs2TCTn8Z5rBMkjONYp9l2LYyw29yjFopDaimTUVrFTtBPJvLz5jem', N'pi_3RpxqV9DaRCeHs9V1IZEIDau', NULL, CAST(22000 AS Decimal(15, 0)), 1, NULL, CAST(N'2025-07-28T13:52:06.857' AS DateTime), N'bindhyac56@gmail.com')
GO
INSERT [dbo].[Order] ([OrderId], [PaymentMethod], [SessionId], [PaymentIntentId], [UserId], [TotalAmount], [OrderStatus], [IsDeleted], [CreatedDate], [CustomerEmail]) VALUES (8, N'card', N'cs_test_a1bClpd8lVBricNuJnqw9yafhcohKBNckiRShft35YNyBrApFGiOd1XU74', N'pi_3RqAHK9DaRCeHs9V1XTs4VKu', 1, CAST(25000 AS Decimal(15, 0)), 1, NULL, CAST(N'2025-07-29T13:57:07.240' AS DateTime), N'bindhyac56@gmail.com')
GO
INSERT [dbo].[Order] ([OrderId], [PaymentMethod], [SessionId], [PaymentIntentId], [UserId], [TotalAmount], [OrderStatus], [IsDeleted], [CreatedDate], [CustomerEmail]) VALUES (9, N'card', N'cs_test_a1EyybSULRnpuYXqel8eNpy7zElndhkuCNf9C2MAzPzV8Xqg7zrwfV9HGP', N'pi_3RqAKc9DaRCeHs9V0D4tme92', 1, CAST(18000 AS Decimal(15, 0)), 1, NULL, CAST(N'2025-07-29T14:00:30.740' AS DateTime), N'bindhyac56@gmail.com')
GO
SET IDENTITY_INSERT [dbo].[Order] OFF
GO
SET IDENTITY_INSERT [dbo].[OrderDetails] ON 
GO
INSERT [dbo].[OrderDetails] ([Id], [OrderId], [BatchId], [Quantity], [UnitPrice]) VALUES (1, 3, 3, 1, CAST(25000.00 AS Decimal(15, 2)))
GO
INSERT [dbo].[OrderDetails] ([Id], [OrderId], [BatchId], [Quantity], [UnitPrice]) VALUES (2, 3, 1, 1, CAST(20000.00 AS Decimal(15, 2)))
GO
INSERT [dbo].[OrderDetails] ([Id], [OrderId], [BatchId], [Quantity], [UnitPrice]) VALUES (3, 3, 4, 2, CAST(44000.00 AS Decimal(15, 2)))
GO
INSERT [dbo].[OrderDetails] ([Id], [OrderId], [BatchId], [Quantity], [UnitPrice]) VALUES (4, 4, 2, 1, CAST(18000.00 AS Decimal(15, 2)))
GO
INSERT [dbo].[OrderDetails] ([Id], [OrderId], [BatchId], [Quantity], [UnitPrice]) VALUES (5, 5, 4, 1, CAST(22000.00 AS Decimal(15, 2)))
GO
INSERT [dbo].[OrderDetails] ([Id], [OrderId], [BatchId], [Quantity], [UnitPrice]) VALUES (6, 6, 7, 1, CAST(18000.00 AS Decimal(15, 2)))
GO
INSERT [dbo].[OrderDetails] ([Id], [OrderId], [BatchId], [Quantity], [UnitPrice]) VALUES (7, 6, 5, 1, CAST(15000.00 AS Decimal(15, 2)))
GO
INSERT [dbo].[OrderDetails] ([Id], [OrderId], [BatchId], [Quantity], [UnitPrice]) VALUES (8, 8, 3, 1, CAST(25000.00 AS Decimal(15, 2)))
GO
INSERT [dbo].[OrderDetails] ([Id], [OrderId], [BatchId], [Quantity], [UnitPrice]) VALUES (9, 9, 2, 1, CAST(18000.00 AS Decimal(15, 2)))
GO
SET IDENTITY_INSERT [dbo].[OrderDetails] OFF
GO
SET IDENTITY_INSERT [dbo].[OrderStatus] ON 
GO
INSERT [dbo].[OrderStatus] ([OrderStatusId], [OrderStatus]) VALUES (1, N'Paid')
GO
SET IDENTITY_INSERT [dbo].[OrderStatus] OFF
GO
INSERT [dbo].[TestTable] ([Id], [Name], [newcol]) VALUES (1, N'Anjali', NULL)
GO
INSERT [dbo].[TestTable] ([Id], [Name], [newcol]) VALUES (2, N'Bindhya', NULL)
GO
INSERT [dbo].[TestTable] ([Id], [Name], [newcol]) VALUES (3, N'Krishnapriya', NULL)
GO
SET IDENTITY_INSERT [dbo].[Users] ON 
GO
INSERT [dbo].[Users] ([UserId], [UserName], [Password], [Role]) VALUES (1, N'admin', N'admin', N'Administrator')
GO
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
ALTER TABLE [dbo].[Cart] ADD  CONSTRAINT [DF_Cart_Quantity]  DEFAULT ((0)) FOR [Quantity]
GO
ALTER TABLE [dbo].[Cart] ADD  CONSTRAINT [DF_Cart_Amount]  DEFAULT ((0)) FOR [Amount]
GO
ALTER TABLE [dbo].[Cart] ADD  CONSTRAINT [DF_Cart_TotalPrice]  DEFAULT ((0)) FOR [TotalPrice]
GO
ALTER TABLE [dbo].[Cart] ADD  CONSTRAINT [DF_Cart_CreatedDate]  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[Order] ADD  CONSTRAINT [DF_Order_Createddate]  DEFAULT (getdate()) FOR [CreatedDate]
GO
ALTER TABLE [dbo].[BatchDetails]  WITH CHECK ADD  CONSTRAINT [FK__BatchDeta__Batch__3D5E1FD2] FOREIGN KEY([BatchId])
REFERENCES [dbo].[Batches] ([BatchId])
GO
ALTER TABLE [dbo].[BatchDetails] CHECK CONSTRAINT [FK__BatchDeta__Batch__3D5E1FD2]
GO
ALTER TABLE [dbo].[Cart]  WITH CHECK ADD  CONSTRAINT [FK_Cart_Batches] FOREIGN KEY([BatchId])
REFERENCES [dbo].[Batches] ([BatchId])
GO
ALTER TABLE [dbo].[Cart] CHECK CONSTRAINT [FK_Cart_Batches]
GO
ALTER TABLE [dbo].[Evaluations]  WITH CHECK ADD  CONSTRAINT [FK__Evaluatio__Batch__3E52440B] FOREIGN KEY([BatchId])
REFERENCES [dbo].[Batches] ([BatchId])
GO
ALTER TABLE [dbo].[Evaluations] CHECK CONSTRAINT [FK__Evaluatio__Batch__3E52440B]
GO
ALTER TABLE [dbo].[FacultiesSubjects]  WITH CHECK ADD  CONSTRAINT [FK__Faculties__Facul__2B3F6F97] FOREIGN KEY([FacultyId])
REFERENCES [dbo].[Faculties] ([FacultyId])
GO
ALTER TABLE [dbo].[FacultiesSubjects] CHECK CONSTRAINT [FK__Faculties__Facul__2B3F6F97]
GO
ALTER TABLE [dbo].[FacultiesSubjects]  WITH CHECK ADD FOREIGN KEY([SubjectId])
REFERENCES [dbo].[Subjects] ([SubjectId])
GO
ALTER TABLE [dbo].[FeesDetails]  WITH CHECK ADD  CONSTRAINT [FK__FeesDetai__Batch__412EB0B6] FOREIGN KEY([BatchId])
REFERENCES [dbo].[Batches] ([BatchId])
GO
ALTER TABLE [dbo].[FeesDetails] CHECK CONSTRAINT [FK__FeesDetai__Batch__412EB0B6]
GO
ALTER TABLE [dbo].[Order]  WITH CHECK ADD  CONSTRAINT [FK_Order_OrderStatus] FOREIGN KEY([OrderStatus])
REFERENCES [dbo].[OrderStatus] ([OrderStatusId])
GO
ALTER TABLE [dbo].[Order] CHECK CONSTRAINT [FK_Order_OrderStatus]
GO
ALTER TABLE [dbo].[OrderDetails]  WITH CHECK ADD  CONSTRAINT [FK_OrderDetails_Order] FOREIGN KEY([OrderId])
REFERENCES [dbo].[Order] ([OrderId])
GO
ALTER TABLE [dbo].[OrderDetails] CHECK CONSTRAINT [FK_OrderDetails_Order]
GO
ALTER TABLE [dbo].[PointDetails]  WITH CHECK ADD  CONSTRAINT [FK_PointDetails_Trainees] FOREIGN KEY([TraineeId])
REFERENCES [dbo].[Trainees] ([TraineeId])
GO
ALTER TABLE [dbo].[PointDetails] CHECK CONSTRAINT [FK_PointDetails_Trainees]
GO
ALTER TABLE [dbo].[TraineeAssignments]  WITH CHECK ADD FOREIGN KEY([TraineeId])
REFERENCES [dbo].[Trainees] ([TraineeId])
GO
ALTER TABLE [dbo].[TraineeEvaluations]  WITH CHECK ADD FOREIGN KEY([EvaluationId])
REFERENCES [dbo].[Evaluations] ([EvaluationId])
GO
ALTER TABLE [dbo].[TraineeEvaluations]  WITH CHECK ADD FOREIGN KEY([TraineeId])
REFERENCES [dbo].[Trainees] ([TraineeId])
GO
ALTER TABLE [dbo].[Trainees]  WITH CHECK ADD  CONSTRAINT [FK__Trainees__BatchI__45F365D3] FOREIGN KEY([BatchId])
REFERENCES [dbo].[Batches] ([BatchId])
GO
ALTER TABLE [dbo].[Trainees] CHECK CONSTRAINT [FK__Trainees__BatchI__45F365D3]
GO
ALTER TABLE [dbo].[Trainees]  WITH CHECK ADD FOREIGN KEY([CollegeId])
REFERENCES [dbo].[Colleges] ([CollegeId])
GO
