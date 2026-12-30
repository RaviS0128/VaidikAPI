-- Coupon fix. Run orders_categories_fix.sql and checkout_fix.sql first. Back up first.
-- Coupons.DiscountType (same as website/admin): 1 = fixed amount, 2 = percent.
IF COL_LENGTH('dbo.Order_Shipping','Coupon_Code') IS NULL
    ALTER TABLE dbo.Order_Shipping ADD Coupon_Code nvarchar(30) NULL;
IF COL_LENGTH('dbo.Order_Shipping','Discount_Amount') IS NULL
    ALTER TABLE dbo.Order_Shipping ADD Discount_Amount decimal(18,2) NULL;
GO
IF OBJECT_ID('dbo.Mob_Coupan','P') IS NOT NULL DROP PROCEDURE dbo.Mob_Coupan;
GO
CREATE PROCEDURE dbo.Mob_Coupan
    @Code nvarchar(30)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @today date = DATEADD(MINUTE, 330, GETUTCDATE());   -- India date
    SELECT CAST(StartDate AS datetime) AS Start_Date,
           DATEADD(SECOND, 86399, CAST(ExpiryDate AS datetime)) AS End_Date,
           Code,
           -- the Android app expects the opposite numbers: '1' = percent, '2' = fixed amount
           CASE DiscountType WHEN 2 THEN '1' ELSE '2' END AS [Type], DiscountValue AS Value,
           ISNULL(UsageLimit, 0) AS Uses_No, 1 AS Status,
           ISNULL(MinOrderAmount, 0) AS MinOrder, CASE WHEN DiscountType = 2 THEN ISNULL(MaxDiscount, 0) ELSE 0 END AS MaxDiscount
    FROM dbo.Coupons
    WHERE Code = LTRIM(RTRIM(@Code)) AND IsActive = 1
      AND @today BETWEEN StartDate AND ExpiryDate
      AND (UsageLimit IS NULL OR UsedCount < UsageLimit);
END
GO
IF OBJECT_ID('dbo.Mob_ApplyCoupon','P') IS NOT NULL DROP PROCEDURE dbo.Mob_ApplyCoupon;
GO
CREATE PROCEDURE dbo.Mob_ApplyCoupon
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

    SELECT @total = SUM(Price) FROM dbo.Order_Basic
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
-- My Orders total: items + delivery - discount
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
           SUM(OB.Price) + ISNULL((SELECT TOP 1 ISNULL(sh.Delivery_Charge, 0) - ISNULL(sh.Discount_Amount, 0)
                                   FROM dbo.Order_Shipping sh
                                   WHERE sh.OrderGUID = OB.OrderGUID ORDER BY sh.ShippingId DESC), 0) AS totalPrice
    FROM dbo.Order_Basic OB
    WHERE OB.OrderStatus = 'Confirmed' AND OB.UserName = @UserName
    GROUP BY OB.OrderGUID
    ORDER BY MAX(OB.InsertDate) DESC;
END
GO
