
/****** Object:  StoredProcedure [proc_BottlesEntitiesLoadByPrimaryKey]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesEntitiesLoadByPrimaryKey]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesEntitiesLoadByPrimaryKey];
GO

CREATE PROCEDURE [proc_BottlesEntitiesLoadByPrimaryKey]
(
	@Id uniqueidentifier
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Command],
		[Uid],
		[Type],
		[Owner],
		[OwnerSite],
		[Weight],
		[Manufacturer],
		[ManufacturingDate],
		[MinPressure],
		[MaxPressure],
		[PreviousDate],
		[CurrentDate],
		[NextDate],
		[ControlResult],
		[LastFiller],
		[LastFillerSite]
	FROM [BottlesEntities]
	WHERE
		([Id] = @Id)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesEntitiesLoadByPrimaryKey Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesEntitiesLoadByPrimaryKey Error on Creation'
GO

/****** Object:  StoredProcedure [proc_BottlesEntitiesLoadAll]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesEntitiesLoadAll]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesEntitiesLoadAll];
GO

CREATE PROCEDURE [proc_BottlesEntitiesLoadAll]
AS
BEGIN

	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Command],
		[Uid],
		[Type],
		[Owner],
		[OwnerSite],
		[Weight],
		[Manufacturer],
		[ManufacturingDate],
		[MinPressure],
		[MaxPressure],
		[PreviousDate],
		[CurrentDate],
		[NextDate],
		[ControlResult],
		[LastFiller],
		[LastFillerSite]
	FROM [BottlesEntities]

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesEntitiesLoadAll Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesEntitiesLoadAll Error on Creation'
GO

/****** Object:  StoredProcedure [proc_BottlesEntitiesUpdate]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesEntitiesUpdate]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesEntitiesUpdate];
GO

CREATE PROCEDURE [proc_BottlesEntitiesUpdate]
(
	@Id uniqueidentifier,
	@Command int,
	@Uid bigint,
	@Type int,
	@Owner nvarchar(16),
	@OwnerSite nvarchar(8),
	@Weight float,
	@Manufacturer nvarchar(8) = NULL,
	@ManufacturingDate datetime = NULL,
	@MinPressure float = NULL,
	@MaxPressure float = NULL,
	@PreviousDate datetime = NULL,
	@CurrentDate datetime = NULL,
	@NextDate datetime = NULL,
	@ControlResult nvarchar(16) = NULL,
	@LastFiller nvarchar(16) = NULL,
	@LastFillerSite nvarchar(8) = NULL
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	UPDATE [BottlesEntities]
	SET
		[Command] = @Command,
		[Uid] = @Uid,
		[Type] = @Type,
		[Owner] = @Owner,
		[OwnerSite] = @OwnerSite,
		[Weight] = @Weight,
		[Manufacturer] = @Manufacturer,
		[ManufacturingDate] = @ManufacturingDate,
		[MinPressure] = @MinPressure,
		[MaxPressure] = @MaxPressure,
		[PreviousDate] = @PreviousDate,
		[CurrentDate] = @CurrentDate,
		[NextDate] = @NextDate,
		[ControlResult] = @ControlResult,
		[LastFiller] = @LastFiller,
		[LastFillerSite] = @LastFillerSite
	WHERE
		[Id] = @Id


	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesEntitiesUpdate Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesEntitiesUpdate Error on Creation'
GO




/****** Object:  StoredProcedure [proc_BottlesEntitiesInsert]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesEntitiesInsert]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesEntitiesInsert];
GO

CREATE PROCEDURE [proc_BottlesEntitiesInsert]
(
	@Id uniqueidentifier,
	@Command int,
	@Uid bigint,
	@Type int,
	@Owner nvarchar(16),
	@OwnerSite nvarchar(8),
	@Weight float,
	@Manufacturer nvarchar(8) = NULL,
	@ManufacturingDate datetime = NULL,
	@MinPressure float = NULL,
	@MaxPressure float = NULL,
	@PreviousDate datetime = NULL,
	@CurrentDate datetime = NULL,
	@NextDate datetime = NULL,
	@ControlResult nvarchar(16) = NULL,
	@LastFiller nvarchar(16) = NULL,
	@LastFillerSite nvarchar(8) = NULL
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
	INTO [BottlesEntities]
	(
		[Id],
		[Command],
		[Uid],
		[Type],
		[Owner],
		[OwnerSite],
		[Weight],
		[Manufacturer],
		[ManufacturingDate],
		[MinPressure],
		[MaxPressure],
		[PreviousDate],
		[CurrentDate],
		[NextDate],
		[ControlResult],
		[LastFiller],
		[LastFillerSite]
	)
	VALUES
	(
		@Id,
		@Command,
		@Uid,
		@Type,
		@Owner,
		@OwnerSite,
		@Weight,
		@Manufacturer,
		@ManufacturingDate,
		@MinPressure,
		@MaxPressure,
		@PreviousDate,
		@CurrentDate,
		@NextDate,
		@ControlResult,
		@LastFiller,
		@LastFillerSite
	)

	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesEntitiesInsert Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesEntitiesInsert Error on Creation'
GO

/****** Object:  StoredProcedure [proc_BottlesEntitiesDelete]    Script Date: 09/06/2008 14:27:25 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesEntitiesDelete]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesEntitiesDelete];
GO

CREATE PROCEDURE [proc_BottlesEntitiesDelete]
(
	@Id uniqueidentifier
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	DELETE
	FROM [BottlesEntities]
	WHERE
		[Id] = @Id
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesEntitiesDelete Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesEntitiesDelete Error on Creation'
GO
