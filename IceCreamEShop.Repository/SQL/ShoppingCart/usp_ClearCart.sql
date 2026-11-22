CREATE PROCEDURE usp_ClearCart
	@AccountId INT
AS 
BEGIN 
	BEGIN TRANSACTION 
		BEGIN TRY
				DECLARE @CartId INT;

				SELECT @CartId = ShoppingCartId FROM ShoppingCart
				WHERE UserAccountId = @AccountId;

				DELETE FROM CartItem WHERE ShoppingCartId = @CartId;

				DELETE FROM ShoppingCart WHERE ShoppingCartId = @CartId;

				COMMIT TRANSACTION;
		END TRY
		BEGIN CATCH
			IF @@TRANCOUNT > 0
			BEGIN 
				ROLLBACK TRANSACTION;
			END; 
			THROW;
		END CATCH 
END;