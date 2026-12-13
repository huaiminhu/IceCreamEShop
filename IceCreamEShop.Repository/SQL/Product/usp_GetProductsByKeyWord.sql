CREATE PROCEDURE usp_GetProductsByKeyWord
	@Keyword NVARCHAR(50), 
	@PageNumber INT, 
	@PageSize INT
AS
BEGIN
	SELECT * FROM PRODUCT p
	WHERE p.ProductName LIKE '%' + @Keyword +'%'
	ORDER BY p.CreatedAt
	OFFSET (@PageNumber - 1) * @PageSize ROWS
	FETCH NEXT @PageSize ROWS ONLY;
END;