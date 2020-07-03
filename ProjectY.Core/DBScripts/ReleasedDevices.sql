/****** Object:  Table [dbo].[ReleasedDevices]    Script Date: 7/3/2020 1:33:52 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[ReleasedDevices](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[UserId] [bigint] NOT NULL,
	[DeviceId] [nvarchar](100) NOT NULL,
	[Model] [nvarchar](50) NOT NULL,
	[DateCreated] [datetime] NOT NULL,
	[DateReleased] [datetime] NULL,
	[ReleaseStatus] [nvarchar](50) NOT NULL,
	[ReleaseReference] [nvarchar](max) NOT NULL,
 CONSTRAINT [PK_ReleasedDevices] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
