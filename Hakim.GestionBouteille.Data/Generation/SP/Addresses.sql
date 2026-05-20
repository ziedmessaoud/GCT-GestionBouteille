
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [proc_AddressesLoadByPrimaryKey]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_AddressesLoadByPrimaryKey]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_AddressesLoadByPrimaryKey];
GO

CREATE PROCEDURE [proc_AddressesLoadByPrimaryKey]
(
	@Id uniqueidentifier
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Address],
		[City],
		[Country],
		[Tel],
		[Fax],
		[Email],
		[Web]
	FROM [Addresses]
	WHERE
		([Id] = @Id)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_AddressesLoadByPrimaryKey Succeeded'
ELSE PRINT 'Procedure Creation: proc_AddressesLoadByPrimaryKey Error on Creation'
GO

/****** Object:  StoredProcedure [proc_AddressesLoadAll]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_AddressesLoadAll]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_AddressesLoadAll];
GO

CREATE PROCEDURE [proc_AddressesLoadAll]
AS
BEGIN

	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Address],
		[City],
		[Country],
		[Tel],
		[Fax],
		[Email],
		[Web]
	FROM [Addresses]

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_AddressesLoadAll Succeeded'
ELSE PRINT 'Procedure Creation: proc_AddressesLoadAll Error on Creation'
GO

/****** Object:  StoredProcedure [proc_AddressesUpdate]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_AddressesUpdate]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_AddressesUpdate];
GO

CREATE PROCEDURE [proc_AddressesUpdate]
(
	@Id uniqueidentifier,
	@Address nvarchar(100) = NULL,
	@City nvarchar(50) = NULL,
	@Country int = NULL,
	@Tel nvarchar(30) = NULL,
	@Fax nvarchar(30) = NULL,
	@Email nvarchar(100) = NULL,
	@Web nvarchar(100) = NULL
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	UPDATE [Addresses]
	SET
		[Address] = @Address,
		[City] = @City,
		[Country] = @Country,
		[Tel] = @Tel,
		[Fax] = @Fax,
		[Email] = @Email,
		[Web] = @Web
	WHERE
		[Id] = @Id


	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_AddressesUpdate Succeeded'
ELSE PRINT 'Procedure Creation: proc_AddressesUpdate Error on Creation'
GO




/****** Object:  StoredProcedure [proc_AddressesInsert]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_AddressesInsert]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_AddressesInsert];
GO

CREATE PROCEDURE [proc_AddressesInsert]
(
	@Id uniqueidentifier,
	@Address nvarchar(100) = NULL,
	@City nvarchar(50) = NULL,
	@Country int = NULL,
	@Tel nvarchar(30) = NULL,
	@Fax nvarchar(30) = NULL,
	@Email nvarchar(100) = NULL,
	@Web nvarchar(100) = NULL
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
	INTO [Addresses]
	(
		[Id],
		[Address],
		[City],
		[Country],
		[Tel],
		[Fax],
		[Email],
		[Web]
	)
	VALUES
	(
		@Id,
		@Address,
		@City,
		@Country,
		@Tel,
		@Fax,
		@Email,
		@Web
	)

	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_AddressesInsert Succeeded'
ELSE PRINT 'Procedure Creation: proc_AddressesInsert Error on Creation'
GO

/****** Object:  StoredProcedure [proc_AddressesDelete]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_AddressesDelete]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_AddressesDelete];
GO

CREATE PROCEDURE [proc_AddressesDelete]
(
	@Id uniqueidentifier
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	DELETE
	FROM [Addresses]
	WHERE
		[Id] = @Id
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_AddressesDelete Succeeded'
ELSE PRINT 'Procedure Creation: proc_AddressesDelete Error on Creation'
GO
