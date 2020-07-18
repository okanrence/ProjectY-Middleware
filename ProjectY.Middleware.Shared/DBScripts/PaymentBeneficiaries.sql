/****** Object:  Table [dbo].[Beneficiaries]    Script Date: 6/10/2020 12:47:47 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[PaymentBeneficiaries](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[UserId] [bigint] NOT NULL,
	[AccountId] [nvarchar](50) NOT NULL,
	[ProductName] [nvarchar](200) NOT NULL,
	[ProductCode] [nvarchar](20) NOT NULL,
	[BillerName] [nvarchar](200) NOT NULL,
	[BillerId] bigint NOT NULL,
	[IsActive] [bit] NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[DateUpdated] [datetime] NULL,
	[Reference] [nvarchar](max) NOT NULL,
 CONSTRAINT [PK_PaymentBeneficiaries] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
