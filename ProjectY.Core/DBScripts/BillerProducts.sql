/****** Object:  Table [dbo].[BillerProducts]    Script Date: 07-Jul-20 6:03:42 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[BillerProducts](
	[RowId] [bigint] NOT NULL,
	[Id] [nvarchar](50) NOT NULL,
	[Name] [nvarchar](50) NULL,
	[BillerName] [nvarchar](50) NULL,
	[ConsumerIdField] [nvarchar](50) NULL,
	[Code] [nvarchar](50) NULL,
	[BillerType] [int] NULL,
	[ItemFee] [decimal](18, 2) NULL,
	[Amount] [decimal](18, 2) NULL,
	[BillerId] [nvarchar](50) NULL,
	[BillerCategoryId] [nvarchar](50) NULL,
	[CurrencyCode] [int] NULL,
	[IsAmountFixed] [bit] NULL,
	[PaymentCode] [nvarchar](50) NULL,
	[AmountType] [int] NULL,
	[DateCreated] [datetime] NULL,
 CONSTRAINT [PK_BillerProducts] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
