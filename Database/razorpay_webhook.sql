-- Razorpay webhook. Run AFTER razorpay_gst.sql. Safe to run twice.

-- One description of a cart, used to check that it did not change between payment start and payment
IF OBJECT_ID('dbo.Razorpay_CartKey','FN') IS NOT NULL DROP FUNCTION dbo.Razorpay_CartKey;
GO
CREATE FUNCTION dbo.Razorpay_CartKey (@guid uniqueidentifier)
RETURNS nvarchar(max)
AS
BEGIN
    RETURN ISNULL(STUFF((SELECT ';' + CONCAT(OrderId, ':', QTY, ':', Price, ':', ISNULL(Tax, 0), ':', ISNULL(DeliveryFees, 0))
                         FROM dbo.Order_Basic WHERE OrderGUID = @guid AND OrderStatus = 'Cart'
                         ORDER BY OrderId FOR XML PATH('')), 1, 1, ''), '');
END
GO
-- The only place where an online payment turns a cart into an order (website, app and webhook all use it)
IF OBJECT_ID('dbo.Razorpay_Confirm','P') IS NOT NULL DROP PROCEDURE dbo.Razorpay_Confirm;
GO
CREATE PROCEDURE dbo.Razorpay_Confirm
    @RazorpayOrderId nvarchar(50),
    @PaymentId nvarchar(50),
    @AmountPaise bigint = NULL,          -- sent by the webhook
    @OrderGUID nvarchar(50) = NULL,      -- sent by the app
    @UserName nvarchar(256) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @order nvarchar(50), @user nvarchar(256), @paise bigint, @key nvarchar(max), @code nvarchar(30),
            @discount decimal(18,2), @status nvarchar(20), @guid uniqueidentifier, @coupon int;

    BEGIN TRAN;
    SELECT @order = OrderGUID, @user = UserName, @paise = AmountPaise, @key = CartKey,
           @code = CouponCode, @discount = Discount, @status = Status
    FROM dbo.Razorpay_Payment WITH (UPDLOCK, HOLDLOCK)
    WHERE RazorpayOrderId = @RazorpayOrderId;

    IF @order IS NULL OR (@OrderGUID IS NOT NULL AND @OrderGUID <> @order)
                      OR (@UserName IS NOT NULL AND @UserName <> @user)
    BEGIN
        COMMIT;
        SELECT 'Unknown' AS Result, '' AS OrderGUID;
        RETURN;
    END
    IF @status <> 'Created'
    BEGIN
        COMMIT;
        SELECT CASE WHEN @status = 'Paid' THEN 'Already' ELSE 'Review' END AS Result, @order AS OrderGUID;
        RETURN;
    END

    SET @guid = CONVERT(uniqueidentifier, @order);
    IF (@AmountPaise IS NOT NULL AND @AmountPaise <> @paise) OR dbo.Razorpay_CartKey(@guid) <> @key
    BEGIN
        -- money received but the cart is different: check by hand or refund
        UPDATE dbo.Razorpay_Payment SET Status = 'Review', PaymentId = @PaymentId WHERE RazorpayOrderId = @RazorpayOrderId;
        COMMIT;
        SELECT 'Review' AS Result, @order AS OrderGUID;
        RETURN;
    END

    -- app orders keep the delivery charge in Order_Shipping until now (the website already set it)
    IF (SELECT ISNULL(SUM(DeliveryFees), 0) FROM dbo.Order_Basic WHERE OrderGUID = @guid AND OrderStatus = 'Cart') = 0
        UPDATE dbo.Order_Basic
        SET DeliveryFees = ISNULL((SELECT TOP 1 Delivery_Charge FROM dbo.Order_Shipping
                                   WHERE OrderGUID = @guid ORDER BY ShippingId DESC), 0)
        WHERE OrderId = (SELECT MIN(OrderId) FROM dbo.Order_Basic WHERE OrderGUID = @guid AND OrderStatus = 'Cart');

    UPDATE dbo.Order_Basic
    SET OrderStatus = 'Confirmed', PaymentMode = 'Razorpay', ReferenceID = @PaymentId, PaymentDate = GETDATE(), UserName = @user
    WHERE OrderGUID = @guid AND OrderStatus = 'Cart';

    IF @code <> ''
    BEGIN
        SELECT @coupon = CouponId FROM dbo.Coupons WHERE Code = @code;
        IF @coupon IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.CouponUsage WHERE OrderId = @order)
        BEGIN
            UPDATE dbo.Coupons SET UsedCount = UsedCount + 1 WHERE CouponId = @coupon;
            INSERT dbo.CouponUsage (CouponId, OrderId, UserName, DiscountAmount) VALUES (@coupon, @order, @user, @discount);
        END
        UPDATE dbo.Order_Shipping SET Coupon_Code = @code, Discount_Amount = @discount
        WHERE ShippingId = (SELECT MAX(ShippingId) FROM dbo.Order_Shipping WHERE OrderGUID = @guid);
    END

    UPDATE dbo.Razorpay_Payment SET Status = 'Paid', PaymentId = @PaymentId WHERE RazorpayOrderId = @RazorpayOrderId;
    COMMIT;
    SELECT 'Confirmed' AS Result, @order AS OrderGUID;
