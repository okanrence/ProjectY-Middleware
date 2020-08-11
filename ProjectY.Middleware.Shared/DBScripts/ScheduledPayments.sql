
/****** Object:  Table [dbo].[ScheduledPayments]    Script Date: 22-Jul-20 5:56:22 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[ScheduledPayments](
	[Id] [bigint] NOT NULL,
	[UserId] [bigint] NOT NULL,
	[Reference] [nvarchar](50) NOT NULL,
	[PaymentDetails] [nvarchar](max) NOT NULL,
	[StartDate] [datetime] NULL,
	[MaxIterations] [int] NULL,
	[CurrentIteration] [int] NULL,
	[ScheduleType] [int] NULL,
	[ScheduleFrequency] [int] NULL,
	[IsActive] [bit] NULL,
	[DateLastUpdated] [datetime] NULL,
	[CheckSum] [nvarchar](max) NULL,
	[CheckSumSalt] [nvarchar](max) NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
