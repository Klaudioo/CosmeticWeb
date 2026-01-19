CREATE PROCEDURE sp_GetLowStockProducts
    @Threshold INT
AS
BEGIN
    SELECT * FROM Products 
    WHERE StockQuantity < @Threshold
    ORDER BY StockQuantity ASC;
END;