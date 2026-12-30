-- Login tokens, stock, cancel / return / refund and reports.
-- Run AFTER razorpay_webhook.sql, on the database used by website, admin and API.
-- Take a backup first. Safe to run twice.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
-- 1) App login tokens (only a hash of the token is stored)
IF OBJECT_ID('dbo.App_Token','U') IS NULL
CREATE TABLE dbo.App_Token (
    TokenHash char(64)      NOT NULL PRIMARY KEY,
    UserName  nvarchar(256) NOT NULL,
    ExpiresOn datetime      NOT NULL
);
GO
-- 2) Store settings. Stock check is OFF until product quantities are filled.
IF OBJECT_ID('dbo.Store_Setting','U') IS NULL
BEGIN
    CREATE TABLE dbo.Store_Setting (
        Id         int NOT NULL PRIMARY KEY,
        StockCheck bit NOT NULL,
        ReturnDays int NOT NULL,     -- 0 = returns closed
        LowStock   int NOT NULL
    );
    INSERT dbo.Store_Setting VALUES (1, 0, 7, 5);
END
GO
-- What was taken from stock, so that exactly that comes back on cancel / return
IF OBJECT_ID('dbo.Order_Stock','U') IS NULL
CREATE TABLE dbo.Order_Stock (
    OrderId   int NOT NULL PRIMARY KEY,      -- Order_Basic row
    ProductId int NOT NULL,
    Qty       int NOT NULL
);
GO
IF OBJECT_ID('dbo.Order_Request','U') IS NULL
CREATE TABLE dbo.Order_Request (
    RequestId    int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    OrderGUID    uniqueidentifier NOT NULL,
    UserName     nvarchar(256)  NOT NULL,
    RequestType  nvarchar(10)   NOT NULL,   -- Cancel, Return
    Reason       nvarchar(500)  NOT NULL,
    -- Requested, Rejected, Closed (nothing to pay), RefundPending, Refunding, Refunded, RefundFailed, RefundManual (COD)
    Status       nvarchar(20)   NOT NULL,
    RefundAmount decimal(18,2)  NOT NULL,
    PaymentId    nvarchar(50)   NULL,       -- Razorpay payment, NULL for COD
    RefundId     nvarchar(50)   NULL,
    AdminNote    nvarchar(500)  NULL,
    CreatedOn    datetime       NOT NULL DEFAULT (getdate()),
    UpdatedOn    datetime       NOT NULL DEFAULT (getdate())
);
GO
-- 3) Stock goes down when a cart becomes an order (website, app, COD, Razorpay, webhook: all of them)
IF OBJECT_ID('dbo.trg_Order_Basic_Stock','TR') IS NOT NULL DROP TRIGGER dbo.trg_Order_Basic_Stock;
GO
CREATE TRIGGER dbo.trg_Order_Basic_Stock ON dbo.Order_Basic AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT UPDATE(OrderStatus) RETURN;
    IF NOT EXISTS (SELECT 1 FROM dbo.Store_Setting WHERE Id = 1 AND StockCheck = 1) RETURN;

    DECLARE @sold TABLE (OrderId int PRIMARY KEY, ProductId int, Qty int, PaymentMode nvarchar(100));
    INSERT @sold
    SELECT i.OrderId, i.ProductId, i.QTY, i.PaymentMode
    FROM inserted i INNER JOIN deleted d ON d.OrderId = i.OrderId
    WHERE d.OrderStatus = 'Cart' AND i.OrderStatus = 'Confirmed' AND i.QTY > 0
      AND NOT EXISTS (SELECT 1 FROM dbo.Order_Stock s WHERE s.OrderId = i.OrderId);
    IF NOT EXISTS (SELECT 1 FROM @sold) RETURN;

    UPDATE p SET QTY = ISNULL(p.QTY, 0) - x.Qty
    FROM dbo.Product_Basic p
    INNER JOIN (SELECT ProductId, SUM(Qty) AS Qty FROM @sold GROUP BY ProductId) x ON x.ProductId = p.ProductId;

    -- Cash on delivery is stopped. A paid online order is kept (stock goes below 0 and shows in the report).
    IF EXISTS (SELECT 1 FROM @sold s INNER JOIN dbo.Product_Basic p ON p.ProductId = s.ProductId
               WHERE p.QTY < 0 AND ISNULL(s.PaymentMode, '') <> 'Razorpay')
    BEGIN
        RAISERROR('Not enough stock', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    INSERT dbo.Order_Stock (OrderId, ProductId, Qty) SELECT OrderId, ProductId, Qty FROM @sold;
END
GO
IF OBJECT_ID('dbo.Stock_Restore','P') IS NOT NULL DROP PROCEDURE dbo.Stock_Restore;
GO
CREATE PROCEDURE dbo.Stock_Restore @OrderGUID uniqueidentifier
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE p SET QTY = ISNULL(p.QTY, 0) + x.Qty
    FROM dbo.Product_Basic p
    INNER JOIN (SELECT s.ProductId, SUM(s.Qty) AS Qty FROM dbo.Order_Stock s
                INNER JOIN dbo.Order_Basic o ON o.OrderId = s.OrderId
                WHERE o.OrderGUID = @OrderGUID GROUP BY s.ProductId) x ON x.ProductId = p.ProductId;
    DELETE s FROM dbo.Order_Stock s INNER JOIN dbo.Order_Basic o ON o.OrderId = s.OrderId
    WHERE o.OrderGUID = @OrderGUID;
END
GO
-- First product in the cart with less stock than asked ('' = everything is available)
IF OBJECT_ID('dbo.Stock_Short','FN') IS NOT NULL DROP FUNCTION dbo.Stock_Short;
GO
CREATE FUNCTION dbo.Stock_Short (@OrderGUID uniqueidentifier)
RETURNS nvarchar(300)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.Store_Setting WHERE Id = 1 AND StockCheck = 1) RETURN '';
    RETURN ISNULL((SELECT TOP 1 CONCAT('Only ', CASE WHEN p.QTY > 0 THEN p.QTY ELSE 0 END, ' left in stock: ', p.ProductName)
                   FROM (SELECT ProductId, SUM(QTY) AS Qty FROM dbo.Order_Basic
                         WHERE OrderGUID = @OrderGUID AND OrderStatus = 'Cart' GROUP BY ProductId) c
                   INNER JOIN dbo.Product_Basic p ON p.ProductId = c.ProductId
                   WHERE c.Qty > ISNULL(p.QTY, 0)), '');
