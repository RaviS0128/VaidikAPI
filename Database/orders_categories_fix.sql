-- My Orders and All Categories fix. Take a database backup first.
IF COL_LENGTH('dbo.Order_Variation','ProductId') IS NULL
    ALTER TABLE dbo.Order_Variation ADD ProductId int NULL;
GO
-- My Orders: return the two columns the API needs
ALTER PROCEDURE dbo.Mob_MyOrder_Product
    @OrderGUID varchar(400)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT OB.ProductId, OB.QTY, OB.Price, OB.DeliveryFees,
           P.ProductName, P.ProductGUID, OV.ProductSpecificationId
    FROM dbo.Order_Basic OB
    LEFT JOIN dbo.Product_Basic P ON P.ProductId = OB.ProductId
    OUTER APPLY (SELECT TOP 1 ProductSpecificationId FROM dbo.Order_Variation v
                 WHERE v.OrderGUID = OB.OrderGUID AND (v.ProductId = OB.ProductId OR v.ProductId IS NULL)
                 ORDER BY CASE WHEN v.ProductId IS NULL THEN 1 ELSE 0 END, v.OrderVariationId DESC) OV
    WHERE OB.OrderGUID = @OrderGUID AND OB.OrderStatus = 'Confirmed';
END
GO
-- One row per order; Price is already the line total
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
           SUM(OB.Price) + ISNULL((SELECT TOP 1 sh.Delivery_Charge FROM dbo.Order_Shipping sh
                                   WHERE sh.OrderGUID = OB.OrderGUID ORDER BY sh.ShippingId DESC), 0) AS totalPrice
    FROM dbo.Order_Basic OB
    WHERE OB.OrderStatus = 'Confirmed' AND OB.UserName = @UserName
    GROUP BY OB.OrderGUID
    ORDER BY MAX(OB.InsertDate) DESC;
END
GO
-- Categories: new procedures, so the admin panel's procedures stay untouched
IF OBJECT_ID('dbo.Mob_Category_Parent','P') IS NOT NULL DROP PROCEDURE dbo.Mob_Category_Parent;
GO
CREATE PROCEDURE dbo.Mob_Category_Parent
AS
BEGIN
    SET NOCOUNT ON;
    SELECT category_id AS Id, category_name AS Name, Icon, IsPublished
    FROM dbo.category_master
    WHERE ISNULL(parent_category_id, 0) = 0 AND IsPublished = 1
    ORDER BY ISNULL(DisplayOrder, 2147483647), category_name;
END
GO
IF OBJECT_ID('dbo.Mob_Category_Child','P') IS NOT NULL DROP PROCEDURE dbo.Mob_Category_Child;
GO
CREATE PROCEDURE dbo.Mob_Category_Child
    @parentId int
AS
BEGIN
    SET NOCOUNT ON;
    SELECT category_id AS Id, ISNULL(category_name, '') AS Name, Icon, IsPublished
    FROM dbo.category_master
    WHERE parent_category_id = @parentId AND IsPublished = 1
    ORDER BY ISNULL(DisplayOrder, 2147483647), category_name;
END
GO
