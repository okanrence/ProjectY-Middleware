/****** Object:  Table [dbo].[BillerRevisions]    Script Date: 07-Jul-20 6:03:00 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[BillerRevisions](
	[RowId] [bigint] IDENTITY(1,1) NOT NULL,
	[Revision] [nvarchar](200) NULL,
	[DateCreated] [datetime] NULL,
 CONSTRAINT [PK_BillerRevisions] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


