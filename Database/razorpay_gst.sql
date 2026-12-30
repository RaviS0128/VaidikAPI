-- Razorpay + GST. Run LAST, after:
--   cart_fix, orders_categories_fix, checkout_fix, coupon_fix, price_fix (search_fix any time).
-- Take a database backup first. Safe to run twice.

-- 1) Razorpay payment records (same table as the website uses)
IF OBJECT_ID('dbo.Razorpay_Payment','U') IS NULL
CREATE TABLE dbo.Razorpay_Payment (
    RazorpayOrderId nvarchar(50)  NOT NULL PRIMARY KEY,
    OrderGUID       nvarchar(50)  NOT NULL,
    UserName        nvarchar(256) NOT NULL,
    AmountPaise     bigint        NOT NULL,
    CartKey         nvarchar(max) NOT NULL,
    CouponCode      nvarchar(30)  NOT NULL,
    Discount        decimal(18,2) NOT NULL,
    Status          nvarchar(20)  NOT NULL,     -- Created, Paid, Review
    PaymentId       nvarchar(50)  NULL,
    CreatedOn       datetime      NOT NULL DEFAULT (getdate())
);
GO
-- 2) GST per product (off by default) and seller details. GSTIN stays empty until you register.
IF COL_LENGTH('dbo.Product_Basic','Gst_Enabled') IS NULL
    ALTER TABLE dbo.Product_Basic ADD Gst_Enabled bit NOT NULL CONSTRAINT DF_Product_Gst_Enabled DEFAULT 0;
IF COL_LENGTH('dbo.Product_Basic','Gst_Rate') IS NULL
    ALTER TABLE dbo.Product_Basic ADD Gst_Rate decimal(5,2) NOT NULL CONSTRAINT DF_Product_Gst_Rate DEFAULT 0;
IF OBJECT_ID('dbo.Store_Gst','U') IS NULL
BEGIN
    CREATE TABLE dbo.Store_Gst (Id int NOT NULL PRIMARY KEY, StateName nvarchar(50) NOT NULL, Gstin nvarchar(15) NOT NULL);
    INSERT INTO dbo.Store_Gst VALUES (1, 'Maharashtra', '');
END
GO
-- 3) GST amount of every cart row is kept in Order_Basic.Tax (website, app and admin already add Tax to totals)
IF OBJECT_ID('dbo.trg_Order_Basic_Gst','TR') IS NOT NULL DROP TRIGGER dbo.trg_Order_Basic_Gst;
GO
CREATE TRIGGER dbo.trg_Order_Basic_Gst ON dbo.Order_Basic AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT (UPDATE(QTY) OR UPDATE(Price)) RETURN;
    UPDATE ob SET
        Tax = CASE WHEN p.Gst_Enabled = 1 THEN ROUND(ob.QTY * ob.Price * p.Gst_Rate / 100, 2) ELSE 0 END,
        VAT = 0
    FROM dbo.Order_Basic ob
    INNER JOIN inserted i ON i.OrderId = ob.OrderId
    LEFT JOIN dbo.Product_Basic p ON p.ProductId = ob.ProductId
    WHERE ob.OrderStatus = 'Cart';
