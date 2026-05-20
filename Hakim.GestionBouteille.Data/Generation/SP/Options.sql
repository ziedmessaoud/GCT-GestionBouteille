
/****** Object:  StoredProcedure [proc_OptionsLoadByPrimaryKey]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_OptionsLoadByPrimaryKey]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_OptionsLoadByPrimaryKey];
GO

CREATE PROCEDURE [proc_OptionsLoadByPrimaryKey]
(
	@Id uniqueidentifier
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[FillerName],
		[FillerCode],
		[DefaultSite],
		[DefaultManufacturer],
		[UpdateWeight],
		[RejectingPeriod],
		[PaintingPeriod],
		[MaintenancePeriod],
		[ReplacementPeriod]
	FROM [Options]
	WHERE
		([Id] = @Id)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_OptionsLoadByPrimaryKey Succeeded'
ELSE PRINT 'Procedure Creation: proc_OptionsLoadByPrimaryKey Error on Creation'
GO

/****** Object:  StoredProcedure [proc_OptionsLoadAll]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_OptionsLoadAll]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_OptionsLoadAll];
GO

CREATE PROCEDURE [proc_OptionsLoadAll]
AS
BEGIN

	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[FillerName],
		[FillerCode],
		[DefaultSite],
		[DefaultManufacturer],
		[UpdateWeight],
		[RejectingPeriod],
		[PaintingPeriod],
		[MaintenancePeriod],
		[ReplacementPeriod]
	FROM [Options]

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_OptionsLoadAll Succeeded'
ELSE PRINT 'Procedure Creation: proc_OptionsLoadAll Error on Creation'
GO

/****** Object:  StoredProcedure [proc_OptionsUpdate]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_OptionsUpdate]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_OptionsUpdate];
GO

CREATE PROCEDURE [proc_OptionsUpdate]
(
	@Id uniqueidentifier,
	@FillerName nvarchar(100),
	@FillerCode nvarchar(16),
	@DefaultSite nvarchar(8),
	@DefaultManufacturer nvarchar(8),
	@UpdateWeight bit,
	@RejectingPeriod int = NULL,
	@PaintingPeriod int = NULL,
	@MaintenancePeriod int = NULL,
	@ReplacementPeriod int = NULL
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	UPDATE [Options]
	SET
		[FillerName] = @FillerName,
		[FillerCode] = @FillerCode,
		[DefaultSite] = @DefaultSite,
		[DefaultManufacturer] = @DefaultManufacturer,
		[UpdateWeight] = @UpdateWeight,
		[RejectingPeriod] = @RejectingPeriod,
		[PaintingPeriod] = @PaintingPeriod,
		[MaintenancePeriod] = @MaintenancePeriod,
		[ReplacementPeriod] = @ReplacementPeriod
	WHERE
		[Id] = @Id


	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_OptionsUpdate Succeeded'
ELSE PRINT 'Procedure Creation: proc_OptionsUpdate Error on Creation'
GO




/****** Object:  StoredProcedure [proc_OptionsInsert]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_OptionsInsert]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_OptionsInsert];
GO

CREATE PROCEDURE [proc_OptionsInsert]
(
	@Id uniqueidentifier,
	@FillerName nvarchar(100),
	@FillerCode nvarchar(16),
	@DefaultSite nvarchar(8),
	@DefaultManufacturer nvarchar(8),
	@UpdateWeight bit,
	@RejectingPeriod int = NULL,
	@PaintingPeriod int = NULL,
	@MaintenancePeriod int = NULL,
	@ReplacementPeriod int = NULL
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
	INTO [Options]
	(
		[Id],
		[FillerName],
		[FillerCode],
		[DefaultSite],
		[DefaultManufacturer],
		[UpdateWeight],
		[RejectingPeriod],
		[PaintingPeriod],
		[MaintenancePeriod],
		[ReplacementPeriod]
	)
	VALUES
	(
		@Id,
		@FillerName,
		@FillerCode,
		@DefaultSite,
		@DefaultManufacturer,
		@UpdateWeight,
		@RejectingPeriod,
		@PaintingPeriod,
		@MaintenancePeriod,
		@ReplacementPeriod
	)

	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_OptionsInsert Succeeded'
ELSE PRINT 'Procedure Creation: proc_OptionsInsert Error on Creation'
GO

/****** Object:  StoredProcedure [proc_OptionsDelete]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_OptionsDelete]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_OptionsDelete];
GO

CREATE PROCEDURE [proc_OptionsDelete]
(
	@Id uniqueidentifier
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	DELETE
	FROM [Options]
	WHERE
		[Id] = @Id
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_OptionsDelete Succeeded'
ELSE PRINT 'Procedure Creation: proc_OptionsDelete Error on Creation'
GO
