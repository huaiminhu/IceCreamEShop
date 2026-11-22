CREATE PROCEDURE usp_GetCartItems 
	@AccountId INT 
AS
BEGIN 

	DECLARE @CartId INT;

	SELECT @CartId = ShoppingCartId 
	FROM ShoppingCart 
	WHERE UserAccountId = @AccountId;

	SELECT 
		p.ProductId, 
		p.ProductName, 
		p.ProductPicUrl, 
		p.ProductPrice, 
		ci.Quantity 
	FROM CartItem ci 
	LEFT JOIN Product p ON ci.ProductId = p.ProductId 
	WHERE ci.ShoppingCartId = @CartId; 

END;