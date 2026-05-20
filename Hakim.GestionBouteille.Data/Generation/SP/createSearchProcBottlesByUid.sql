
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [proc_BottlesSearchUid1]    Script Date: 06/12/2007 13:28:51 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesSearchByUid]') AND 
   OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesSearchByUid];
GO

CREATE PROCEDURE [proc_BottlesSearchByUid]
(	
   @Uid nvarchar(100)
   
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Uid],
		[Type],
		[Manufacturer],
        [Owner],
		[OwnerSite],
		[Weight],
        [LastFiller],
        [LastFillerSite],
        [MaxPressure],
        [MinPressure],
		[ManufacturingDate],
		[PreviousRejectingDate],
        [PreviousPaintingDate],
        [PreviousMaintenanceDate],
        [PreviousReplacementDate],
        [NextRejectingDate],
        [NextPaintingDate],
        [NextMaintenanceDate],
        [NextReplacementDate],
        [PreviousFillingDate],
        [ControlResult]
      

	FROM [Bottles]
	WHERE
		(
         (@Uid = '' or @Uid = NULL or [Uid] Like (N'%' + @Uid + N'%') )
          
          
)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesSearchByUid Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesSearchByUid Error on Creation'
GO
