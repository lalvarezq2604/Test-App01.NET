CREATE PROCEDURE [dbo].[USP_ROLE_UPDATE]
(
	@RoleId INT,
	@Name NVARCHAR(250),
	@InternalId NVARCHAR(10),
    @Active BIT = 0,
	@IsSystem BIT = 0,
	@CurrentDate DATETIME
)
AS
BEGIN
	DECLARE @MessageError NVARCHAR(MAX);
	DECLARE @Error SMALLINT;

	BEGIN TRANSACTION;  
  
	BEGIN TRY

		--VALIDACION DE PARAMETRO NAME
		IF @Name IS NULL
			BEGIN 
				SET @MessageError = 'El parámetro Name es requerido.';
				THROW 50001, @MessageError, 1;
			END 

		--VALIDACION SI EXISTE ROLE ID
		IF NOT EXISTS (SELECT 1 FROM Roles WHERE Id = @RoleId)
			BEGIN 
				SET @MessageError = CONCAT('El RoleId "',@RoleId,'" no se encuentra registrado.');
				THROW 50003, @MessageError, 1;
			END

		UPDATE Roles 
		SET Name = @Name,
		  Active = @Active,
		  IsSystem = @IsSystem,
		  InternalId = @InternalId,
		  UpdatedAt = @CurrentDate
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
