/****** Object:  Table [dbo].[Complaints]    Script Date: 6/17/2020 2:05:32 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Complaints](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[UserId] [bigint] NOT NULL,
	[AccountNumber] [nvarchar](20) NOT NULL,
	[BankUsed] [nvarchar](500) NULL,
	[CardVariant] [nvarchar](200) NULL,
	[CategoryName] [nvarchar](100) NOT NULL,
	[Channel] [nvarchar](100) NOT NULL,
	[ChannelName] [nvarchar](100) NULL,
	[ComplaintOrigin] [nvarchar](100) NOT NULL,
	[ComplaintType] [nvarchar](100) NOT NULL,
	[CountryId] [nvarchar](20) NULL,
	[Currency] [nvarchar](100) NULL,
	[CustomerCIF] [nvarchar](100) NULL,
	[CustomerName] [nvarchar](100) NULL,
	[Description] [nvarchar](max) NOT NULL,
	[EChannelMedium] [nvarchar](100) NOT NULL,
	[Email] [nvarchar](100) NOT NULL,
	[FirstBankBranchCode] [nvarchar](50) NULL,
	[FirstBankBranchName] [nvarchar](200) NULL,
	[FirstMobileNumber] [nvarchar](50) NULL,
	[HasFinancialImplication] [bit] NOT NULL,
	[Pan] [nvarchar](50) NULL,
	[MobileNumber] [nvarchar](50) NULL,
	[OtherBankName] [nvarchar](200) NULL,
	[PayCategory] [nvarchar](100) NULL,
	[PetitionersPrayer] [nvarchar](max) NOT NULL,
	[PhoneNumber] [nvarchar](50) NOT NULL,
	[PreferredCommChannel] [nvarchar](50) NOT NULL,
	[Priority] [nvarchar](20) NOT NULL,
	[ReceiversAccountNumber] [nvarchar](20) NULL,
	[ReceiversName] [nvarchar](100) NULL,
	[RecipientBank] [nvarchar](200) NULL,
	[ReferenceID] [nvarchar](max) NULL,
	[RequestedClosureDate] [nvarchar](200) NULL,
	[RequestedService] [nvarchar](50) NULL,
	[SmartCardNumber] [nvarchar](50) NULL,
	[SourceChannel] [nvarchar](50) NOT NULL,
	[SourceEmail] [nvarchar](100) NULL,
	[SourceMobile] [nvarchar](50) NULL,
	[Title] [nvarchar](20) NOT NULL,
	[MultipleTransactions] [bit] NOT NULL,
	[TransactionAmount] [decimal](18, 0) NOT NULL,
	[TransactionAmount1] [decimal](18, 0) NULL,
	[TransactionAmount2] [decimal](18, 0) NULL,
	[TransactionAmount3] [decimal](18, 0) NULL,
	[TransactionDate] [nvarchar](100) NULL,
	[Type] [nvarchar](50) NULL,
	[RealTimeStatus] [nvarchar](20) NULL,
	[RealTimeStatusReason] [nvarchar] (20) NULL,
	[StatusDescription] [nvarchar](100) NULL,
	[TrackingNumber] [nvarchar](100) NULL,
	[DateCreated] [datetime] NOT NULL,
	[CreationStatus] [nvarchar](20) NOT NULL,
 CONSTRAINT [PK_Complaints] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


