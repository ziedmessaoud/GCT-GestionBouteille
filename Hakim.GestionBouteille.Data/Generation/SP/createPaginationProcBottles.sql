
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [proc_BottlesPagination]    Script Date: 06/12/2007 13:28:51 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesPagination]') AND 
   OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesPagination];
GO
CREATE PROCEDURE [proc_BottlesPagination]
(
	@Id uniqueidentifier
)

AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

SELECT TOP 10 * FROM [Bottles]

	
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesPagination Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesPagination Error on Creation'
GO
