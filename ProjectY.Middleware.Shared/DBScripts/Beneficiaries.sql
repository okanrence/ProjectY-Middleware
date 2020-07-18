/****** Object:  Table [dbo].[Beneficiaries]    Script Date: 6/10/2020 12:47:47 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Beneficiaries](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[UserId] [bigint] NOT NULL,
	[AccountId] [nvarchar](50) NOT NULL,
	[AccountName] [nvarchar](200) NULL,
	[BankCode] [nvarchar](20) NULL,
	[ProductName] [nvarchar](50) NULL,
	[BillerName] [nvarchar](50) NULL,
	[Email] [nvarchar](50) NULL,
	[PhoneNumber] [nvarchar](50) NULL,
	[BillerId] [bigint] NULL,
	[BeneficiaryType] [int] NULL,
	[ProductCode] [nvarchar](50) NULL,
	[IsActive] [bit] NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[DateUpdated] [datetime] NULL,
	[Reference] [nvarchar](max) NOT NULL,
 CONSTRAINT [PK_Beneficiaries] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
