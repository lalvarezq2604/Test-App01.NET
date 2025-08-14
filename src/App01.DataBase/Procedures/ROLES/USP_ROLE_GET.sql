CREATE PROCEDURE [dbo].[USP_ROLE_GET]
(
	@RoleId INT
)
AS
BEGIN
	SELECT TOP 1 ROL.Id,
		ROL.InternalId,
		ROL.Name,
		ROL.Active,
		ROL.UpdatedAt,
		ROL.CreatedAt,
		ROL.IsSystem
	FROM Roles AS ROL
	WHERE ROL.Id = @RoleId
	ORDER BY ROL.Id;
END