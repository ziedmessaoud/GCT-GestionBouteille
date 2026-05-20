
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [proc_BottlesDisplay]    Script Date: 06/12/2007 13:28:51 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesDisplay]') AND 
   OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesDisplay];
GO
CREATE PROCEDURE [proc_BottlesDisplay]

(
	@Id uniqueidentifier
)

AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int



SELECT TOP 10 * FROM [Bottles] WHERE
Id NOT IN (SELECT TOP 10
Id FROM [Bottles])






	
	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesDisplay'
ELSE PRINT 'Procedure Creation: proc_BottlesDisplay.sql Error on Creation'
GO
