CREATE PROCEDURE usp_GetProducts
	@Category INT = NULL, 
	@PageNumber INT, 
	@PageSize INT, 
	@TotalCount INT OUTPUT
AS 
BEGIN 
	IF(@Category IS NOT NULL)
	BEGIN 

		SELECT @TotalCount = COUNT(*) FROM Product 
		WHERE Category = @Category;

		SELECT * FROM Product p 
		WHERE p.Category = @Category
		ORDER BY p.CreatedAt 
		OFFSET (@PageNumber -1 ) * @PageSize ROWS 
		FETCH NEXT @PageSize ROWS ONLY;

	END 
	ELSE 
	BEGIN

		SELECT @TotalCount = COUNT(*) FROM Product;

		SELECT * FROM Product p 
		ORDER BY p.CreatedAt 
		OFFSET (@PageNumber -1 ) * @PageSize ROWS 
		FETCH NEXT @PageSize ROWS ONLY;

	END
END;