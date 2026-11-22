CREATE PROCEDURE usp_CancelOrder 
	@OrderId INT
AS
BEGIN
	BEGIN TRY
		BEGIN TRANSACTION;

		IF EXISTS (SELECT 1 FROM OrderInfo WHERE OrderInfoId = @OrderId)
		BEGIN
			UPDATE p
			SET p.Quantity = p.Quantity + oi.Quantity
			, p.UpdatedAt = GETDATE() 
			FROM OrderItem oi  
			LEFT JOIN Product p
			ON oi.ProductId = p.ProductId
			WHERE oi.OrderInfoId = @OrderId;

			DELETE FROM OrderItem
			WHERE OrderInfoId = @OrderId;

			DELETE FROM OrderInfo
			WHERE OrderInfoId = @OrderId;
		END

		COMMIT TRANSACTION;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
		BEGIN
			ROLLBACK TRANSACTION;
		END;
		THROW;
	END CATCH
END