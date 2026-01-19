CREATE OR ALTER FUNCTION fn_GetTotalCategoryValue(@CategoryId UNIQUEIDENTIFIER)
RETURNS DECIMAL(18, 2)
AS
BEGIN
    DECLARE @TotalValue DECIMAL(18, 2);
    SELECT @TotalValue = SUM(Price * StockQuantity) 
    FROM Products 
    WHERE CategoryId = @CategoryId;
    RETURN ISNULL(@TotalValue, 0);
END;