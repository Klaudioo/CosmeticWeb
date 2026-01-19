CREATE TRIGGER trg_CheckStockBeforeOrder
ON Products
AFTER UPDATE
AS
BEGIN
    IF EXISTS (SELECT 1 FROM inserted WHERE StockQuantity < 0)
    BEGIN
        PRINT 'Kujdes: Stoku nuk mund të jetë negativ!';
        -- Këtu mund të shtohet logjikë më komplekse më vonë
    END
END;