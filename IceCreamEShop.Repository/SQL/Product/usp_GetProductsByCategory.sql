CREATE PROCEDURE usp_GetProductsByCategory
	@Category INT, 
	@PageNumber INT, 
	@PageSize INT
AS
BEGIN
	SELECT * FROM PRODUCT p
	WHERE p.Category = @Category
	ORDER BY p.CreatedAt
	OFFSET (@PageNumber - 1) * @PageSize ROWS
	FETCH NEXT @PageSize ROWS ONLY;
END;