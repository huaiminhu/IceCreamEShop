CREATE PROCEDURE usp_GetOrderByPhoneNumber
	@PhoneNumber VARCHAR(50)
AS
BEGIN
	SELECT oi.OrderInfoId, 
				oi.PaymentAmount, 
				ua.UserName 
	FROM OrderInfo oi 
	LEFT JOIN UserAccount ua ON oi.UserAccountId = ua.UserAccountId
	WHERE oi.PaymentStatus = 0 
	AND ua.PhoneNumber = @PhoneNumber;
END;