/* =====================================================================
   Database scaffolding script (SQL Server)
   Creates the schema and fills it with seed data.
   Run it against an EMPTY database. It runs as one transaction,
   so if anything fails, nothing is created.
   ===================================================================== */

/* ---------------------------------------------------------------------
   OPTIONAL RESET: uncomment to drop the existing tables first.
   WARNING: this permanently deletes all data in them.
   --------------------------------------------------------------------- */
-- DROP TABLE IF EXISTS
--     dbo.ORDER_ITEMS,
--     dbo.ORDER_CONTENT,
--     dbo.CARD_ITEMS,
--     dbo.MENU_CARDS,
--     dbo.MENU_ITEMS,
--     dbo.MENU_CATEGORIES,
--     dbo.ORDERS,
--     dbo.EMPLOYEES,
--     dbo.BILLS,
--     dbo.[TABLES];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;


/* =====================================================================
   1. TABLES (parents before children)
   ===================================================================== */

CREATE TABLE dbo.EMPLOYEES
(
    EmployeeNumber  INT             IDENTITY(1,1) NOT NULL CONSTRAINT PK_EMPLOYEES PRIMARY KEY,
    FirstName       NVARCHAR(2000)  NOT NULL,
    LastName        NVARCHAR(2000)  NOT NULL,
    Position        NVARCHAR(2000)  NOT NULL,
    PasswordHash    NVARCHAR(2000)  NULL
);

CREATE TABLE dbo.[TABLES]
(
    TableId         INT             IDENTITY(1,1) NOT NULL CONSTRAINT PK_TABLES PRIMARY KEY,
    TableNumber     INT             NOT NULL,
    [Status]        NVARCHAR(2000)  NOT NULL CONSTRAINT DF_TABLES_Status DEFAULT 'Free'
);

CREATE TABLE dbo.BILLS
(
    BillId          INT             IDENTITY(1,1) NOT NULL CONSTRAINT PK_BILLS PRIMARY KEY,
    PaymentTime     DATETIME        NULL,
    PaymentType     NVARCHAR(2000)  NULL,
    TipAmount       INT             NOT NULL CONSTRAINT DF_BILLS_TipAmount DEFAULT 0,
    Feedback        NVARCHAR(2000)  NULL CONSTRAINT DF_BILLS_Feedback DEFAULT ''
);

CREATE TABLE dbo.ORDERS
(
    OrderId         INT             IDENTITY(1,1) NOT NULL CONSTRAINT PK_ORDERS PRIMARY KEY,
    PlacementTime   DATETIME        NOT NULL,
    EmployeeNumber  INT             NOT NULL,
    TableId         INT             NOT NULL,
    BillId          INT             NULL,
    CONSTRAINT FK_ORDER_EMPLOYEE FOREIGN KEY (EmployeeNumber)
        REFERENCES dbo.EMPLOYEES (EmployeeNumber) ON UPDATE CASCADE,
    CONSTRAINT FK_ORDER_TABLE FOREIGN KEY (TableId)
        REFERENCES dbo.[TABLES] (TableId) ON UPDATE CASCADE,
    CONSTRAINT FK_ORDER_BILL FOREIGN KEY (BillId)
        REFERENCES dbo.BILLS (BillId) ON UPDATE CASCADE
);

CREATE TABLE dbo.MENU_CATEGORIES
(
    CategoryCode    NCHAR(2)        NOT NULL CONSTRAINT PK_MENU_CATEGORIES PRIMARY KEY,
    [Name]          NVARCHAR(2000)  NOT NULL,
    NumericOrder    INT             NOT NULL
);

CREATE TABLE dbo.MENU_CARDS
(
    CardCode        NCHAR(2)        NOT NULL CONSTRAINT PK_MENU_CARDS PRIMARY KEY,
    [Name]          NVARCHAR(2000)  NOT NULL
);

