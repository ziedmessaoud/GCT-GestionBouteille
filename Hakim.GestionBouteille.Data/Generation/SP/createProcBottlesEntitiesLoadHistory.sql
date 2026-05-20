
USE [GestionBouteille]
GO

IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesEntitiesLoadHistory]') AND 
   OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesEntitiesLoadHistory];
GO

CREATE PROCEDURE [proc_BottlesEntitiesLoadHistory]
(

 @Command int,
 @Type int,
 @OwnerSite nvarchar(8),
 @Manufacturer nvarchar(8),
 @BeginDate datetime=NULL,
 @FinalDate datetime=NULL,
 @BeginDateOn int,
 @FinalDateOn int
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
		(@Command = NULL or @Command = 0 or [Command] = @Command) and
        (@Type = NULL or @Type = 0 or [Type] = @Type) and
        (@OwnerSite = NULL or @OwnerSite = '' or [OwnerSite] = @OwnerSite) and
		(@Manufacturer = NULL or @Manufacturer = '' or [Manufacturer] = @Manufacturer) and
		(@BeginDate = NULL or @BeginDateOn = 0 or [CurrentDate] >= @BeginDate) and
        (@FinalDate = NULL or @FinalDateOn = 0 or [CurrentDate] <= @FinalDate)

  
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesEntitiesLoadHistory Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesEntitiesLoadHistory Error on Creation'
GO
