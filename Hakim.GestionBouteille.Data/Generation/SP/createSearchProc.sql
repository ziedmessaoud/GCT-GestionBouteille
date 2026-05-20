
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [proc_ManufacturersSearch]    Script Date: 06/12/2007 13:28:51 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_ManufacturersSearch]') AND 
   OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_ManufacturersSearch];
GO

CREATE PROCEDURE [proc_ManufacturersSearch]
(
	@Name nvarchar(100),
	@Code nvarchar(8)
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Name],
		[Code],
		[Address]
	FROM [Manufacturers]
	WHERE
		(
           (@Name = '' or @Name = NULL or [Name] Like (N'%' + @Name + N'%') ) and
           (@Code = '' or @Code = NULL or [Code] Like (N'%' + @Code + N'%') )
          
)

	SET @Err = @@Error

	RETURN @Err
END
GO


-- Display the status of Proc creation
IF (@@Error = 0) PRINT 'Procedure Creation: proc_ManufacturersSearch Succeeded'
ELSE PRINT 'Procedure Creation: proc_ManufacturersSearch Error on Creation'
GO
