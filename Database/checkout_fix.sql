-- Checkout fix. Take a full database backup first.
-- 1) Pincodes where you deliver, with delivery charge in whole rupees
IF OBJECT_ID('dbo.Delivery_Pincode','U') IS NULL
    CREATE TABLE dbo.Delivery_Pincode (
        Pincode varchar(10) NOT NULL PRIMARY KEY,
        Charge  int NOT NULL DEFAULT 0,
        Status  int NOT NULL DEFAULT 1);
GO
IF OBJECT_ID('dbo.Mob_DeliveryCharge','P') IS NULL
EXEC('CREATE PROCEDURE dbo.Mob_DeliveryCharge @pincode varchar(10)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Pincode, Charge, Status FROM dbo.Delivery_Pincode WHERE Pincode = @pincode AND Status = 1;
END');
GO
-- 2) Save delivery charge, date and slot with the shipping address
IF COL_LENGTH('dbo.Order_Shipping','Delivery_Charge') IS NULL
    ALTER TABLE dbo.Order_Shipping ADD Delivery_Charge decimal(18,2) NULL;
IF COL_LENGTH('dbo.Order_Shipping','Delivery_Date') IS NULL
    ALTER TABLE dbo.Order_Shipping ADD Delivery_Date nvarchar(50) NULL;
IF COL_LENGTH('dbo.Order_Shipping','Delivery_Slot') IS NULL
    ALTER TABLE dbo.Order_Shipping ADD Delivery_Slot nvarchar(50) NULL;
GO
ALTER PROCEDURE dbo.Mob_AddShipping
    @orderGUID varchar(700),
    @FirstName varchar(300),
    @LastName varchar(300),
    @Address varchar(700),
    @Landmark varchar(700),
    @City varchar(200),
    @Pincode varchar(10),
    @Contactnumber varchar(12),
    @UserName varchar(200),
    @Delivery_Charge decimal(18,2) = NULL,
    @Delivery_Date nvarchar(50) = NULL,
    @Delivery_Slot nvarchar(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Order_Shipping (OrderGUID, FirstName, LastName, Address, Street, City, Zipcode, Phone,
        InsertDate, Contactnumber, UserName, Delivery_Charge, Delivery_Date, Delivery_Slot)
    VALUES (@orderGUID, @FirstName, @LastName, @Address, @Landmark, @City, @Pincode, @Contactnumber,
        GETDATE(), @Contactnumber, @UserName, @Delivery_Charge, @Delivery_Date, @Delivery_Slot);
    SELECT CONVERT(varchar(36), @orderGUID);
END
GO
-- 3) Add your pincodes: edit the two sample rows, remove the leading "--" and run
-- INSERT INTO dbo.Delivery_Pincode (Pincode, Charge) VALUES ('110001', 40);
-- INSERT INTO dbo.Delivery_Pincode (Pincode, Charge) VALUES ('110002', 40);
