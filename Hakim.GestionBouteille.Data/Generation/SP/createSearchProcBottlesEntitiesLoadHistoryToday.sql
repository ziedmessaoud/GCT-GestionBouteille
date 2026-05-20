
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [proc_BottlesEntitiesLoadHistoryToday]    Script Date: 06/12/2007 13:28:51 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesEntitiesLoadHistoryToday]') AND 
   OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesEntitiesLoadHistoryToday];
GO

CREATE PROCEDURE [proc_BottlesEntitiesLoadHistoryToday]
(
  @CurrentDate datetime=NULL,
  @Command int,
 @OwnerSite nvarchar(8)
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
		(
          Cast(Floor(cast([CurrentDate] as Decimal(12, 5))) as DateTime) = @CurrentDate  and
          (@Command = NULL or @Command = 0 or [Command] = @Command) and
            (@OwnerSite = '' or @OwnerSite = NULL or [OwnerSite] Like (N'%' + @OwnerSite + N'%') )

)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesEntitiesLoadHistoryToday Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesEntitiesLoadHistoryToday Error on Creation'
GO
