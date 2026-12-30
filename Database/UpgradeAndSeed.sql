/* ==========================================================================
   ONLINE BILLING SYSTEM - database upgrade + demo data
   Run this once against [OnlineBillingDB] (it is safe to re-run).
   It adds the columns the dynamic pages need and seeds admin users,
   customers and sample bills so every screen has real data.
   ========================================================================== */
USE [OnlineBillingDB];
GO

/* ---------------- 1. NEW USER COLUMNS ---------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = N'IsActive')
    ALTER TABLE dbo.Users ADD IsActive BIT NOT NULL
        CONSTRAINT DF_Users_IsActive DEFAULT 1;
GO
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = N'Address')
    ALTER TABLE dbo.Users ADD Address NVARCHAR(200) NULL;
GO

/* ---------------- 2. DEMO USERS ---------------------------------------- */
/* password for all demo users: user1234   |   admin password: admin123      */
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    INSERT INTO dbo.Users (FullName, Email, Mobile, [Password], Role, IsActive, Address)
    VALUES (N'Shop Admin', N'admin@billing.com', N'9000000000', N'admin123', N'Admin', 1, N'Shop Admin Office');

    INSERT INTO dbo.Users (FullName, Email, Mobile, [Password], Role, IsActive, Address)
    VALUES
        (N'Rahul Sharma',    N'rahul@email.com',    N'9876543210', N'user1234', N'User', 1, N'123, MG Road, Mumbai'),
        (N'Priya Patel',     N'priya@email.com',    N'9876543211', N'user1234', N'User', 1, N'45, Linking Road, Mumbai'),
        (N'Vikram Malhotra', N'vikram@email.com',   N'9876543212', N'user1234', N'User', 0, N'78, FC Road, Pune'),
        (N'Amit Verma',      N'amit@email.com',     N'9876543214', N'user1234', N'User', 1, N'12, Anna Nagar, Chennai');
END
GO

/* ---------------- 3. SAMPLE BILLS + ITEMS ------------------------------ */
IF NOT EXISTS (SELECT 1 FROM dbo.Bills)
BEGIN
    INSERT INTO dbo.Bills (BillNo, BillDate, CustomerId, GrandTotal, PaymentMode, CreatedBy, CreatedOn)
    VALUES
        (N'BIL-201', '2026-05-16', 1, 12850.00, N'Cash',    1, '2026-05-16 10:15:00'),
        (N'BIL-202', '2026-05-14', 2, 24000.00, N'Cash',    1, '2026-05-14 11:40:00'),
        (N'BIL-203', '2026-05-12', 3, 11500.00, N'Pending', 1, '2026-05-12 15:05:00'),
        (N'BIL-204', '2026-05-10', 4, 15620.00, N'Pending', 1, '2026-05-10 09:30:00'),
        (N'BIL-205', '2026-05-09', 5, 34460.00, N'Pending', 1, '2026-05-09 17:20:00');

    INSERT INTO dbo.BillItems (BillNo, ItemName, Qty, Rate, Amount)
    VALUES
        (N'BIL-201', N'Dell 24" IPS Monitor',             1, 11500.00, 11500.00),
        (N'BIL-201', N'Wireless Mouse & Keyboard Combo',  1,  1350.00,  1350.00),
        (N'BIL-202', N'HP Laptop 15s',                    1, 21500.00, 21500.00),
        (N'BIL-202', N'Laptop Bag',                       1,  2500.00,  2500.00),
        (N'BIL-203', N'Canon Printer G2010',              1,  8900.00,  8900.00),
        (N'BIL-203', N'Ink Cartridge Set',                1,  2350.00,  2350.00),
        (N'BIL-203', N'USB Cable 1m',                     1,   250.00,   250.00),
        (N'BIL-204', N'ASUS Monitor 23.8"',               1, 12999.00, 12999.00),
        (N'BIL-204', N'Logitech Keyboard',                1,  1499.00,  1499.00),
        (N'BIL-204', N'Optical Mouse',                    1,  1122.00,  1122.00),
        (N'BIL-205', N'Dell Laptop Inspiron',             1, 31000.00, 31000.00),
        (N'BIL-205', N'Laptop Sleeve',                    1,   960.00,   960.00),
        (N'BIL-205', N'Wireless Mouse',                   1,  2500.00,  2500.00);
END
GO

SELECT (SELECT COUNT(*) FROM dbo.Users)    AS Users,
       (SELECT COUNT(*) FROM dbo.Customers) AS Customers,
       (SELECT COUNT(*) FROM dbo.Bills)     AS Bills,
       (SELECT COUNT(*) FROM dbo.BillItems) AS BillItems;
GO
