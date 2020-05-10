/****** Object:  Table [dbo].[AccountLinking]    Script Date: 4/27/2020 3:33:40 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[AccountLinking](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[AccountNumber] [nvarchar](20) NOT NULL,
	[AccountPhoneNumber] [nvarchar](20) NOT NULL,
	[UserId] [bigint] NOT NULL,
	[LinkedStatus] [smallint] NOT NULL,
	[Reference] [nvarchar](500) NOT NULL,
	[CheckSum] [nvarchar](MAX) NOT NULL,
	[CheckSumSalt] [nvarchar](MAX) NOT NULL
) ON [PRIMARY]
GO