END
GO
-- 4) What a customer may do with an order (used by website, app and the procedures below)
IF OBJECT_ID('dbo.Order_Actions','IF') IS NOT NULL DROP FUNCTION dbo.Order_Actions;
GO
CREATE FUNCTION dbo.Order_Actions (@OrderGUID uniqueidentifier)
RETURNS TABLE
AS
RETURN
    SELECT o.UserName, o.PaymentMode, o.PaymentId,
           st.OrderStatus AS DeliveryStatus,
           r.RequestType, r.Status AS RequestStatus, r.RefundAmount, r.AdminNote,
           CAST(CASE WHEN ISNULL(r.Status, 'Rejected') = 'Rejected'
                      AND ISNULL(st.OrderStatus, 'Pending') IN ('Pending', 'Request Cancellation')
                     THEN 1 ELSE 0 END AS bit) AS CanCancel,
           CAST(CASE WHEN r.Status IS NULL
                      AND st.OrderStatus IN ('Delivered', 'Completed')
                      AND DATEDIFF(day, dv.DeliveredOn, GETDATE()) < (SELECT ReturnDays FROM dbo.Store_Setting WHERE Id = 1) + 1
                      AND (SELECT ReturnDays FROM dbo.Store_Setting WHERE Id = 1) > 0
                     THEN 1 ELSE 0 END AS bit) AS CanReturn,
           -- products + GST - coupon. The delivery charge is never refunded.
           CAST(CASE WHEN o.Items - ISNULL(cp.Discount, 0) > 0 THEN o.Items - ISNULL(cp.Discount, 0) ELSE 0 END AS decimal(18,2)) AS Refundable
    FROM (SELECT MAX(UserName) AS UserName, MAX(PaymentMode) AS PaymentMode,
                 MAX(CASE WHEN PaymentMode = 'Razorpay' AND ReferenceID LIKE 'pay[_]%' THEN ReferenceID END) AS PaymentId,
                 SUM(QTY * Price + ISNULL(Tax, 0) + ISNULL(VAT, 0)) AS Items
          FROM dbo.Order_Basic WHERE OrderGUID = @OrderGUID AND OrderStatus = 'Confirmed'
          HAVING COUNT(*) > 0) o
    OUTER APPLY (SELECT TOP 1 s.OrderStatus FROM dbo.Order_Status s INNER JOIN dbo.Order_Basic b ON b.OrderId = s.OrderId
                 WHERE b.OrderGUID = @OrderGUID ORDER BY s.OrderStatusId DESC) st
    OUTER APPLY (SELECT MIN(s.StatusDate) AS DeliveredOn FROM dbo.Order_Status s INNER JOIN dbo.Order_Basic b ON b.OrderId = s.OrderId
                 WHERE b.OrderGUID = @OrderGUID AND s.OrderStatus IN ('Delivered', 'Completed')) dv
    OUTER APPLY (SELECT TOP 1 DiscountAmount AS Discount FROM dbo.CouponUsage
                 WHERE OrderId = CONVERT(nvarchar(36), @OrderGUID) ORDER BY UsageId DESC) cp
    OUTER APPLY (SELECT TOP 1 RequestType, Status, RefundAmount, AdminNote FROM dbo.Order_Request
                 WHERE OrderGUID = @OrderGUID ORDER BY RequestId DESC) r;
