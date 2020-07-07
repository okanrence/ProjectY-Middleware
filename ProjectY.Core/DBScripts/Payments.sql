/****** Object:  Table [dbo].[Transfer]    Script Date: 6/3/2020 10:11:25 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Payments](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[UserId] [bigint] NOT NULL,
	[SourceAccountNumber] [varchar](50) NOT NULL,
	[DestinationAccountNumber] [varchar](50) NULL,
	[BillerId] bigint NULL,
	[PaymentCode] [varchar](50) NULL,
	[DestinationBankCode] [varchar] (20) NOT NULL,
	[Amount] [decimal](18, 2) NOT NULL,
	[Narration] [nvarchar](max) NOT NULL,
	[ClientReference] [nvarchar](500) NOT NULL,
	[ServerReference] [bigint] NOT NULL,
	[TransferStatus] [int] NOT NULL,
	[ErrorCode] [varchar] (20) NULL,
	[TransferType] [int] NOT NULL,
	[DateCreated] [datetime] NOT NULL,
 CONSTRAINT [PK_Payments] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO