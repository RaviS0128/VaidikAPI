-- Price fix: app and website/admin now save order rows the same way.
-- Run AFTER cart_fix.sql, orders_categories_fix.sql, checkout_fix.sql and the NEW coupon_fix.sql.
-- Take a database backup first. Safe to run twice. API and APK do not need any change.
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

    BEGIN TRAN;

    -- One cart per user: reuse the existing one, whatever GUID the app sent
    SELECT TOP 1 @cart = OrderGUID
    FROM dbo.Order_Basic WITH (UPDLOCK, HOLDLOCK)
    WHERE UserName = @username AND OrderStatus = 'Cart'
    ORDER BY OrderId DESC;

    IF @cart IS NULL SET @cart = CONVERT(uniqueidentifier, @orderid);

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
        -- the app sends the line total; website and admin store the price of one unit
        VALUES (@cart, @productid, @qty, ROUND(@price / @qty, 2), @username, GETDATE(), 'Cart', 1,
                0, 0, 0, 0, 0);
        INSERT INTO dbo.Order_Variation (OrderGUID, ProductSpecificationId, ProductId)
        VALUES (@cart, @ProductSpecificationId, @productid);
    END

    COMMIT;
    SELECT CONVERT(varchar(36), @cart);
END
GO

ALTER PROCEDURE dbo.Mob_Mycartlist
    @username varchar(200)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT OB.OrderId, OB.OrderGUID, OB.ProductId, OB.QTY, OB.QTY * OB.Price AS Price, OB.DeliveryFees,
           ISNULL(OV.ProductSpecificationId, 0) AS ProductSpecificationId
    FROM dbo.Order_Basic OB
    OUTER APPLY (SELECT TOP 1 ProductSpecificationId FROM dbo.Order_Variation v
                 WHERE v.OrderGUID = OB.OrderGUID AND (v.ProductId = OB.ProductId OR v.ProductId IS NULL)
                 ORDER BY CASE WHEN v.ProductId IS NULL THEN 1 ELSE 0 END, v.OrderVariationId DESC) OV
    WHERE OB.UserName = @username AND OB.OrderStatus = 'Cart';
END
GO

ALTER PROCEDURE dbo.Mob_MyOrder_Product
    @OrderGUID varchar(400)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT OB.ProductId, OB.QTY, OB.QTY * OB.Price AS Price, OB.DeliveryFees,
           P.ProductName, P.ProductGUID, OV.ProductSpecificationId
    FROM dbo.Order_Basic OB
    LEFT JOIN dbo.Product_Basic P ON P.ProductId = OB.ProductId
    OUTER APPLY (SELECT TOP 1 ProductSpecificationId FROM dbo.Order_Variation v
                 WHERE v.OrderGUID = OB.OrderGUID AND (v.ProductId = OB.ProductId OR v.ProductId IS NULL)
                 ORDER BY CASE WHEN v.ProductId IS NULL THEN 1 ELSE 0 END, v.OrderVariationId DESC) OV
    WHERE OB.OrderGUID = @OrderGUID AND OB.OrderStatus = 'Confirmed';
END
GO

ALTER PROCEDURE dbo.Mob_SP_Order_Master
    @UserName varchar(200)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT LEFT(CONVERT(varchar(36), OB.OrderGUID), 5) AS orderid,
           OB.OrderGUID,
           ISNULL((SELECT TOP 1 s.OrderStatus FROM dbo.Order_Status s
                   INNER JOIN dbo.Order_Basic b ON b.OrderId = s.OrderId
                   WHERE b.OrderGUID = OB.OrderGUID ORDER BY s.OrderStatusId DESC), 'Pending') AS orderdeliverystatus,
           CAST(MAX(OB.InsertDate) AS date) AS orderdate,
           SUM(OB.QTY * OB.Price) + ISNULL((SELECT TOP 1 ISNULL(sh.Delivery_Charge, 0) - ISNULL(sh.Discount_Amount, 0)
                                   FROM dbo.Order_Shipping sh
                                   WHERE sh.OrderGUID = OB.OrderGUID ORDER BY sh.ShippingId DESC), 0) AS totalPrice
    FROM dbo.Order_Basic OB
    WHERE OB.OrderStatus = 'Confirmed' AND OB.UserName = @UserName
    GROUP BY OB.OrderGUID
    ORDER BY MAX(OB.InsertDate) DESC;
END
GO

ALTER PROCEDURE dbo.Mob_ApplyCoupon
    @orderGUID varchar(700),
    @UserName varchar(200),
    @Code nvarchar(30)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @total decimal(18,2), @id int, @type tinyint, @value decimal(18,2),
            @max decimal(18,2), @discount decimal(18,2), @shipping int;
    DECLARE @today date = DATEADD(MINUTE, 330, GETUTCDATE());

    BEGIN TRAN;
    SELECT TOP 1 @shipping = ShippingId FROM dbo.Order_Shipping
    WHERE OrderGUID = @orderGUID ORDER BY ShippingId DESC;

    SELECT @total = SUM(QTY * Price) FROM dbo.Order_Basic
    WHERE OrderGUID = @orderGUID AND UserName = @UserName AND OrderStatus = 'Cart';

    SELECT @id = CouponId, @type = DiscountType, @value = DiscountValue, @max = MaxDiscount
    FROM dbo.Coupons WITH (UPDLOCK)
    WHERE Code = LTRIM(RTRIM(@Code)) AND IsActive = 1
      AND @today BETWEEN StartDate AND ExpiryDate
      AND (UsageLimit IS NULL OR UsedCount < UsageLimit)
      AND ISNULL(MinOrderAmount, 0) <= @total;

    IF @id IS NOT NULL AND @shipping IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.CouponUsage WHERE OrderId = @orderGUID)
    BEGIN
        SET @discount = CASE WHEN @type = 2 THEN @total * @value / 100 ELSE @value END;
        IF @type = 2 AND ISNULL(@max, 0) > 0 AND @discount > @max SET @discount = @max;
        IF @discount > @total SET @discount = @total;
        SET @discount = ROUND(@discount, 0);

        UPDATE dbo.Order_Shipping SET Coupon_Code = @Code, Discount_Amount = @discount
        WHERE ShippingId = @shipping;
        UPDATE dbo.Coupons SET UsedCount = UsedCount + 1 WHERE CouponId = @id;
        -- website order page and admin read coupon usage from this table
        INSERT dbo.CouponUsage (CouponId, OrderId, UserName, DiscountAmount)
        VALUES (@id, @orderGUID, @UserName, @discount);
    END
    COMMIT;
END
GO
-- Repair order rows that the app saved earlier (only the app leaves all these columns empty)
UPDATE dbo.Order_Basic
SET Price = ROUND(Price / QTY, 2), Tax = 0, VAT = 0, DeliveryFees = 0, Commission = 0, Donation = 0
WHERE QTY > 0 AND Tax IS NULL AND VAT IS NULL AND DeliveryFees IS NULL AND Commission IS NULL;
GO
