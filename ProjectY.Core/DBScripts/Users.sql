/****** Object:  Table [dbo].[Customers]    Script Date: 4/8/2020 9:21:03 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Users](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[Bvn] [varchar](12) NULL,
	[AccountNumber] [varchar](50) NULL,
	[Username] [varchar](50) NULL,
	[FirstName] [varchar](50) NOT NULL,
	[LastName] [varchar](50) NOT NULL,
	[MiddleName] [varchar](50) NULL,
	[EmailAddress] [varchar](100) NULL,
	[DateOfBirth] [datetime] NULL,
	[PhoneNumber] [varchar](20) NOT NULL,
	[Gender] [varchar](10) NOT NULL,
	[Title] [varchar](10) NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[LastLogin] [datetime] NULL,
	[Password] [nvarchar](500) NULL,
	[PasswordSalt] [nvarchar](500) NULL,
	[Pin] [nvarchar](500) NULL,
	[PinSalt] [nvarchar](500) NULL,
	[FailedLoginCount] [int] NOT NULL,
	[ProfileStatus] [int] NOT NULL,
	[OnboardingStatus] [int] NOT NULL,
	[Cif] [nvarchar](500) NULL
 CONSTRAINT [PK_User] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO