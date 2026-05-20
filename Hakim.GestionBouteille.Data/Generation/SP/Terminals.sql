
/****** Object:  StoredProcedure [proc_TerminalsLoadByPrimaryKey]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_TerminalsLoadByPrimaryKey]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_TerminalsLoadByPrimaryKey];
GO

CREATE PROCEDURE [proc_TerminalsLoadByPrimaryKey]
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
		[Ip],
		[Port],
		[ManageByServer]
	FROM [Terminals]
	WHERE
		([Id] = @Id)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_TerminalsLoadByPrimaryKey Succeeded'
ELSE PRINT 'Procedure Creation: proc_TerminalsLoadByPrimaryKey Error on Creation'
GO

/****** Object:  StoredProcedure [proc_TerminalsLoadAll]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_TerminalsLoadAll]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_TerminalsLoadAll];
GO

CREATE PROCEDURE [proc_TerminalsLoadAll]
AS
BEGIN

	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Name],
		[Code],
		[Ip],
		[Port],
		[ManageByServer]
	FROM [Terminals]

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_TerminalsLoadAll Succeeded'
ELSE PRINT 'Procedure Creation: proc_TerminalsLoadAll Error on Creation'
GO

/****** Object:  StoredProcedure [proc_TerminalsUpdate]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_TerminalsUpdate]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_TerminalsUpdate];
GO

CREATE PROCEDURE [proc_TerminalsUpdate]
(
	@Id uniqueidentifier,
	@Name nvarchar(50),
	@Code nvarchar(50),
	@Ip nvarchar(15),
	@Port int,
	@ManageByServer bit
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	UPDATE [Terminals]
	SET
		[Name] = @Name,
		[Code] = @Code,
		[Ip] = @Ip,
		[Port] = @Port,
		[ManageByServer] = @ManageByServer
	WHERE
		[Id] = @Id


	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_TerminalsUpdate Succeeded'
ELSE PRINT 'Procedure Creation: proc_TerminalsUpdate Error on Creation'
GO




/****** Object:  StoredProcedure [proc_TerminalsInsert]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_TerminalsInsert]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_TerminalsInsert];
GO

CREATE PROCEDURE [proc_TerminalsInsert]
(
	@Id uniqueidentifier,
	@Name nvarchar(50),
	@Code nvarchar(50),
	@Ip nvarchar(15),
	@Port int,
	@ManageByServer bit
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
	INTO [Terminals]
	(
		[Id],
		[Name],
		[Code],
		[Ip],
		[Port],
		[ManageByServer]
	)
	VALUES
	(
		@Id,
		@Name,
		@Code,
		@Ip,
		@Port,
		@ManageByServer
	)

	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_TerminalsInsert Succeeded'
ELSE PRINT 'Procedure Creation: proc_TerminalsInsert Error on Creation'
GO

/****** Object:  StoredProcedure [proc_TerminalsDelete]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_TerminalsDelete]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_TerminalsDelete];
GO

CREATE PROCEDURE [proc_TerminalsDelete]
(
	@Id uniqueidentifier
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	DELETE
	FROM [Terminals]
	WHERE
		[Id] = @Id
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_TerminalsDelete Succeeded'
ELSE PRINT 'Procedure Creation: proc_TerminalsDelete Error on Creation'
GO