CREATE TABLE dbo.MENU_ITEMS
(
    ItemId          INT             IDENTITY(1,1) NOT NULL CONSTRAINT PK_MENU_ITEMS PRIMARY KEY,
    [Name]          NVARCHAR(2000)  NOT NULL,
    ShortName       NVARCHAR(2000)  NULL,
    StockQuantity   INT             NOT NULL,
    [Type]          NVARCHAR(2000)  NOT NULL,
    Price           DECIMAL(10,2)   NOT NULL,
    CategoryCode    NCHAR(2)        NOT NULL,
    CONSTRAINT FK_ITEM_CATEGORY FOREIGN KEY (CategoryCode)
        REFERENCES dbo.MENU_CATEGORIES (CategoryCode) ON UPDATE CASCADE
);

CREATE TABLE dbo.CARD_ITEMS
(
    ItemId          INT             NOT NULL,
    CardCode        NCHAR(2)        NOT NULL,
    CONSTRAINT PK_CARD_ITEMS PRIMARY KEY (ItemId, CardCode),
    CONSTRAINT FK_CARD_ITEMS_ITEM FOREIGN KEY (ItemId)
        REFERENCES dbo.MENU_ITEMS (ItemId) ON UPDATE CASCADE,
    CONSTRAINT FK_CARD_ITEMS_CARD FOREIGN KEY (CardCode)
        REFERENCES dbo.MENU_CARDS (CardCode) ON UPDATE CASCADE
);

CREATE TABLE dbo.ORDER_ITEMS
(
    OrderItemId     INT             IDENTITY(1,1) NOT NULL CONSTRAINT PK_ORDER_ITEMS PRIMARY KEY,
    OrderId         INT             NOT NULL,
    ItemId          INT             NOT NULL,
    [Status]        NVARCHAR(2000)  NOT NULL CONSTRAINT DF_ORDER_ITEMS_Status DEFAULT 'Opened',
    [Count]         INT             NOT NULL CONSTRAINT DF_ORDER_ITEMS_Count DEFAULT 1,
    Comment         NVARCHAR(2000)  NOT NULL CONSTRAINT DF_ORDER_ITEMS_Comment DEFAULT '',
    CONSTRAINT FK_ORDER_CONTENT_ORDER FOREIGN KEY (OrderId)
        REFERENCES dbo.ORDERS (OrderId) ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT FK_ORDER_CONTENT_ITEM FOREIGN KEY (ItemId)
        REFERENCES dbo.MENU_ITEMS (ItemId) ON UPDATE CASCADE ON DELETE CASCADE
);


/* =====================================================================
   2. SEED DATA
   ===================================================================== */

-- EMPLOYEES
SET IDENTITY_INSERT dbo.EMPLOYEES ON;

-- PIN is 1234 hard-coded for all employees
INSERT INTO dbo.EMPLOYEES (EmployeeNumber, FirstName, LastName, Position, PasswordHash)
VALUES
    (233, N'Maria', N'Caldwell', N'Waiter', N'$2a$11$ii03f6Fp5drXxkUuwoZQGupqWedIGuPIjlJgH1oh5/86EL3T5gIu6'), 
    (322, N'Pierre', N'Dubois', N'Chef', N'$2a$11$VLBbf/sqHfWGQk.yi0Zkm.A7uOrHQGrrNi3QDPfU0DNzP0l2YNgoS'),
    (332, N'Mike', N'Stuart', N'Barman', N'$2a$11$Nfgx.AbaMaXsXRBo9LK2mO9tiUoiRSrtI/ngkxkyHr714R/rko2jm');

SET IDENTITY_INSERT dbo.EMPLOYEES OFF;

-- TABLES
SET IDENTITY_INSERT dbo.[TABLES] ON;

INSERT INTO dbo.[TABLES] (TableId, TableNumber, [Status])
VALUES
    (1, 1, N'Free'),
    (2, 2, N'Free'),
    (3, 3, N'Free'),
    (4, 4, N'Free'),
    (5, 5, N'Free'),
    (6, 6, N'Free'),
    (7, 7, N'Free'),
    (8, 8, N'Free'),
    (9, 9, N'Free'),
    (10, 10, N'Free');

SET IDENTITY_INSERT dbo.[TABLES] OFF;

