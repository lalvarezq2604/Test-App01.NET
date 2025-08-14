CREATE PROCEDURE [dbo].[USP_USER_GET]
(
    @UserId INT
)
AS
BEGIN
    SELECT TOP 1 USR.Id,
		USR.FirstName,
		USR.LastName,
		USR.UserName,
		USR.Email,
		USR.Phone,
		USR.UpdatedAt,
		USR.CreatedAt,
		USR.RoleId,
		R.Name AS Role,
		USR.Active
	FROM Users AS USR
	INNER JOIN Roles AS R ON USR.RoleId = R.Id
	WHERE USR.id = @UserId

END