GO
IF OBJECT_ID('dbo.Order_SetStatus','P') IS NOT NULL DROP PROCEDURE dbo.Order_SetStatus;
GO
CREATE PROCEDURE dbo.Order_SetStatus @OrderGUID uniqueidentifier, @Status nvarchar(50), @Remarks nvarchar(1000), @By nvarchar(256)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Order_Status (OrderId, OrderStatus, StatusDate, Remarks, Insertby)
    SELECT OrderId, @Status, GETDATE(), @Remarks, @By FROM dbo.Order_Basic
    WHERE OrderGUID = @OrderGUID AND OrderStatus = 'Confirmed';
    UPDATE dbo.Order_Basic SET LastOrderStatus = @Status WHERE OrderGUID = @OrderGUID AND OrderStatus = 'Confirmed';
END
GO
-- Cancel. @UserName = NULL means the admin is cancelling. Result: OK, NotAllowed
IF OBJECT_ID('dbo.Order_Cancel','P') IS NOT NULL DROP PROCEDURE dbo.Order_Cancel;
GO
CREATE PROCEDURE dbo.Order_Cancel @OrderGUID uniqueidentifier, @UserName nvarchar(256) = NULL, @Reason nvarchar(500) = ''
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @owner nvarchar(256), @payment nvarchar(50), @status nvarchar(50), @request nvarchar(20),
            @can bit, @amount decimal(18,2), @id int, @mode nvarchar(100), @lock nvarchar(60) = CONCAT('order-', @OrderGUID);
    BEGIN TRAN;
    EXEC sp_getapplock @Resource = @lock, @LockMode = 'Exclusive';

    SELECT @owner = UserName, @payment = PaymentId, @status = DeliveryStatus, @request = RequestStatus,
           @can = CanCancel, @amount = Refundable, @mode = ISNULL(PaymentMode, '')
    FROM dbo.Order_Actions(@OrderGUID);

    IF @owner IS NULL
       OR (@UserName IS NOT NULL AND (@UserName <> @owner OR @can = 0))
       OR (@UserName IS NULL AND (ISNULL(@request, 'Rejected') <> 'Rejected'
                                  OR ISNULL(@status, '') IN ('Cancelled', 'Delivered', 'Completed', 'Returned')))
    BEGIN
        COMMIT;
        SELECT 'NotAllowed' AS Result, 0 AS RequestId;
        RETURN;
    END

    INSERT dbo.Order_Request (OrderGUID, UserName, RequestType, Reason, Status, RefundAmount, PaymentId)
    VALUES (@OrderGUID, @owner, 'Cancel', ISNULL(@Reason, ''),
            -- Cash on delivery: nothing was paid. Paid some other way (old orders): the store pays by hand.
            CASE WHEN @amount <= 0 OR @mode IN ('COD', 'Cash On Delivery') THEN 'Closed'
                 WHEN @payment IS NULL THEN 'RefundManual' ELSE 'RefundPending' END,
            CASE WHEN @mode IN ('COD', 'Cash On Delivery') THEN 0 ELSE @amount END, @payment);
    SET @id = SCOPE_IDENTITY();

    EXEC dbo.Order_SetStatus @OrderGUID, 'Cancelled', @Reason, @UserName;
    EXEC dbo.Stock_Restore @OrderGUID;
    COMMIT;
    SELECT 'OK' AS Result, @id AS RequestId;
