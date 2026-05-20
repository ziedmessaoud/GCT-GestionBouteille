
/****** Object:  StoredProcedure [proc_CountriesLoadByPrimaryKey]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_CountriesLoadByPrimaryKey]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_CountriesLoadByPrimaryKey];
GO

CREATE PROCEDURE [proc_CountriesLoadByPrimaryKey]
(
	@Id int
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Name]
	FROM [Countries]
	WHERE
		([Id] = @Id)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_CountriesLoadByPrimaryKey Succeeded'
ELSE PRINT 'Procedure Creation: proc_CountriesLoadByPrimaryKey Error on Creation'
GO

/****** Object:  StoredProcedure [proc_CountriesLoadAll]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_CountriesLoadAll]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_CountriesLoadAll];
GO

CREATE PROCEDURE [proc_CountriesLoadAll]
AS
BEGIN

	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Name]
	FROM [Countries]

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_CountriesLoadAll Succeeded'
ELSE PRINT 'Procedure Creation: proc_CountriesLoadAll Error on Creation'
GO

/****** Object:  StoredProcedure [proc_CountriesUpdate]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_CountriesUpdate]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_CountriesUpdate];
GO

CREATE PROCEDURE [proc_CountriesUpdate]
(
	@Id int,
	@Name nvarchar(50)
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	UPDATE [Countries]
	SET
		[Name] = @Name
	WHERE
		[Id] = @Id


	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_CountriesUpdate Succeeded'
ELSE PRINT 'Procedure Creation: proc_CountriesUpdate Error on Creation'
GO




/****** Object:  StoredProcedure [proc_CountriesInsert]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_CountriesInsert]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_CountriesInsert];
GO

CREATE PROCEDURE [proc_CountriesInsert]
(
	@Id int = NULL output,
	@Name nvarchar(50)
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	INSERT
	INTO [Countries]
	(
		[Name]
	)
	VALUES
	(
		@Name
	)

	SET @Err = @@Error

	SELECT @Id = SCOPE_IDENTITY()

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_CountriesInsert Succeeded'
ELSE PRINT 'Procedure Creation: proc_CountriesInsert Error on Creation'
GO

/****** Object:  StoredProcedure [proc_CountriesDelete]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_CountriesDelete]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_CountriesDelete];
GO

CREATE PROCEDURE [proc_CountriesDelete]
(
	@Id int
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	DELETE
	FROM [Countries]
	WHERE
		[Id] = @Id
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_CountriesDelete Succeeded'
ELSE PRINT 'Procedure Creation: proc_CountriesDelete Error on Creation'
GO