-- MENU_CARDS
INSERT INTO dbo.MENU_CARDS (CardCode, [Name])
VALUES
    (N'AA', N'Lunch'),
    (N'AB', N'Dinner'),
    (N'AC', N'Drinks');

-- MENU_CATEGORIES
INSERT INTO dbo.MENU_CATEGORIES (CategoryCode, [Name], NumericOrder)
VALUES
    (N'AA', N'Starters', 0),
    (N'AB', N'Entremets', 1),
    (N'AC', N'Mains', 2),
    (N'AD', N'Desserts', 3),
    (N'AE', N'SoftDrinks', 4),
    (N'AF', N'Beers', 5),
    (N'AG', N'Wines', 6),
    (N'AH', N'SpiritDrinks ', 7),
    (N'AK', N'CoffeeTea', 8);

-- MENU_ITEMS
SET IDENTITY_INSERT dbo.MENU_ITEMS ON;

INSERT INTO dbo.MENU_ITEMS (ItemId, [Name], ShortName, StockQuantity, [Type], Price, CategoryCode)
VALUES
    (1, N'Steak tartare with truffle mayonnaise', N'Steak tartare', 0, N'Food', 7.50, N'AA'),
    (2, N'Pate of pheasant with Monegasque onions', N'Pate of pheasant', 10, N'Food', 8.50, N'AA'),
    (3, N'Provencal fish soup with rouille aged cheese and croutons', N'Provencal fish soup', 10, N'Food', 6.50, N'AA'),
    (4, N'Deer stew with red cabbage', N'Deer stew', 100, N'Food', 12.50, N'AC'),
    (5, N'Fried cod with curry sabayon', N'Fried cod', 100, N'Food', 14.50, N'AC'),
    (6, N'Linguini with mushroom sauce', N'Linguini', 100, N'Food', 13.50, N'AC'),
    (7, N'White chocolate and speculoos cake with mandarin', N'White chocolate and speculoos cake', 100, N'Food', 5.50, N'AD'),
    (8, N'Fresh madeleines with fig compote and creme patissier with Grand Marnier', N'Madeleines with fig compote', 100, N'Food', 6.50, N'AD'),
    (9, N'3 types of farmer’s cheeses with rye raisin bread', N'3 types of farmer’s cheeses', 100, N'Food', 5.00, N'AD'),
    (10, N'Veal tartar with tuna mayonnaise and fried mussels', N'Veal tartar', 100, N'Food', 8.50, N'AA'),
    (11, N'Crab salmon cookies with sweet and sour chili sauce', N'Crab salmon cookies', 100, N'Food', 9.00, N'AA'),
    (12, N'Provencal fish soup with rouille and croutons', N'Provencal fish soup (no aged cheese)', 100, N'Food', 6.50, N'AB'),
    (13, N'Pheasant consomme with spring onion and green herbs', N'Pheasant consomme', 100, N'Food', 7.50, N'AB'),
    (14, N'On the skin fried cod fillet with curry-sabayon', N'On the skin fried cod', 100, N'Food', 17.50, N'AC'),
    (15, N'Fried tenderloin with veal gravy with pink peppers', N'Fried tenderloin', 100, N'Food', 22.50, N'AC'),
    (16, N'Venison steak with own stew and red cabbage', N'Venison steak', 100, N'Food', 25.00, N'AA'),
    (17, N'Cafe surprise (Coffee with homemade pralines)', N'Cafe surprise', 100, N'Food', 5.50, N'AD'),
    (18, N'Cherry Baby (Whipped ice cream with warm cherries)', N'Cherry Baby', 100, N'Food', 6.50, N'AD'),
    (19, N'Port e Fromage (different cheeses with a glass of port)', N'Port e Fromage', 100, N'Food', 7.50, N'AD'),
    (20, N'Spa red', NULL, 100, N'NonAlcoholicDrink', 2.50, N'AE'),
    (21, N'Spa green', NULL, 100, N'NonAlcoholicDrink', 2.50, N'AE'),
    (22, N'Coca Cola Light', NULL, 100, N'NonAlcoholicDrink', 2.50, N'AE'),
    (23, N'Coca Cola', NULL, 100, N'NonAlcoholicDrink', 2.50, N'AE'),
    (24, N'Sisi', NULL, 100, N'NonAlcoholicDrink', 2.50, N'AE'),
    (25, N'Tonic', NULL, 100, N'NonAlcoholicDrink', 2.50, N'AE'),
    (26, N'Bitter Lemon', NULL, 100, N'NonAlcoholicDrink', 2.50, N'AE'),
    (27, N'Hertog Jan', NULL, 100, N'AlcoholicDrink', 3.00, N'AF'),
    (28, N'Duvel', NULL, 100, N'AlcoholicDrink', 4.50, N'AF'),
    (29, N'Kriek', NULL, 100, N'AlcoholicDrink', 4.00, N'AF'),
    (30, N'Leffe Triple', NULL, 100, N'AlcoholicDrink', 4.50, N'AF'),
    (31, N'White house wine - Bottle', NULL, 100, N'AlcoholicDrink', 28.50, N'AG'),
    (32, N'White house wine - Glass', NULL, 100, N'AlcoholicDrink', 6.50, N'AG'),
    (33, N'Red house wine - Bottle', NULL, 100, N'AlcoholicDrink', 32.00, N'AG'),
    (34, N'Red house wine - Glass', NULL, 100, N'AlcoholicDrink', 7.50, N'AG'),
    (35, N'Champagne', NULL, 100, N'AlcoholicDrink', 50.00, N'AG'),
    (36, N'Young Jenever', NULL, 100, N'AlcoholicDrink', 3.50, N'AH'),
    (37, N'Whisky', NULL, 100, N'AlcoholicDrink', 5.00, N'AH'),
    (38, N'Rum', NULL, 100, N'AlcoholicDrink', 4.50, N'AH'),
    (39, N'Vieux', NULL, 100, N'AlcoholicDrink', 4.50, N'AH'),
    (40, N'Berenburg', NULL, 100, N'AlcoholicDrink', 3.50, N'AH'),
    (41, N'Coffee', NULL, 100, N'NonAlcoholicDrink', 3.00, N'AK'),
    (42, N'Cappuccino', NULL, 100, N'NonAlcoholicDrink', 3.50, N'AK'),
    (43, N'Espresso', NULL, 100, N'NonAlcoholicDrink', 3.00, N'AK'),
    (44, N'Tea', NULL, 100, N'NonAlcoholicDrink', 2.50, N'AK');

