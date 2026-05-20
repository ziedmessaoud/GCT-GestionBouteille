
/****** Object:  StoredProcedure [proc_Users LoadByPrimaryKey]    Script Date: 09/06/2008 14:27:26 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_Users LoadByPrimaryKey]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_Users LoadByPrimaryKey];
GO

CREATE PROCEDURE [proc_Users LoadByPrimaryKey]
(
	@Id int
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Name],
		[Password]
	FROM [Users ]
	WHERE
		([Id] = @Id)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_Users LoadByPrimaryKey Succeeded'
ELSE PRINT 'Procedure Creation: proc_Users LoadByPrimaryKey Error on Creation'
GO

/****** Object:  StoredProcedure [proc_Users LoadAll]    Script Date: 09/06/2008 14:27:26 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_Users LoadAll]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_Users LoadAll];
GO

CREATE PROCEDURE [proc_Users LoadAll]
AS
BEGIN

	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Name],
		[Password]
	FROM [Users ]

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_Users LoadAll Succeeded'
ELSE PRINT 'Procedure Creation: proc_Users LoadAll Error on Creation'
GO

/****** Object:  StoredProcedure [proc_Users Update]    Script Date: 09/06/2008 14:27:26 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_Users Update]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_Users Update];
GO

CREATE PROCEDURE [proc_Users Update]
(
	@Id int,
	@Name nvarchar(50),
	@Password nvarchar(50)
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	UPDATE [Users ]
	SET
		[Name] = @Name,
		[Password] = @Password
	WHERE
		[Id] = @Id


	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_Users Update Succeeded'
ELSE PRINT 'Procedure Creation: proc_Users Update Error on Creation'
GO




/****** Object:  StoredProcedure [proc_Users Insert]    Script Date: 09/06/2008 14:27:26 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_Users Insert]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_Users Insert];
GO

CREATE PROCEDURE [proc_Users Insert]
(
	@Id int = NULL output,
	@Name nvarchar(50),
	@Password nvarchar(50)
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	INSERT
	INTO [Users ]
	(
		[Name],
		[Password]
	)
	VALUES
	(
		@Name,
		@Password
	)

	SET @Err = @@Error

	SELECT @Id = SCOPE_IDENTITY()

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_Users Insert Succeeded'
ELSE PRINT 'Procedure Creation: proc_Users Insert Error on Creation'
GO

/****** Object:  StoredProcedure [proc_Users Delete]    Script Date: 09/06/2008 14:27:26 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_Users Delete]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_Users Delete];
GO

CREATE PROCEDURE [proc_Users Delete]
(
	@Id int
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	DELETE
	FROM [Users ]
	WHERE
		[Id] = @Id
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_Users Delete Succeeded'
ELSE PRINT 'Procedure Creation: proc_Users Delete Error on Creation'
GO
