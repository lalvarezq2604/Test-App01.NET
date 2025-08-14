CREATE PROCEDURE [dbo].[USP_ROLE_DELETE]
(
	@RoleId INT
)
AS
BEGIN
	DECLARE @MessageError NVARCHAR(MAX);
	DECLARE @Error INT = 0;   

	BEGIN TRANSACTION; 
	
	BEGIN TRY

		--VALIDACION SI NO EXISTE ROLE ID
		IF NOT EXISTS (SELECT 1 FROM Roles WHERE Id = @RoleId)
			BEGIN 
				SET @MessageError = CONCAT('El RoleId "',@RoleId,'" no se encuentra registrado.');
				THROW 50002, @MessageError, 1;
			END 

		DELETE FROM Roles 
		WHERE Id = @RoleId;
		

	END TRY
	BEGIN CATCH  
		
		SET @Error = ERROR_NUMBER();
		SET @MessageError = 'Error DB (' + CAST(@Error AS NVARCHAR(10)) + '): ' + ERROR_MESSAGE();

		IF @@TRANCOUNT > 0  
			ROLLBACK TRANSACTION;  

	END CATCH; 

	IF @@TRANCOUNT > 0  
		COMMIT TRANSACTION;

	SELECT @RoleId AS Id, 
		IIF(@Error <> 0, @MessageError, 'OK') AS Message, 
		IIF(@Error <> 0, 0, 1) AS IsSuccess;

END