
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [proc_BottlesSearch]    Script Date: 06/12/2007 13:28:51 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesSearch]') AND 
   OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesSearch];
GO

CREATE PROCEDURE [proc_BottlesSearch]
(
@Type int,
@Manufacturer nvarchar(8),
  @TypeOn int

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
        [PreviousFillingDate]    

	FROM [Bottles]
	WHERE
		(
         (@Type = NULL or @TypeOn = 0 or [Type] = @Type) and
             (@Manufacturer = '' or @Manufacturer = NULL or [Manufacturer] Like (N'%' + @Manufacturer + N'%') ) 
)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesSearch Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesSearch Error on Creation'
GO
