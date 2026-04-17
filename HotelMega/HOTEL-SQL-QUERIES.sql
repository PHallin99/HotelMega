USE HotelMega
GO

-----------------------------------------------------------------------
-- ALLA AKTIVA BOKNINGAR FILTRERAT PÅ DATUM ORDERBY START DATUM --
-----------------------------------------------------------------------
SELECT * 
FROM Bookings 
WHERE Deleted = 0 AND StartDate >= '2024-04-17'
ORDER BY StartDate DESC;
-----------------------------------------------------------------------


-- ALLA RUM MED MER ÄN TVÅ SÄNGAR --
-----------------------------------------------------------------------
SELECT * 
FROM Rooms 
WHERE Beds > 2 AND Deleted = 0
ORDER BY Beds DESC;
-----------------------------------------------------------------------


-- OBETALADE INVOICES SOM ÄR FÖRBI DEADLINEN -
-----------------------------------------------------------------------
SELECT * 
FROM Invoices 
WHERE IsPaid = 0 AND PayDeadline < GETDATE()
ORDER BY PayDeadline;
-----------------------------------------------------------------------


-- FÅ ALLA KUNDER OCH RUM EGENSKAPER -- JOIN --
-----------------------------------------------------------------------
SELECT 
    b.Id AS BookingId,
    c.FirstName + ' ' + c.SurName AS CustomerName,
    r.Id AS RoomId,
    r.RoomType,
    b.StartDate,
    b.EndDate,
    i.Price AS InvoiceAmount
FROM Bookings b
INNER JOIN Customers c ON b.CustomerId = c.Id
INNER JOIN Rooms r ON b.RoomId = r.Id
INNER JOIN Invoices i ON b.InvoiceId = i.Id
WHERE b.Deleted = 0;
-----------------------------------------------------------------------


-- BOKNINGAR PER RUM GROUPED BY RUM TYPEN --
-----------------------------------------------------------------------
SELECT 
    r.RoomType,
    COUNT(b.Id) AS TotalBookings,
    SUM(i.Price) AS TotalRevenue
FROM Rooms r
LEFT JOIN Bookings b ON r.Id = b.RoomId
LEFT JOIN Invoices i ON b.InvoiceId = i.Id
WHERE r.Deleted = 0
GROUP BY r.RoomType;
-----------------------------------------------------------------------


-- KUNDER SOM INTE HAR BOKNINGAR -SUB QUERY-
-----------------------------------------------------------------------
SELECT * 
FROM Customers 
WHERE Deleted = 0 
AND Id NOT IN (
    SELECT DISTINCT CustomerId 
    FROM Bookings 
    WHERE Deleted = 0
);
-----------------------------------------------------------------------


-- RUM SOM INTE HAR BLIVIT BOKADE -SUB QUERY-
-----------------------------------------------------------------------
SELECT * 
FROM Rooms 
WHERE Deleted = 0 
AND Id NOT IN (
    SELECT DISTINCT RoomId 
    FROM Bookings 
    WHERE Deleted = 0
);