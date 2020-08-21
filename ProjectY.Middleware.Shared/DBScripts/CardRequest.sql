/****** Object:  Table [dbo].[Beneficiaries]    Script Date: 6/10/2020 12:47:47 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CardRequests](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[UserId] [bigint] NOT NULL,
	[AccountNumber] [nvarchar](50) NOT NULL,
	[BranchCode] [nvarchar](5) NULL,
	[ErrorMessage] [nvarchar](Max) NULL,
	[RequestStatus] [int] NULL,
	[CardType] [int] NULL,
	[ConfirmationNumber] [nvarchar](50) NULL,
	[DateCreated] [datetime] NOT NULL
 CONSTRAINT [PK_CardRequests] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
