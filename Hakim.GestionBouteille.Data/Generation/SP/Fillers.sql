
/****** Object:  StoredProcedure [proc_FillersLoadByPrimaryKey]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_FillersLoadByPrimaryKey]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_FillersLoadByPrimaryKey];
GO

CREATE PROCEDURE [proc_FillersLoadByPrimaryKey]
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
	FROM [Fillers]
	WHERE
		([Id] = @Id)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_FillersLoadByPrimaryKey Succeeded'
ELSE PRINT 'Procedure Creation: proc_FillersLoadByPrimaryKey Error on Creation'
GO

/****** Object:  StoredProcedure [proc_FillersLoadAll]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_FillersLoadAll]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_FillersLoadAll];
GO

CREATE PROCEDURE [proc_FillersLoadAll]
AS
BEGIN

	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Name],
		[Code],
		[Address]
	FROM [Fillers]

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_FillersLoadAll Succeeded'
ELSE PRINT 'Procedure Creation: proc_FillersLoadAll Error on Creation'
GO

/****** Object:  StoredProcedure [proc_FillersUpdate]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_FillersUpdate]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_FillersUpdate];
GO

CREATE PROCEDURE [proc_FillersUpdate]
(
	@Id uniqueidentifier,
	@Name nvarchar(100),
	@Code nvarchar(16),
	@Address uniqueidentifier = NULL
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	UPDATE [Fillers]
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
IF (@@Error = 0) PRINT 'Procedure Creation: proc_FillersUpdate Succeeded'
ELSE PRINT 'Procedure Creation: proc_FillersUpdate Error on Creation'
GO




/****** Object:  StoredProcedure [proc_FillersInsert]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_FillersInsert]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_FillersInsert];
GO

CREATE PROCEDURE [proc_FillersInsert]
(
	@Id uniqueidentifier,
	@Name nvarchar(100),
	@Code nvarchar(16),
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
	INTO [Fillers]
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
IF (@@Error = 0) PRINT 'Procedure Creation: proc_FillersInsert Succeeded'
ELSE PRINT 'Procedure Creation: proc_FillersInsert Error on Creation'
GO

/****** Object:  StoredProcedure [proc_FillersDelete]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_FillersDelete]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_FillersDelete];
GO

CREATE PROCEDURE [proc_FillersDelete]
(
	@Id uniqueidentifier
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	DELETE
	FROM [Fillers]
	WHERE
		[Id] = @Id
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_FillersDelete Succeeded'
ELSE PRINT 'Procedure Creation: proc_FillersDelete Error on Creation'
GO
