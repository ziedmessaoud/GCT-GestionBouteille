
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [proc_BottlesEntitiesSearchAll]    Script Date: 06/12/2007 13:28:51 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesEntitiesSearchAll]') AND 
   OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesEntitiesSearchAll];
GO

CREATE PROCEDURE [proc_BottlesEntitiesSearchAll]
(
 @Type int,
 @TypeOn int,
 @Command int,	
 @CommandOn int,
 @OwnerSite nvarchar(8),
 @Manufacturer nvarchar(8)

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
             (@Type = NULL or @TypeOn = 0 or [Type] = @Type) and
               (@Command = NULL or @CommandOn = 0  or [Command] = @Command)and
                (@OwnerSite = '' or @OwnerSite = NULL or [OwnerSite] Like (N'%' + @OwnerSite + N'%') ) and
              (@Manufacturer = '' or @Manufacturer = NULL or [Manufacturer] Like (N'%' + @Manufacturer + N'%') )


            
)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesEntitiesSearchAll Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesEntitiesSearchAll Error on Creation'
GO
