
/****** Object:  StoredProcedure [proc_BottlesTypesLoadByPrimaryKey]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesTypesLoadByPrimaryKey]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesTypesLoadByPrimaryKey];
GO

CREATE PROCEDURE [proc_BottlesTypesLoadByPrimaryKey]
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
		[Code]
	FROM [BottlesTypes]
	WHERE
		([Id] = @Id)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesTypesLoadByPrimaryKey Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesTypesLoadByPrimaryKey Error on Creation'
GO

/****** Object:  StoredProcedure [proc_BottlesTypesLoadAll]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesTypesLoadAll]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesTypesLoadAll];
GO

CREATE PROCEDURE [proc_BottlesTypesLoadAll]
AS
BEGIN

	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Name],
		[Code]
	FROM [BottlesTypes]

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesTypesLoadAll Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesTypesLoadAll Error on Creation'
GO

/****** Object:  StoredProcedure [proc_BottlesTypesUpdate]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesTypesUpdate]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesTypesUpdate];
GO

CREATE PROCEDURE [proc_BottlesTypesUpdate]
(
	@Id uniqueidentifier,
	@Name nvarchar(50),
	@Code int
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	UPDATE [BottlesTypes]
	SET
		[Name] = @Name,
		[Code] = @Code
	WHERE
		[Id] = @Id


	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesTypesUpdate Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesTypesUpdate Error on Creation'
GO




/****** Object:  StoredProcedure [proc_BottlesTypesInsert]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesTypesInsert]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesTypesInsert];
GO

CREATE PROCEDURE [proc_BottlesTypesInsert]
(
	@Id uniqueidentifier,
	@Name nvarchar(50),
	@Code int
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
	INTO [BottlesTypes]
	(
		[Id],
		[Name],
		[Code]
	)
	VALUES
	(
		@Id,
		@Name,
		@Code
	)

	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesTypesInsert Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesTypesInsert Error on Creation'
GO

/****** Object:  StoredProcedure [proc_BottlesTypesDelete]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesTypesDelete]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesTypesDelete];
GO

CREATE PROCEDURE [proc_BottlesTypesDelete]
(
	@Id uniqueidentifier
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	DELETE
	FROM [BottlesTypes]
	WHERE
		[Id] = @Id
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesTypesDelete Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesTypesDelete Error on Creation'
GO
