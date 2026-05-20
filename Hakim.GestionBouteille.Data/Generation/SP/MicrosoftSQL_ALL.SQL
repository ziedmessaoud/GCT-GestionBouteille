
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [proc_BottlesLoadByPrimaryKey]    Script Date: 11/06/2008 15:26:43 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesLoadByPrimaryKey]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesLoadByPrimaryKey];
GO

CREATE PROCEDURE [proc_BottlesLoadByPrimaryKey]
(
	@Id uniqueidentifier
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Uid],
		[Type],
		[Weight],
		[Manufacturer],
		[ManufacturingDate],
		[Owner],
		[OwnerSite],
		[MinPressure],
		[MaxPressure],
		[PreviousRejectingDate],
		[NextRejectingDate],
		[PreviousMaintenanceDate],
		[NextMaintenanceDate],
		[PreviousReplacementDate],
		[NextReplacementDate],
		[PreviousPaintingDate],
		[NextPaintingDate],
		[LastFiller],
		[LastFillerSite],
		[PreviousFillingDate]
	FROM [Bottles]
	WHERE
		([Id] = @Id)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesLoadByPrimaryKey Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesLoadByPrimaryKey Error on Creation'
GO

/****** Object:  StoredProcedure [proc_BottlesLoadAll]    Script Date: 11/06/2008 15:26:43 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesLoadAll]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesLoadAll];
GO

CREATE PROCEDURE [proc_BottlesLoadAll]
AS
BEGIN

	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Uid],
		[Type],
		[Weight],
		[Manufacturer],
		[ManufacturingDate],
		[Owner],
		[OwnerSite],
		[MinPressure],
		[MaxPressure],
		[PreviousRejectingDate],
		[NextRejectingDate],
		[PreviousMaintenanceDate],
		[NextMaintenanceDate],
		[PreviousReplacementDate],
		[NextReplacementDate],
		[PreviousPaintingDate],
		[NextPaintingDate],
		[LastFiller],
		[LastFillerSite],
		[PreviousFillingDate]
	FROM [Bottles]

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesLoadAll Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesLoadAll Error on Creation'
GO

/****** Object:  StoredProcedure [proc_BottlesUpdate]    Script Date: 11/06/2008 15:26:43 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesUpdate]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesUpdate];
GO

CREATE PROCEDURE [proc_BottlesUpdate]
(
	@Id uniqueidentifier,
	@Uid bigint,
	@Type int,
	@Weight float,
	@Manufacturer nvarchar(8),
	@ManufacturingDate datetime,
	@Owner nvarchar(16),
	@OwnerSite nvarchar(8),
	@MinPressure float,
	@MaxPressure float,
	@PreviousRejectingDate datetime,
	@NextRejectingDate datetime,
	@PreviousMaintenanceDate datetime,
	@NextMaintenanceDate datetime,
	@PreviousReplacementDate datetime,
	@NextReplacementDate datetime,
	@PreviousPaintingDate datetime,
	@NextPaintingDate datetime,
	@LastFiller nvarchar(16) = NULL,
	@LastFillerSite nvarchar(8) = NULL,
	@PreviousFillingDate datetime = NULL
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	UPDATE [Bottles]
	SET
		[Uid] = @Uid,
		[Type] = @Type,
		[Weight] = @Weight,
		[Manufacturer] = @Manufacturer,
		[ManufacturingDate] = @ManufacturingDate,
		[Owner] = @Owner,
		[OwnerSite] = @OwnerSite,
		[MinPressure] = @MinPressure,
		[MaxPressure] = @MaxPressure,
		[PreviousRejectingDate] = @PreviousRejectingDate,
		[NextRejectingDate] = @NextRejectingDate,
		[PreviousMaintenanceDate] = @PreviousMaintenanceDate,
		[NextMaintenanceDate] = @NextMaintenanceDate,
		[PreviousReplacementDate] = @PreviousReplacementDate,
		[NextReplacementDate] = @NextReplacementDate,
		[PreviousPaintingDate] = @PreviousPaintingDate,
		[NextPaintingDate] = @NextPaintingDate,
		[LastFiller] = @LastFiller,
		[LastFillerSite] = @LastFillerSite,
		[PreviousFillingDate] = @PreviousFillingDate
	WHERE
		[Id] = @Id


	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesUpdate Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesUpdate Error on Creation'
GO




/****** Object:  StoredProcedure [proc_BottlesInsert]    Script Date: 11/06/2008 15:26:43 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesInsert]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesInsert];
GO

CREATE PROCEDURE [proc_BottlesInsert]
(
	@Id uniqueidentifier,
	@Uid bigint,
	@Type int,
	@Weight float,
	@Manufacturer nvarchar(8),
	@ManufacturingDate datetime,
	@Owner nvarchar(16),
	@OwnerSite nvarchar(8),
	@MinPressure float,
	@MaxPressure float,
	@PreviousRejectingDate datetime,
	@NextRejectingDate datetime,
	@PreviousMaintenanceDate datetime,
	@NextMaintenanceDate datetime,
	@PreviousReplacementDate datetime,
	@NextReplacementDate datetime,
	@PreviousPaintingDate datetime,
	@NextPaintingDate datetime,
	@LastFiller nvarchar(16) = NULL,
	@LastFillerSite nvarchar(8) = NULL,
	@PreviousFillingDate datetime = NULL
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
	INTO [Bottles]
	(
		[Id],
		[Uid],
		[Type],
		[Weight],
		[Manufacturer],
		[ManufacturingDate],
		[Owner],
		[OwnerSite],
		[MinPressure],
		[MaxPressure],
		[PreviousRejectingDate],
		[NextRejectingDate],
		[PreviousMaintenanceDate],
		[NextMaintenanceDate],
		[PreviousReplacementDate],
		[NextReplacementDate],
		[PreviousPaintingDate],
		[NextPaintingDate],
		[LastFiller],
		[LastFillerSite],
		[PreviousFillingDate]
	)
	VALUES
	(
		@Id,
		@Uid,
		@Type,
		@Weight,
		@Manufacturer,
		@ManufacturingDate,
		@Owner,
		@OwnerSite,
		@MinPressure,
		@MaxPressure,
		@PreviousRejectingDate,
		@NextRejectingDate,
		@PreviousMaintenanceDate,
		@NextMaintenanceDate,
		@PreviousReplacementDate,
		@NextReplacementDate,
		@PreviousPaintingDate,
		@NextPaintingDate,
		@LastFiller,
		@LastFillerSite,
		@PreviousFillingDate
	)

	SET @Err = @@Error


	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesInsert Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesInsert Error on Creation'
GO

/****** Object:  StoredProcedure [proc_BottlesDelete]    Script Date: 11/06/2008 15:26:43 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesDelete]') AND OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesDelete];
GO

CREATE PROCEDURE [proc_BottlesDelete]
(
	@Id uniqueidentifier
)
AS
BEGIN

	SET NOCOUNT OFF
	DECLARE @Err int

	DELETE
	FROM [Bottles]
	WHERE
		[Id] = @Id
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesDelete Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesDelete Error on Creation'
GO
