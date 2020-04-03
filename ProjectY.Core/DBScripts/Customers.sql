CREATE TABLE [dbo].[Customers](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[BVN] [varchar](12) NULL,
	[FirstName] [varchar](50) NOT NULL,
	[LastName] [varchar](50) NOT NULL,
	[MiddleName] [varchar](50) NULL,
	[EmailAddress] [varchar](100) NULL,
	[DateOfBirth] [datetime] NULL,
	[PhoneNumber] [varchar](20) NOT NULL,
	[Password] [varchar](500) NOT NULL,
	[PasswordSalt] [varchar](500) NOT NULL,
	[Pin] [varchar](500) NOT NULL,
	[PinSalt] [varchar](500) NOT NULL,
	[Gender] [varchar](10) NOT NULL,
	[Title] [varchar](10) NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[LastLogin] [datetime] NULL,
 CONSTRAINT [PK_Customer] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO