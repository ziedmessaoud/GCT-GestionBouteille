
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [proc_BottlesTypesSearch]    Script Date: 06/12/2007 13:28:51 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_BottlesTypesSearch]') AND 
   OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_BottlesTypesSearch];
GO

CREATE PROCEDURE [proc_BottlesTypesSearch]
(
	@Name nvarchar(50),
	@Code int
   
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Name],
		[Code]
		
	FROM [BottlesTypes]
	WHERE
		(
           (@Name = '' or @Name = NULL or [Name] Like (N'%' + @Name + N'%') or [Name] = @Name ) and
         
              (@Code = 0  or [Code] = @Code ) 
          
)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_BottlesTypes Succeeded'
ELSE PRINT 'Procedure Creation: proc_BottlesTypesSearch Error on Creation'
GO