END
GO
-- 4) The server's price calculation for the app
IF OBJECT_ID('dbo.Mob_CartAmount','P') IS NOT NULL DROP PROCEDURE dbo.Mob_CartAmount;
GO
CREATE PROCEDURE dbo.Mob_CartAmount
    @orderGUID varchar(700),
    @UserName varchar(200),
    @Pincode varchar(10),
    @Code nvarchar(30)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @items decimal(18,2), @gst decimal(18,2), @delivery decimal(18,2), @discount decimal(18,2) = 0,
            @type tinyint, @value decimal(18,2), @max decimal(18,2), @key nvarchar(max);
    DECLARE @today date = DATEADD(MINUTE, 330, GETUTCDATE());

    SELECT @items = SUM(QTY * Price), @gst = SUM(ISNULL(Tax, 0))
    FROM dbo.Order_Basic
    WHERE OrderGUID = @orderGUID AND UserName = @UserName AND OrderStatus = 'Cart' AND QTY > 0;

    SET @key = STUFF((SELECT ';' + CONCAT(OrderId, ':', QTY, ':', Price, ':', ISNULL(Tax, 0))
                      FROM dbo.Order_Basic
                      WHERE OrderGUID = @orderGUID AND UserName = @UserName AND OrderStatus = 'Cart'
                      ORDER BY OrderId FOR XML PATH('')), 1, 1, '');

    SELECT @delivery = Charge FROM dbo.Delivery_Pincode WHERE Pincode = @Pincode AND Status = 1;

    SELECT @type = DiscountType, @value = DiscountValue, @max = MaxDiscount
    FROM dbo.Coupons
    WHERE Code = LTRIM(RTRIM(@Code)) AND IsActive = 1
      AND @today BETWEEN StartDate AND ExpiryDate
      AND (UsageLimit IS NULL OR UsedCount < UsageLimit)
      AND ISNULL(MinOrderAmount, 0) <= @items;

    IF @type IS NOT NULL
    BEGIN
        SET @discount = CASE WHEN @type = 2 THEN @items * @value / 100 ELSE @value END;
        IF @type = 2 AND ISNULL(@max, 0) > 0 AND @discount > @max SET @discount = @max;
        IF @discount > @items SET @discount = @items;
        SET @discount = ROUND(@discount, 0);
    END

    SELECT ISNULL(@items, 0) AS Items, ISNULL(@gst, 0) AS Gst, ISNULL(@delivery, 0) AS Delivery,
           @discount AS Discount,
           ISNULL(@items, 0) + ISNULL(@gst, 0) + ISNULL(@delivery, 0) - @discount AS Total,
           ISNULL(@key, '') AS CartKey,
           CAST(CASE WHEN @delivery IS NULL THEN 0 ELSE 1 END AS bit) AS Serviceable,
           -- Maharashtra pincodes start with 40-44 (403 is Goa)
           CAST(CASE WHEN LEFT(@Pincode, 2) BETWEEN '40' AND '44' AND LEFT(@Pincode, 3) <> '403' THEN 1 ELSE 0 END AS bit) AS SameState;
END
GO
-- 5) Cart price from the database, totals with GST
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
        VALUES (@cart, @productid, @qty, @unit, @username, GETDATE(), 'Cart', 1,
                0, 0, 0, 0, 0);
        INSERT INTO dbo.Order_Variation (OrderGUID, ProductSpecificationId, ProductId)
        VALUES (@cart, @ProductSpecificationId, @productid);
    END

    COMMIT;
    SELECT CONVERT(varchar(36), @cart);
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
           SUM(OB.QTY * OB.Price + ISNULL(OB.Tax, 0)) + ISNULL((SELECT TOP 1 ISNULL(sh.Delivery_Charge, 0) - ISNULL(sh.Discount_Amount, 0)
                                   FROM dbo.Order_Shipping sh
                                   WHERE sh.OrderGUID = OB.OrderGUID ORDER BY sh.ShippingId DESC), 0) AS totalPrice
    FROM dbo.Order_Basic OB
    WHERE OB.OrderStatus = 'Confirmed' AND OB.UserName = @UserName
    GROUP BY OB.OrderGUID
    ORDER BY MAX(OB.InsertDate) DESC;
END
GO

ALTER PROCEDURE dbo.Mob_UpdateOrder
    @orderGUID varchar(700),
    @username varchar(200),
    @OrderStatus varchar(100),
    @PaymentMode varchar(100),
    @ReferenceID varchar(200),
    @PaymentDate datetime
AS
BEGIN
    SET NOCOUNT ON;
    -- delivery charge on the first item row, so the admin and website totals include it
    DECLARE @delivery decimal(18,2), @first int;
    SELECT TOP 1 @delivery = ISNULL(Delivery_Charge, 0) FROM dbo.Order_Shipping
    WHERE OrderGUID = @orderGUID ORDER BY ShippingId DESC;
    SELECT @first = MIN(OrderId) FROM dbo.Order_Basic
    WHERE OrderGUID = @orderGUID AND UserName = @username AND OrderStatus = 'Cart';

    UPDATE dbo.Order_Basic
    SET OrderStatus = @OrderStatus, PaymentMode = @PaymentMode, PaymentDate = @PaymentDate, ReferenceID = @ReferenceID,
        DeliveryFees = CASE WHEN OrderId = @first THEN ISNULL(@delivery, 0) ELSE 0 END
    WHERE OrderGUID = @orderGUID AND UserName = @username AND OrderStatus = 'Cart';
END
GO
