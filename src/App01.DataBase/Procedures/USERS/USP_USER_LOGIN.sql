CREATE PROCEDURE [dbo].[USP_USER_LOGIN]
(
   @UserName NVARCHAR(150),
   @Password NVARCHAR(MAX)
)
AS
BEGIN
	DECLARE @IdUser INT

	IF EXISTS (SELECT TOP 1 Id FROM Users WHERE UserName = @UserName AND Password = @Password and Active = 1)
		BEGIN
			SET @IdUser = (SELECT TOP 1 Id FROM Users WHERE UserName = @UserName AND Password = @Password and Active = 1)
		END
	ELSE 
		BEGIN
			SET @IdUser = 0
		END

	-- Devolvemos el Id del usuario.
	SELECT @IdUser
END

