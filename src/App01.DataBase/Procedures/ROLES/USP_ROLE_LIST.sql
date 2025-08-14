CREATE PROCEDURE [dbo].[USP_ROLE_LIST]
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
			SELECT ROL.Id,
				ROL.InternalId,
				ROL.Name,
				ROL.Active,
				ROL.UpdatedAt,
				ROL.CreatedAt,
				ROL.IsSystem
			FROM Roles AS ROL
			WHERE (@SearchTerm IS NULL OR ROL.Name LIKE '%'+@SearchTerm+'%')
			ORDER BY 
				CASE WHEN @SortColumn = 'Id' AND @SortDirection = 'ASC' THEN ROL.Id END,
				CASE WHEN @SortColumn = 'Id' AND @SortDirection = 'DESC' THEN ROL.Id END DESC,
				CASE WHEN @SortColumn = 'Name' AND @SortDirection = 'ASC' THEN ROL.Name END,
				CASE WHEN @SortColumn = 'Name' AND @SortDirection = 'DESC' THEN ROL.Name END DESC,
				CASE WHEN @SortColumn = 'Active' AND @SortDirection = 'ASC' THEN ROL.Active END,
				CASE WHEN @SortColumn = 'Active' AND @SortDirection = 'DESC' THEN ROL.Active END DESC,
				CASE WHEN @SortColumn = 'UpdatedAt' AND @SortDirection = 'ASC' THEN ROL.UpdatedAt END,
				CASE WHEN @SortColumn = 'UpdatedAt' AND @SortDirection = 'DESC' THEN ROL.UpdatedAt END DESC,
				CASE WHEN @SortColumn = 'CreatedAt' AND @SortDirection = 'ASC' THEN ROL.CreatedAt END,
				CASE WHEN @SortColumn = 'CreatedAt' AND @SortDirection = 'DESC' THEN ROL.CreatedAt END DESC,
				CASE WHEN @SortColumn IS NULL THEN ROL.Id END;
		END
	ELSE
		BEGIN
			DECLARE @Offset INT;
			SET @Offset = (@PageNumber - 1) * @PageSize;

			SELECT ROL.Id,
				ROL.InternalId,
				ROL.Name,
				ROL.Active,
				ROL.UpdatedAt,
				ROL.CreatedAt,
				ROL.IsSystem
			FROM Roles AS ROL
			WHERE (@SearchTerm IS NULL OR ROL.Name LIKE '%'+@SearchTerm+'%')
			ORDER BY 
				CASE WHEN @SortColumn = 'Id' AND @SortDirection = 'ASC' THEN ROL.Id END,
				CASE WHEN @SortColumn = 'Id' AND @SortDirection = 'DESC' THEN ROL.Id END DESC,
				CASE WHEN @SortColumn = 'Name' AND @SortDirection = 'ASC' THEN ROL.Name END,
				CASE WHEN @SortColumn = 'Name' AND @SortDirection = 'DESC' THEN ROL.Name END DESC,
				CASE WHEN @SortColumn = 'Active' AND @SortDirection = 'ASC' THEN ROL.Active END,
				CASE WHEN @SortColumn = 'Active' AND @SortDirection = 'DESC' THEN ROL.Active END DESC,
				CASE WHEN @SortColumn = 'UpdatedAt' AND @SortDirection = 'ASC' THEN ROL.UpdatedAt END,
				CASE WHEN @SortColumn = 'UpdatedAt' AND @SortDirection = 'DESC' THEN ROL.UpdatedAt END DESC,
				CASE WHEN @SortColumn = 'CreatedAt' AND @SortDirection = 'ASC' THEN ROL.CreatedAt END,
				CASE WHEN @SortColumn = 'CreatedAt' AND @SortDirection = 'DESC' THEN ROL.CreatedAt END DESC,
				CASE WHEN @SortColumn IS NULL THEN ROL.Id END
			OFFSET @Offset ROWS
			FETCH NEXT @PageSize ROWS ONLY;

		END

	SELECT 
		@TotalRecords = COUNT(1),
		@TotalPages = ISNULL(CAST(CEILING((COUNT(1)*1.0)/@PageSize) AS INT),IIF(COUNT(1)>0,1,0))
	FROM Roles
	WHERE (@SearchTerm IS NULL OR Name LIKE '%'+@SearchTerm+'%');
END