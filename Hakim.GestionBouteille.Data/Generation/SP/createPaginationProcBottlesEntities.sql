
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [proc_BottlesEntitiesPagination]    Script Date: 06/12/2007 13:28:51 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesEntitiesPagination]') AND 
   OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesEntitiesPagination];
GO
CREATE PROCEDURE [proc_BottlesEntitiesPagination]
(
	@Id uniqueidentifier
)

AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

SELECT TOP 10 * FROM [BottlesEntities]


	
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesEntitiesPagination Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesEntitiesPagination Error on Creation'
GO
