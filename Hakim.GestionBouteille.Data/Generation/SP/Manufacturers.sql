
/****** Object:  StoredProcedure [proc_ManufacturersLoadByPrimaryKey]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_ManufacturersLoadByPrimaryKey]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_ManufacturersLoadByPrimaryKey];
GO

CREATE PROCEDURE [proc_ManufacturersLoadByPrimaryKey]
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
	FROM [Manufacturers]
	WHERE
		([Id] = @Id)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_ManufacturersLoadByPrimaryKey Succeeded'
ELSE PRINT 'Procedure Creation: proc_ManufacturersLoadByPrimaryKey Error on Creation'
GO

/****** Object:  StoredProcedure [proc_ManufacturersLoadAll]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_ManufacturersLoadAll]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_ManufacturersLoadAll];
GO

CREATE PROCEDURE [proc_ManufacturersLoadAll]
AS
BEGIN

	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Name],
		[Code],
		[Address]
	FROM [Manufacturers]

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_ManufacturersLoadAll Succeeded'
ELSE PRINT 'Procedure Creation: proc_ManufacturersLoadAll Error on Creation'
GO

/****** Object:  StoredProcedure [proc_ManufacturersUpdate]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_ManufacturersUpdate]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_ManufacturersUpdate];
GO

CREATE PROCEDURE [proc_ManufacturersUpdate]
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

	UPDATE [Manufacturers]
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
IF (@@Error = 0) PRINT 'Procedure Creation: proc_ManufacturersUpdate Succeeded'
ELSE PRINT 'Procedure Creation: proc_ManufacturersUpdate Error on Creation'
GO




/****** Object:  StoredProcedure [proc_ManufacturersInsert]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_ManufacturersInsert]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_ManufacturersInsert];
GO

CREATE PROCEDURE [proc_ManufacturersInsert]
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
	INTO [Manufacturers]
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
IF (@@Error = 0) PRINT 'Procedure Creation: proc_ManufacturersInsert Succeeded'
ELSE PRINT 'Procedure Creation: proc_ManufacturersInsert Error on Creation'
GO

/****** Object:  StoredProcedure [proc_ManufacturersDelete]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_ManufacturersDelete]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_ManufacturersDelete];
GO

CREATE PROCEDURE [proc_ManufacturersDelete]
(
	@Id uniqueidentifier
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	DELETE
	FROM [Manufacturers]
	WHERE
		[Id] = @Id
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_ManufacturersDelete Succeeded'
ELSE PRINT 'Procedure Creation: proc_ManufacturersDelete Error on Creation'
GO
