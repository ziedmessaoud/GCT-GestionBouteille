
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [ProcBottlesEntitiesAll]    Script Date: 06/12/2007 13:28:51 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[ProcBottlesEntitiesAll]') AND 
   OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [ProcBottlesEntitiesAll];
GO

CREATE PROCEDURE [ProcBottlesEntitiesAll]

AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

	SELECT *
		

	FROM [BottlesEntities]
	
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: ProcBottlesEntitiesAll Succeeded'
ELSE PRINT 'Procedure Creation: ProcBottlesEntitiesAll Error on Creation'
GO
