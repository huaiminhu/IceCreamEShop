CREATE PROCEDURE usp_GetOrderItems
	@OrderId INT 
AS 
BEGIN
	SELECT p.ProductId, 
				p.ProductName, 
				p.ProductPrice, 
				p.ProductPicUrl, 
				oi.OrderInfoId, 
				oi.PaymentAmount, 
				oi.PaymentStatus, 
				it.Quantity
	From OrderInfo oi
	LEFT JOIN OrderItem it ON oi.OrderInfoId = it.OrderInfoId
	LEFT JOIN Product p ON it.ProductId = p.ProductId
	WHERE oi.OrderInfoId = @OrderId
END;