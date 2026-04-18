USE HotelMega
GO

-----------------------------------------------------------------------
-- SELECT QUERY --
SELECT *
FROM Bookings
-----------------------------------------------------------------------

-----------------------------------------------------------------------
-- WHERE QUERY --
SELECT *
FROM Bookings
WHERE Deleted = 1
-----------------------------------------------------------------------

-----------------------------------------------------------------------
-- ORDER BY QUERY --
SELECT *
FROM Rooms
ORDER BY Beds ASC
-----------------------------------------------------------------------

-----------------------------------------------------------------------
-- JOINS --
SELECT
    b.Id,
    b.StartDate,
    b.EndDate,
    c.id,
    c.FirstName,
    c.SurName,
    r.Id,
    r.Beds,
    r.IsOutOfOrder,
    i.Id,
    i.IsPaid,
    i.price,
    i.PayDeadline
FROM Bookings b
JOIN Customers c ON b.CustomerId = c.Id
JOIN Rooms r ON b.RoomId = r.Id
JOIN Invoices i ON b.InvoiceId = i.Id

-----------------------------------------------------------------------
-- GROUP BY --
SELECT 
    r.Id AS RoomId,
    r.RoomType,
    COUNT(b.Id) AS BookingCount
FROM Rooms r
JOIN Bookings b ON r.Id = b.RoomId
WHERE r.Deleted = 0
GROUP BY r.Id, r.RoomType
ORDER BY BookingCount DESC;
-----------------------------------------------------------------------

-----------------------------------------------------------------------
-- SUBQUERY --
SELECT 
    (SELECT COUNT(*) FROM Invoices WHERE IsPaid = 0 AND Deleted = 0) AS 'Unpaid Invoices',
    (SELECT SUM(Price) FROM Invoices WHERE IsPaid = 0 AND Deleted = 0) AS 'Total unpaid';

-----------------------------------------------------------------------