SET IDENTITY_INSERT dbo.MENU_ITEMS OFF;

-- CARD_ITEMS
INSERT INTO dbo.CARD_ITEMS (ItemId, CardCode)
VALUES
    (1, N'AA'),
    (2, N'AA'),
    (2, N'AB'),
    (3, N'AA'),
    (4, N'AA'),
    (5, N'AA'),
    (6, N'AA'),
    (7, N'AA'),
    (8, N'AA'),
    (9, N'AA'),
    (10, N'AB'),
    (11, N'AB'),
    (12, N'AB'),
    (13, N'AB'),
    (14, N'AB'),
    (15, N'AB'),
    (16, N'AB'),
    (17, N'AB'),
    (18, N'AB'),
    (19, N'AB'),
    (20, N'AC'),
    (21, N'AC'),
    (22, N'AC'),
    (23, N'AC'),
    (24, N'AC'),
    (25, N'AC'),
    (26, N'AC'),
    (27, N'AC'),
    (28, N'AC'),
    (29, N'AC'),
    (30, N'AC'),
    (31, N'AC'),
    (32, N'AC'),
    (33, N'AC'),
    (34, N'AC'),
    (35, N'AC'),
    (36, N'AC'),
    (37, N'AC'),
    (38, N'AC'),
    (39, N'AC'),
    (40, N'AC'),
    (41, N'AC'),
    (42, N'AC'),
    (43, N'AC'),
    (44, N'AC');

COMMIT TRANSACTION;