
/****** Object:  Table [dbo].[Jobs]    Script Date: 7/7/2020 8:51:22 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Jobs](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[UserId] [bigint] NOT NULL,
	[Data] [nvarchar](max) NOT NULL,
	[Frequency] [int] NOT NULL,
	[Type] [int] NOT NULL,
	[Status] [int] NOT NULL,
	[LastKnownStatus] [int] NULL,
	[LastKnownStatusMessage] [nvarchar](max) NULL,
	[PreferredDayOfTheWeek] [int] NULL,
	[PreferredDayOfTheMonth] [int] NULL,
	[PreferredExecutionDate] [datetime] NULL,
	[CheckSum] [nvarchar](max) NOT NULL,
	[CheckSumSalt] [nvarchar](max) NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[DateUpdated] [datetime] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


