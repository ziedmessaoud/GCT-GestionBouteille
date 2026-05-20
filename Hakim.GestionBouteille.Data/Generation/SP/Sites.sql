
/****** Object:  StoredProcedure [proc_SitesLoadByPrimaryKey]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_SitesLoadByPrimaryKey]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_SitesLoadByPrimaryKey];
GO

CREATE PROCEDURE [proc_SitesLoadByPrimaryKey]
(
	@Id uniqueidentifier
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Name],
		[Code],
		[Address]
	FROM [Sites]
	WHERE
		([Id] = @Id)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_SitesLoadByPrimaryKey Succeeded'
ELSE PRINT 'Procedure Creation: proc_SitesLoadByPrimaryKey Error on Creation'
GO

/****** Object:  StoredProcedure [proc_SitesLoadAll]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_SitesLoadAll]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_SitesLoadAll];
GO

CREATE PROCEDURE [proc_SitesLoadAll]
AS
BEGIN

	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Name],
		[Code],
		[Address]
	FROM [Sites]

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_SitesLoadAll Succeeded'
ELSE PRINT 'Procedure Creation: proc_SitesLoadAll Error on Creation'
GO

/****** Object:  StoredProcedure [proc_SitesUpdate]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_SitesUpdate]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_SitesUpdate];
GO

CREATE PROCEDURE [proc_SitesUpdate]
(
	@Id uniqueidentifier,
	@Name nvarchar(100),
	@Code nvarchar(8),
	@Address uniqueidentifier = NULL
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	UPDATE [Sites]
	SET
		[Name] = @Name,
		[Code] = @Code,
		[Address] = @Address
	WHERE
		[Id] = @Id


	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_SitesUpdate Succeeded'
ELSE PRINT 'Procedure Creation: proc_SitesUpdate Error on Creation'
GO




/****** Object:  StoredProcedure [proc_SitesInsert]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_SitesInsert]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_SitesInsert];
GO

CREATE PROCEDURE [proc_SitesInsert]
(
	@Id uniqueidentifier,
	@Name nvarchar(100),
	@Code nvarchar(8),
	@Address uniqueidentifier = NULL
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int
	IF @Id IS NULL
		 SET @Id = NEWID()

	SET @Err = @@Error

	IF (@Err <> 0)
	    RETURN @Err


	INSERT
	INTO [Sites]
	(
		[Id],
		[Name],
		[Code],
		[Address]
	)
	VALUES
	(
		@Id,
		@Name,
		@Code,
		@Address
	)

	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_SitesInsert Succeeded'
ELSE PRINT 'Procedure Creation: proc_SitesInsert Error on Creation'
GO

/****** Object:  StoredProcedure [proc_SitesDelete]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_SitesDelete]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_SitesDelete];
GO

CREATE PROCEDURE [proc_SitesDelete]
(
	@Id uniqueidentifier
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	DELETE
	FROM [Sites]
	WHERE
		[Id] = @Id
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_SitesDelete Succeeded'
ELSE PRINT 'Procedure Creation: proc_SitesDelete Error on Creation'
GO
