CREATE PROCEDURE usp_GetProducts
	@PageNumber INT, 
	@PageSize INT
AS 
BEGIN 
	SELECT * FROM Product p
	ORDER BY p.CreatedAt 
	OFFSET (@PageNumber -1 ) * @PageSize ROWS 
	FETCH NEXT @PageSize ROWS ONLY;
END;