/****** Object:  Table [dbo].[Billers]    Script Date: 07-Jul-20 6:00:29 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Billers](
	[Id] [bigint] NOT NULL,
	[BillerId] [nvarchar](50) NOT NULL,
	[CategoryId] [nvarchar](50) NULL,
	[Name] [nvarchar](50) NULL,
	[ShortName] [nvarchar](50) NULL,
	[Narration] [nvarchar](50) NULL,
	[CustomerField1] [nvarchar](50) NULL,
	[CustomerField2] [nvarchar](50) NULL,
	[LogoUrl] [nvarchar](max) NULL,
	[Surcharge] [decimal](18, 2) NULL,
	[CustomSectionUrl] [nvarchar](max) NULL,
	[CurrencyCode] [int] NULL,
	[CurrencySymbol] [nvarchar](50) NULL,
	[SupportEmail] [nvarchar](50) NULL,
	[DateCreated] [datetime] NULL,
 CONSTRAINT [PK_Billers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