END
GO
ALTER PROCEDURE dbo.Mob_Addcartlist
    @orderid varchar(700),
    @productid int,
    @price float,
    @qty int,
    @ProductSpecificationId int,
    @username varchar(200),
    @type varchar(50)          -- kept for the API, no longer needed
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @cart uniqueidentifier;

    -- The price always comes from the database, never from the app (@price is ignored)
    DECLARE @unit decimal(18,2);
    SELECT @unit = NULLIF(s.Price, 0)
    FROM dbo.Product_Specification s INNER JOIN dbo.Product_Basic p ON p.ProductGUID = s.ProductGUID
    WHERE p.ProductId = @productid AND s.ProductSpecificationId = @ProductSpecificationId;
    IF @unit IS NULL
        SELECT TOP 1 @unit = pr.Price
        FROM dbo.Product_Price pr INNER JOIN dbo.Product_Basic p ON p.ProductGUID = pr.ProductGUID
        WHERE p.ProductId = @productid ORDER BY CASE WHEN pr.CurrencyId = 1 THEN 0 ELSE 1 END;
    IF @qty > 0 AND ISNULL(@unit, 0) <= 0
    BEGIN
        RAISERROR('Product price not found', 16, 1);
        RETURN;
    END

    BEGIN TRAN;

    -- One cart per user: reuse the existing one, whatever GUID the app sent
    SELECT TOP 1 @cart = OrderGUID
    FROM dbo.Order_Basic WITH (UPDLOCK, HOLDLOCK)
    WHERE UserName = @username AND OrderStatus = 'Cart'
    ORDER BY OrderId DESC;

    IF @cart IS NULL
    BEGIN
        SET @cart = CONVERT(uniqueidentifier, @orderid);
        -- the app may still send the id of an order that is already placed (paid through the webhook)
        IF EXISTS (SELECT 1 FROM dbo.Order_Basic WHERE OrderGUID = @cart AND OrderStatus <> 'Cart') SET @cart = NEWID();
    END

    -- Merge stray carts into that one
    UPDATE dbo.Order_Variation SET OrderGUID = @cart
    WHERE OrderGUID IN (SELECT OrderGUID FROM dbo.Order_Basic
                        WHERE UserName = @username AND OrderStatus = 'Cart' AND OrderGUID <> @cart);
    UPDATE dbo.Order_Basic SET OrderGUID = @cart
    WHERE UserName = @username AND OrderStatus = 'Cart';

    -- Replace only this product's line
    DELETE FROM dbo.Order_Basic
    WHERE UserName = @username AND OrderStatus = 'Cart' AND ProductId = @productid;
    DELETE FROM dbo.Order_Variation
    WHERE OrderGUID = @cart AND ProductId = @productid;

    IF @qty > 0
    BEGIN
        INSERT INTO dbo.Order_Basic (OrderGUID, ProductId, QTY, Price, UserName, InsertDate, OrderStatus, currencyid,
                                     Tax, VAT, DeliveryFees, Commission, Donation)
        VALUES (@cart, @productid, @qty, @unit, @username, GETDATE(), 'Cart', 1,
                0, 0, 0, 0, 0);
        INSERT INTO dbo.Order_Variation (OrderGUID, ProductSpecificationId, ProductId)
        VALUES (@cart, @ProductSpecificationId, @productid);
    END

    COMMIT;
    SELECT CONVERT(varchar(36), @cart);
END
GO
