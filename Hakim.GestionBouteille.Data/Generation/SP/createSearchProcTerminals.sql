
USE [GestionBouteille]
GO

/****** Object:  StoredProcedure [proc_TerminalsSearch]    Script Date: 06/12/2007 13:28:51 ******/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = OBJECT_ID(N'[proc_TerminalsSearch]') AND 
   OBJECTPROPERTY(id,N'IsProcedure') = 1)
    DROP PROCEDURE [proc_TerminalsSearch];
GO

CREATE PROCEDURE [proc_TerminalsSearch]
(
	@Name nvarchar(50),
	@Code nvarchar(50)
)
AS
BEGIN
	SET NOCOUNT ON
	DECLARE @Err int

	SELECT
		[Id],
		[Name],
		[Code],
        [Ip],
        [Port]
	
	FROM [Terminals]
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
IF (@@Error = 0) PRINT 'Procedure Creation: proc_TerminalsSearch Succeeded'
ELSE PRINT 'Procedure Creation: proc_TerminalsSearch Error on Creation'
GO
