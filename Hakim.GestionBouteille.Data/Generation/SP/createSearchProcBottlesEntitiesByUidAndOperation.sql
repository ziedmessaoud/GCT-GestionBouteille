
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [proc_BottlesEntitiesSearchUidAndOperation]    Script Date: 06/12/2007 13:28:51 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesEntitiesSearchByUidAndOperation]') AND 
   OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesEntitiesSearchByUidAndOperation];
GO

CREATE PROCEDURE [proc_BottlesEntitiesSearchByUidAndOperation]
(	   
  @Command int, 
  @Uid bigint  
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
          (@Command = NULL or @Command = 0 or [Command] = @Command) and   
         (@Uid = NULL or @Uid = 0  or [Uid] = @Uid)         
          
)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesEntitiesSearchByUidAndOperation Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesEntitiesSearchByUidAndOperation Error on Creation'
GO
