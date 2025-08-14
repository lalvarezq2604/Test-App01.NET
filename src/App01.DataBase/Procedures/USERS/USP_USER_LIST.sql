CREATE PROCEDURE [dbo].[USP_USER_LIST]
(
	@PageSize INT = NULL,
	@PageNumber INT = NULL,
	@SearchTerm NVARCHAR(500) = NULL,
	@SortColumn NVARCHAR(150) = 'Id',
	@SortDirection NVARCHAR(10) = 'ASC',
	@TotalPages INT OUT,
	@TotalRecords INT OUT
)
AS
BEGIN
	IF @PageSize IS NULL OR @PageNumber IS NULL 
		BEGIN
			SELECT USR.Id,
				USR.FirstName,
				USR.LastName,
				USR.UserName,
				USR.Email,
				USR.Phone,
				USR.RoleId,
				ROL.Name as Role,
				USR.Active,
				USR.UpdatedAt,
				USR.CreatedAt
			FROM Users AS USR
			INNER JOIN Roles AS ROL ON  USR.RoleId = ROL.Id
			ORDER BY 
				CASE WHEN @SortColumn = 'Id' AND @SortDirection = 'ASC' THEN USR.Id END,
				CASE WHEN @SortColumn = 'Id' AND @SortDirection = 'DESC' THEN USR.Id END DESC,
				CASE WHEN @SortColumn = 'FirstName' AND @SortDirection = 'ASC' THEN USR.FirstName END,
				CASE WHEN @SortColumn = 'FirstName' AND @SortDirection = 'DESC' THEN USR.FirstName END DESC,
				CASE WHEN @SortColumn = 'LastName' AND @SortDirection = 'ASC' THEN USR.LastName END,
				CASE WHEN @SortColumn = 'LastName' AND @SortDirection = 'DESC' THEN USR.LastName END DESC,
				CASE WHEN @SortColumn = 'UserName' AND @SortDirection = 'ASC' THEN USR.UserName END,
				CASE WHEN @SortColumn = 'UserName' AND @SortDirection = 'DESC' THEN USR.UserName END DESC,
				CASE WHEN @SortColumn = 'Email' AND @SortDirection = 'ASC' THEN USR.Email END,
				CASE WHEN @SortColumn = 'Email' AND @SortDirection = 'DESC' THEN USR.Email END DESC,
				CASE WHEN @SortColumn = 'Phone' AND @SortDirection = 'ASC' THEN USR.Phone END,
				CASE WHEN @SortColumn = 'Phone' AND @SortDirection = 'DESC' THEN USR.Phone END DESC,
				CASE WHEN @SortColumn = 'Active' AND @SortDirection = 'ASC' THEN USR.Active END,
				CASE WHEN @SortColumn = 'Active' AND @SortDirection = 'DESC' THEN USR.Active END DESC,
				CASE WHEN @SortColumn = 'UpdatedAt' AND @SortDirection = 'ASC' THEN USR.UpdatedAt END,
				CASE WHEN @SortColumn = 'UpdatedAt' AND @SortDirection = 'DESC' THEN USR.UpdatedAt END DESC,
				CASE WHEN @SortColumn = 'CreatedAt' AND @SortDirection = 'ASC' THEN USR.CreatedAt END,
				CASE WHEN @SortColumn = 'CreatedAt' AND @SortDirection = 'DESC' THEN USR.CreatedAt END DESC,
				CASE WHEN @SortColumn IS NULL THEN USR.Id END;
		END
	ELSE 
		BEGIN
			DECLARE @Offset INT;
			SET @Offset = (@PageNumber - 1) * @PageSize;

			SELECT USR.Id,
				USR.FirstName,
				USR.LastName,
				USR.UserName,
				USR.Email,
				USR.Phone,
				USR.RoleId,
				ROL.Name as Role,
				USR.Active,
				USR.UpdatedAt,
				USR.CreatedAt
			FROM Users AS USR
			INNER JOIN Roles AS ROL ON  USR.RoleId = ROL.Id
			WHERE (@SearchTerm IS NULL OR CONCAT(USR.FirstName,' ',USR.LastName) LIKE '%'+@SearchTerm+'%')
			ORDER BY 
				CASE WHEN @SortColumn = 'Id' AND @SortDirection = 'ASC' THEN USR.Id END,
				CASE WHEN @SortColumn = 'Id' AND @SortDirection = 'DESC' THEN USR.Id END DESC,
				CASE WHEN @SortColumn = 'FirstName' AND @SortDirection = 'ASC' THEN USR.FirstName END,
				CASE WHEN @SortColumn = 'FirstName' AND @SortDirection = 'DESC' THEN USR.FirstName END DESC,
				CASE WHEN @SortColumn = 'LastName' AND @SortDirection = 'ASC' THEN USR.LastName END,
				CASE WHEN @SortColumn = 'LastName' AND @SortDirection = 'DESC' THEN USR.LastName END DESC,
				CASE WHEN @SortColumn = 'UserName' AND @SortDirection = 'ASC' THEN USR.UserName END,
				CASE WHEN @SortColumn = 'UserName' AND @SortDirection = 'DESC' THEN USR.UserName END DESC,
				CASE WHEN @SortColumn = 'Email' AND @SortDirection = 'ASC' THEN USR.Email END,
				CASE WHEN @SortColumn = 'Email' AND @SortDirection = 'DESC' THEN USR.Email END DESC,
				CASE WHEN @SortColumn = 'Phone' AND @SortDirection = 'ASC' THEN USR.Phone END,
				CASE WHEN @SortColumn = 'Phone' AND @SortDirection = 'DESC' THEN USR.Phone END DESC,
				CASE WHEN @SortColumn = 'Active' AND @SortDirection = 'ASC' THEN USR.Active END,
				CASE WHEN @SortColumn = 'Active' AND @SortDirection = 'DESC' THEN USR.Active END DESC,
				CASE WHEN @SortColumn = 'UpdatedAt' AND @SortDirection = 'ASC' THEN USR.UpdatedAt END,
				CASE WHEN @SortColumn = 'UpdatedAt' AND @SortDirection = 'DESC' THEN USR.UpdatedAt END DESC,
				CASE WHEN @SortColumn = 'CreatedAt' AND @SortDirection = 'ASC' THEN USR.CreatedAt END,
				CASE WHEN @SortColumn = 'CreatedAt' AND @SortDirection = 'DESC' THEN USR.CreatedAt END DESC,
				CASE WHEN @SortColumn IS NULL THEN USR.Id END
			OFFSET @Offset ROWS
			FETCH NEXT @PageSize ROWS ONLY;

		END

		SELECT 
			@TotalRecords = COUNT(1),
			@TotalPages = ISNULL(CAST(CEILING((COUNT(1)*1.0)/@PageSize) AS INT),IIF(COUNT(1)>0,1,0))
		FROM Users AS USR
		WHERE (@SearchTerm IS NULL OR CONCAT(USR.FirstName,' ',USR.LastName) LIKE '%'+@SearchTerm+'%')
END
