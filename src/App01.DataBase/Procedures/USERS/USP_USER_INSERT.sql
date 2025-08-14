CREATE PROCEDURE [dbo].[USP_USER_INSERT]
(
	@FirstName NVARCHAR(250),
	@LastName NVARCHAR(250),
	@UserName NVARCHAR(150),
	@Password NVARCHAR(MAX),
	@Email NVARCHAR(100),
	@Phone NVARCHAR(15) = NULL,
	@RoleId INT,
	@Active BIT,
	@CurrentDate DATETIME
)
AS
BEGIN
	DECLARE @MessageError NVARCHAR(MAX);
	DECLARE @Error INT = 0;  
	DECLARE @UserId INT = 0;

	BEGIN TRANSACTION;  
  
	BEGIN TRY

		INSERT INTO Users (FirstName, LastName, UserName, Password, Email, Phone,RoleId, Active, CreatedAt)
		VALUES (@FirstName, @LastName, @UserName, @Password, @Email, @Phone,@RoleId, @Active, @CurrentDate)

		SET @UserId = SCOPE_IDENTITY();


	END TRY 
	BEGIN CATCH  
		
		SET @Error = ERROR_NUMBER();
		SET @MessageError = 'Error DB (' + CAST(@Error AS NVARCHAR(10)) + '): ' + ERROR_MESSAGE();

		IF @@TRANCOUNT > 0  
			ROLLBACK TRANSACTION;  

	END CATCH; 

	IF @@TRANCOUNT > 0  
		COMMIT TRANSACTION;

	SELECT @UserId AS Id, 
		IIF(@Error <> 0, @MessageError, 'OK') AS Message, 
		IIF(@Error <> 0, 0, 1) AS IsSuccess
END