END
GO
-- Return request by the customer; the admin decides
IF OBJECT_ID('dbo.Order_Return','P') IS NOT NULL DROP PROCEDURE dbo.Order_Return;
GO
CREATE PROCEDURE dbo.Order_Return @OrderGUID uniqueidentifier, @UserName nvarchar(256), @Reason nvarchar(500)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @owner nvarchar(256), @payment nvarchar(50), @can bit, @amount decimal(18,2), @id int,
            @lock nvarchar(60) = CONCAT('order-', @OrderGUID);
    BEGIN TRAN;
    EXEC sp_getapplock @Resource = @lock, @LockMode = 'Exclusive';

    SELECT @owner = UserName, @payment = PaymentId, @can = CanReturn, @amount = Refundable
    FROM dbo.Order_Actions(@OrderGUID);

    IF @owner IS NULL OR @owner <> @UserName OR @can = 0
    BEGIN
        COMMIT;
        SELECT 'NotAllowed' AS Result, 0 AS RequestId;
        RETURN;
    END

    INSERT dbo.Order_Request (OrderGUID, UserName, RequestType, Reason, Status, RefundAmount, PaymentId)
    VALUES (@OrderGUID, @owner, 'Return', ISNULL(@Reason, ''), 'Requested', @amount, @payment);
    SET @id = SCOPE_IDENTITY();

    EXEC dbo.Order_SetStatus @OrderGUID, 'Return Requested', @Reason, @UserName;
    COMMIT;
    SELECT 'OK' AS Result, @id AS RequestId;
END
GO
IF OBJECT_ID('dbo.Order_ReturnDecision','P') IS NOT NULL DROP PROCEDURE dbo.Order_ReturnDecision;
GO
CREATE PROCEDURE dbo.Order_ReturnDecision @RequestId int, @Approve bit, @Restock bit, @Note nvarchar(500)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @guid uniqueidentifier, @payment nvarchar(50), @status nvarchar(20);
    BEGIN TRAN;
    SELECT @guid = OrderGUID, @payment = PaymentId, @status = Status
    FROM dbo.Order_Request WITH (UPDLOCK, HOLDLOCK) WHERE RequestId = @RequestId AND RequestType = 'Return';

    IF @status IS NULL OR @status <> 'Requested'
    BEGIN
        COMMIT;
        SELECT 'NotAllowed' AS Result;
        RETURN;
    END

    IF @Approve = 1
    BEGIN
        UPDATE dbo.Order_Request
        SET Status = CASE WHEN RefundAmount <= 0 THEN 'Closed' WHEN @payment IS NULL THEN 'RefundManual' ELSE 'RefundPending' END,
            AdminNote = @Note, UpdatedOn = GETDATE()
        WHERE RequestId = @RequestId;
        EXEC dbo.Order_SetStatus @guid, 'Returned', @Note, 'admin';
        IF @Restock = 1 EXEC dbo.Stock_Restore @guid;
    END
    ELSE
    BEGIN
        UPDATE dbo.Order_Request SET Status = 'Rejected', AdminNote = @Note, UpdatedOn = GETDATE() WHERE RequestId = @RequestId;
        EXEC dbo.Order_SetStatus @guid, 'Delivered', @Note, 'admin';
    END
    COMMIT;
    SELECT 'OK' AS Result;
END
GO
-- 5) Refund: only one caller at a time may talk to Razorpay for a request
IF OBJECT_ID('dbo.Refund_Claim','P') IS NOT NULL DROP PROCEDURE dbo.Refund_Claim;
GO
CREATE PROCEDURE dbo.Refund_Claim @RequestId int
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Order_Request SET Status = 'Refunding', UpdatedOn = GETDATE()
    OUTPUT inserted.PaymentId, CAST(inserted.RefundAmount * 100 AS bigint) AS AmountPaise
    WHERE RequestId = @RequestId AND PaymentId IS NOT NULL
      AND (Status IN ('RefundPending', 'RefundFailed')
           OR (Status = 'Refunding' AND UpdatedOn < DATEADD(minute, -2, GETDATE())));
END
GO
