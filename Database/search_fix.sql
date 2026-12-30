-- Search fix: the API calls Mob_Product_By_Name, which did not exist. Back up first.
IF OBJECT_ID('dbo.Mob_Product_By_Name','P') IS NOT NULL DROP PROCEDURE dbo.Mob_Product_By_Name;
GO
CREATE PROCEDURE dbo.Mob_Product_By_Name
    @Productname nvarchar(200)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @text nvarchar(200) = LTRIM(RTRIM(@Productname));
    IF ISNULL(@text, '') = '' RETURN;
    -- treat % _ [ typed by the user as normal characters
    SET @text = REPLACE(REPLACE(REPLACE(@text, '[', '[[]'), '%', '[%]'), '_', '[_]');

    SELECT TOP 50
           P.ProductId, P.ProductName, P.ProductGUID, P.coverimage AS image,
           ISNULL(P.ShortDescription, '') AS ShortDescription,
           ISNULL(P.Description, '') AS Description,
           ISNULL(P.URLPath, '') AS URLPath,
           P.IsPublished,
           ISNULL(P.ProductStartDate, GETDATE()) AS ProductStartDate,
           ISNULL(P.ProductEndDate, GETDATE()) AS ProductEndDate,
           ISNULL(PR.OldPrice, 0) AS OldPrice, PR.Price,
           ISNULL(C.Category_Id, 0) AS Category_Id,
           ISNULL(C.MainCat_Id, 0) AS maincatid
    FROM dbo.Product_Basic P
    INNER JOIN dbo.Users_Profile U ON U.ProfileId = P.ProfileId AND U.Status = 'Active'
    CROSS APPLY (SELECT TOP 1 OldPrice, Price FROM dbo.Product_Price
                 WHERE ProductGUID = P.ProductGUID ORDER BY Price) PR
    OUTER APPLY (SELECT TOP 1 Category_Id, MainCat_Id FROM dbo.Product_Category
                 WHERE ProductGUID = P.ProductGUID) C
    WHERE P.IsPublished = 1 AND P.ProductName LIKE N'%' + @text + N'%'
    ORDER BY P.ProductName;
END
GO
