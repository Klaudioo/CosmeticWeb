CREATE TABLE OrderStatusLogs (
    LogId INT PRIMARY KEY IDENTITY(1,1),
    OrderId UNIQUEIDENTIFIER,
    OldStatus NVARCHAR(50),
    NewStatus NVARCHAR(50),
    ChangeDate DATETIME DEFAULT GETDATE()
);

GO

CREATE TRIGGER trg_TrackOrderStatusChange
ON Orders
AFTER UPDATE
AS
BEGIN
    IF UPDATE(Status)
    BEGIN
        INSERT INTO OrderStatusLogs (OrderId, OldStatus, NewStatus)
        SELECT i.Id, d.Status, i.Status
        FROM inserted i
        JOIN deleted d ON i.Id = d.Id;
    END
END;