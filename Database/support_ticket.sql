-- Support tickets (app, website, admin). Run AFTER crm.sql. Safe to run twice.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF OBJECT_ID('dbo.Support_Ticket','U') IS NULL
CREATE TABLE dbo.Support_Ticket (
    TicketId  int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UserName  nvarchar(256) NOT NULL,
    Subject   nvarchar(150) NOT NULL,
    Status    nvarchar(20)  NOT NULL DEFAULT ('Open'),   -- Open, Answered, Closed
    CreatedOn datetime      NOT NULL DEFAULT (getdate()),
    UpdatedOn datetime      NOT NULL DEFAULT (getdate())
);
GO
IF OBJECT_ID('dbo.Support_Message','U') IS NULL
CREATE TABLE dbo.Support_Message (
    MessageId int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    TicketId  int            NOT NULL REFERENCES dbo.Support_Ticket (TicketId),
    FromAdmin bit            NOT NULL,
    Message   nvarchar(2000) NOT NULL,
    CreatedOn datetime       NOT NULL DEFAULT (getdate())
);
GO
-- Result: TicketId, or 0 when the customer already has 5 tickets that are not closed
IF OBJECT_ID('dbo.Ticket_Create','P') IS NOT NULL DROP PROCEDURE dbo.Ticket_Create;
GO
CREATE PROCEDURE dbo.Ticket_Create @UserName nvarchar(256), @Subject nvarchar(150), @Message nvarchar(2000)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    DECLARE @id int = 0, @lock nvarchar(255) = LEFT(CONCAT('ticket-', @UserName), 255);
    BEGIN TRAN;
    EXEC sp_getapplock @Resource = @lock, @LockMode = 'Exclusive';
    IF (SELECT COUNT(*) FROM dbo.Support_Ticket WHERE UserName = @UserName AND Status <> 'Closed') < 5
    BEGIN
        INSERT dbo.Support_Ticket (UserName, Subject) VALUES (@UserName, @Subject);
        SET @id = SCOPE_IDENTITY();
        INSERT dbo.Support_Message (TicketId, FromAdmin, Message) VALUES (@id, 0, @Message);
    END
    COMMIT;
    SELECT @id AS TicketId;
END
GO
-- @UserName = NULL means the admin is replying. Result: OK, NotAllowed, TooMany
IF OBJECT_ID('dbo.Ticket_Reply','P') IS NOT NULL DROP PROCEDURE dbo.Ticket_Reply;
GO
CREATE PROCEDURE dbo.Ticket_Reply @TicketId int, @UserName nvarchar(256), @Message nvarchar(2000)
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Support_Ticket WHERE TicketId = @TicketId AND (@UserName IS NULL OR UserName = @UserName))
    BEGIN
        SELECT 'NotAllowed' AS Result;
        RETURN;
    END
    IF @UserName IS NOT NULL AND (SELECT COUNT(*) FROM dbo.Support_Message
                                  WHERE TicketId = @TicketId AND FromAdmin = 0 AND CreatedOn > DATEADD(hour, -1, GETDATE())) >= 20
    BEGIN
        SELECT 'TooMany' AS Result;
        RETURN;
    END
    INSERT dbo.Support_Message (TicketId, FromAdmin, Message)
    VALUES (@TicketId, CASE WHEN @UserName IS NULL THEN 1 ELSE 0 END, @Message);
    UPDATE dbo.Support_Ticket SET Status = CASE WHEN @UserName IS NULL THEN 'Answered' ELSE 'Open' END, UpdatedOn = GETDATE()
    WHERE TicketId = @TicketId;
    SELECT 'OK' AS Result;
END
GO
