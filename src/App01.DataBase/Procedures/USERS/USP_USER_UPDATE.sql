CREATE PROCEDURE [dbo].[USP_USER_UPDATE]
(
	@UserId INT,
	@FirstName NVARCHAR(250),
	@LastName NVARCHAR(250),
	@UserName NVARCHAR(150),
	@Email NVARCHAR(100),
	@Phone NVARCHAR(15) = NULL,
	@RoleId INT,
	@Active BIT,
	@CurrentDate DATETIME
)
AS
BEGIN
	DECLARE @MessageError NVARCHAR(MAX);
	DECLARE @Error INT;

	BEGIN TRANSACTION;  
  
	BEGIN TRY

		--VALIDACION SI EXISTE USER ID
		IF NOT EXISTS (SELECT 1 FROM Users WHERE Id = @UserId)
			BEGIN 
				SET @MessageError = CONCAT('El UserId "',@UserId,'" no se encuentra registrado.');
				THROW 50002, @MessageError, 1;
			END

		UPDATE Users 
		SET FirstName = @FirstName,
			LastName = @LastName,
			UserName = @UserName,
			Email = @Email,
			Phone = @Phone,
			RoleId = @RoleId,
			Active = @Active,
			UpdatedAt = @CurrentDate
		WHERE Id = @UserId;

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
		IIF(@Error <> 0, 0, 1) AS IsSuccess;
END
