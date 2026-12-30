-- Cart fix. Run on a TEST copy first. Take a full database backup before running on live.
IF COL_LENGTH('dbo.Order_Variation','ProductId') IS NULL
    ALTER TABLE dbo.Order_Variation ADD ProductId int NULL;
GO
-- Fill ProductId for old rows where it is unambiguous
UPDATE v SET ProductId = b.ProductId
FROM dbo.Order_Variation v
CROSS APPLY (SELECT MIN(ProductId) AS ProductId FROM dbo.Order_Basic
             WHERE OrderGUID = v.OrderGUID
             HAVING COUNT(DISTINCT ProductId) = 1) b
WHERE v.ProductId IS NULL;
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
        INSERT INTO dbo.Order_Basic (OrderGUID, ProductId, QTY, Price, UserName, InsertDate, OrderStatus, currencyid)
        VALUES (@cart, @productid, @qty, @price, @username, GETDATE(), 'Cart', 1);
        INSERT INTO dbo.Order_Variation (OrderGUID, ProductSpecificationId, ProductId)
        VALUES (@cart, @ProductSpecificationId, @productid);
    END

    COMMIT;
    SELECT CONVERT(varchar(36), @cart);
END
GO
ALTER PROCEDURE dbo.Mob_SelectedItem
    @username varchar(200),
    @productId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1 OV.ProductSpecificationId, OB.QTY
    FROM dbo.Order_Basic OB
    OUTER APPLY (SELECT TOP 1 ProductSpecificationId FROM dbo.Order_Variation v
                 WHERE v.OrderGUID = OB.OrderGUID AND (v.ProductId = OB.ProductId OR v.ProductId IS NULL)
                 ORDER BY CASE WHEN v.ProductId IS NULL THEN 1 ELSE 0 END, v.OrderVariationId DESC) OV
    WHERE OB.UserName = @username AND OB.ProductId = @productId AND OB.OrderStatus = 'Cart'
    ORDER BY OB.OrderId DESC;
END
GO
ALTER PROCEDURE dbo.Mob_Mycartlist
    @username varchar(200)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT OB.OrderId, OB.OrderGUID, OB.ProductId, OB.QTY, OB.Price, OB.DeliveryFees,
           ISNULL(OV.ProductSpecificationId, 0) AS ProductSpecificationId
    FROM dbo.Order_Basic OB
    OUTER APPLY (SELECT TOP 1 ProductSpecificationId FROM dbo.Order_Variation v
                 WHERE v.OrderGUID = OB.OrderGUID AND (v.ProductId = OB.ProductId OR v.ProductId IS NULL)
                 ORDER BY CASE WHEN v.ProductId IS NULL THEN 1 ELSE 0 END, v.OrderVariationId DESC) OV
    WHERE OB.UserName = @username AND OB.OrderStatus = 'Cart';
END
GO
