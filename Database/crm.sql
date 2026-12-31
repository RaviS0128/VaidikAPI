-- CRM for the admin panel. Run AFTER security_stock_returns.sql. Safe to run twice.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF OBJECT_ID('dbo.Crm_Note','U') IS NULL
CREATE TABLE dbo.Crm_Note (
    NoteId     int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UserName   nvarchar(256)  NOT NULL,
    Note       nvarchar(1000) NOT NULL,
    FollowUpOn date           NULL,
    Done       bit            NOT NULL DEFAULT (0),
    CreatedOn  datetime       NOT NULL DEFAULT (getdate())
);
GO
-- one row per placed order; Gone = cancelled or return accepted
IF OBJECT_ID('dbo.Crm_Order','V') IS NOT NULL DROP VIEW dbo.Crm_Order;
GO
CREATE VIEW dbo.Crm_Order
AS
    SELECT o.UserName, o.OrderGUID, o.OrderDate, o.Items,
           o.PaymentMode, o.DeliveryStatus,
           CAST(o.Total - ISNULL(c.Discount, 0) AS decimal(18,2)) AS Amount,
           CAST(CASE WHEN o.DeliveryStatus IN ('Cancelled', 'Returned') THEN 1 ELSE 0 END AS bit) AS Gone
    FROM (SELECT UserName, OrderGUID, MIN(COALESCE(PaymentDate, InsertDate)) AS OrderDate, SUM(QTY) AS Items,
                 MAX(PaymentMode) AS PaymentMode, MAX(LastOrderStatus) AS DeliveryStatus,
                 SUM(QTY * Price + ISNULL(Tax, 0) + ISNULL(VAT, 0) + ISNULL(DeliveryFees, 0)) AS Total
          FROM dbo.Order_Basic
          WHERE OrderStatus = 'Confirmed' AND ISNULL(UserName, '') <> ''
          GROUP BY UserName, OrderGUID) o
    OUTER APPLY (SELECT TOP 1 DiscountAmount AS Discount FROM dbo.CouponUsage
                 WHERE OrderId = CONVERT(nvarchar(36), o.OrderGUID) ORDER BY UsageId DESC) c;
GO
-- one row per customer (registered customers and anyone who has ordered)
IF OBJECT_ID('dbo.Crm_Customer','V') IS NOT NULL DROP VIEW dbo.Crm_Customer;
GO
CREATE VIEW dbo.Crm_Customer
AS
    SELECT u.UserName,
           LTRIM(RTRIM(CONCAT(s.FirstName, ' ', s.LastName))) AS Name,
           -- app customers sign in with their mobile number
           COALESCE(NULLIF(s.Contactnumber, ''), NULLIF(s.Phone, ''), NULLIF(p.ContactNumber, ''),
                    CASE WHEN u.UserName NOT LIKE '%[^0-9]%' AND LEN(u.UserName) >= 10 THEN u.UserName END) AS Phone,
           COALESCE(NULLIF(s.City, ''), p.City) AS City,
           p.JoinedOn,
           ISNULL(o.Orders, 0) AS Orders,
           ISNULL(o.Spent, 0) AS Spent,
           ISNULL(o.Cancelled, 0) AS Cancelled,
           o.FirstOrderOn, o.LastOrderOn
    FROM (SELECT UserName FROM dbo.Users_Profile WHERE Type = 'Client' AND ISNULL(UserName, '') <> ''
          UNION
          SELECT UserName FROM dbo.Crm_Order) u
    OUTER APPLY (SELECT TOP 1 InsertDate AS JoinedOn, ContactNumber, City FROM dbo.Users_Profile
                 WHERE UserName = u.UserName ORDER BY ProfileId) p
    OUTER APPLY (SELECT TOP 1 sh.FirstName, sh.LastName, sh.Contactnumber, sh.Phone, sh.City
                 FROM dbo.Order_Shipping sh
                 WHERE sh.UserName = u.UserName
                    OR sh.OrderGUID IN (SELECT OrderGUID FROM dbo.Order_Basic WHERE UserName = u.UserName)
                 ORDER BY sh.ShippingId DESC) s
    OUTER APPLY (SELECT SUM(CASE WHEN Gone = 0 THEN 1 ELSE 0 END) AS Orders,
                        SUM(CASE WHEN Gone = 0 THEN Amount ELSE 0 END) AS Spent,
                        SUM(CASE WHEN Gone = 1 THEN 1 ELSE 0 END) AS Cancelled,
                        MIN(CASE WHEN Gone = 0 THEN OrderDate END) AS FirstOrderOn,
                        MAX(CASE WHEN Gone = 0 THEN OrderDate END) AS LastOrderOn
                 FROM dbo.Crm_Order WHERE UserName = u.UserName) o;
GO
