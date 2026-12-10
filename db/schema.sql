IF DB_ID(N'MarketplaceDB') IS NOT NULL
BEGIN
    ALTER DATABASE MarketplaceDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE MarketplaceDB;
END
GO

CREATE DATABASE MarketplaceDB;
GO

USE MarketplaceDB;
GO

CREATE TABLE Role
(
    ID   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE AppUser
(
    ID       INT IDENTITY(1,1) PRIMARY KEY,
    Login    NVARCHAR(50)  NOT NULL UNIQUE,
    PassHash NVARCHAR(200) NOT NULL,
    RoleID   INT NOT NULL REFERENCES Role(ID)
);

CREATE TABLE Category
(
    ID   INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Product
(
    ID            INT IDENTITY(1,1) PRIMARY KEY,
    Name          NVARCHAR(150)  NOT NULL,
    Description   NVARCHAR(1000) NULL,
    Price         DECIMAL(10,2)  NOT NULL CHECK (Price >= 0),
    CategoryID    INT NOT NULL REFERENCES Category(ID),
    ImagePath     NVARCHAR(200)  NULL,
    StockQuantity INT NOT NULL CHECK (StockQuantity >= 0),
    PackQuantity  INT NULL CHECK (PackQuantity > 0),
    IsAvailable   BIT NOT NULL DEFAULT 1
);

CREATE TABLE Review
(
    ID          INT IDENTITY(1,1) PRIMARY KEY,
    ProductID   INT NOT NULL REFERENCES Product(ID),
    UserID      INT NOT NULL REFERENCES AppUser(ID),
    Rating      INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Text        NVARCHAR(1000) NULL,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
    UNIQUE (ProductID, UserID)
);

CREATE TABLE Favorite
(
    UserID    INT NOT NULL REFERENCES AppUser(ID),
    ProductID INT NOT NULL REFERENCES Product(ID),
    PRIMARY KEY (UserID, ProductID)
);

CREATE TABLE CartItem
(
    UserID    INT NOT NULL REFERENCES AppUser(ID),
    ProductID INT NOT NULL REFERENCES Product(ID),
    Quantity  INT NOT NULL CHECK (Quantity > 0),
    PRIMARY KEY (UserID, ProductID)
);

CREATE TABLE PickupPoint
(
    ID       INT IDENTITY(1,1) PRIMARY KEY,
    Address  NVARCHAR(300) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE DeliveryType
(
    ID   INT PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE OrderStatus
(
    ID   INT PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE [Order]
(
    ID              INT IDENTITY(1,1) PRIMARY KEY,
    UserID          INT NOT NULL REFERENCES AppUser(ID),
    CreatedDate     DATETIME NOT NULL DEFAULT GETDATE(),
    DeliveryTypeID  INT NOT NULL REFERENCES DeliveryType(ID),
    DeliveryAddress NVARCHAR(300) NULL,
    PickupPointID   INT NULL REFERENCES PickupPoint(ID),
    StatusID        INT NOT NULL REFERENCES OrderStatus(ID),
    CHECK ((DeliveryTypeID = 1 AND DeliveryAddress IS NOT NULL AND PickupPointID IS NULL)
        OR (DeliveryTypeID = 2 AND PickupPointID IS NOT NULL AND DeliveryAddress IS NULL))
);

CREATE TABLE OrderItem
(
    OrderID   INT NOT NULL REFERENCES [Order](ID),
    ProductID INT NOT NULL REFERENCES Product(ID),
    Quantity  INT NOT NULL CHECK (Quantity > 0),
    Price     DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (OrderID, ProductID)
);
GO

INSERT INTO Role (Name) VALUES (N'Пользователь'), (N'Администратор');

INSERT INTO AppUser (Login, PassHash, RoleID) VALUES
(N'admin', N'AQAAAAIAAYagAAAAEIPcIJkoPKgiK//NVLxLNLBUPKjcwYD0uZwskNTuACjwrICCWcRfYNvm7NBEdfsYVA==', 2),
(N'user',  N'AQAAAAIAAYagAAAAEMHgXaLGVCDv6yW3gm+8b3aQYswz9TdEW4rr4AmOiyA2l1Qu76ugYJyxkK99fYuiMQ==', 1);

INSERT INTO Category (Name) VALUES (N'Офис и учёба'), (N'Кухня'), (N'Гаджеты'), (N'Сладости');

INSERT INTO Product (Name, Description, Price, CategoryID, ImagePath, StockQuantity, PackQuantity, IsAvailable) VALUES
(N'Карандаш HB',             N'Чернографитный карандаш средней твёрдости с ластиком.',      25.00, 1, N'pencil.png',     300, NULL, 1),
(N'Ластик-клячка',           N'Мягкий ластик, принимает любую форму, не крошится.',          60.00, 1, N'eraser.png',      80, NULL, 1),
(N'Скрепки 28 мм',           N'Металлические скрепки в картонной коробке.',                  55.00, 1, N'clips.png',      150,  100, 1),
(N'Текстовыделители',        N'Набор маркеров: жёлтый, зелёный, розовый, оранжевый.',      240.00, 1, N'markers.png',     40,    4, 1),
(N'Прихватка силиконовая',   N'Выдерживает до 230 °C, не скользит в руке.',                180.00, 2, N'potholder.png',   35, NULL, 1),
(N'Пакеты zip-lock',         N'Пакеты с застёжкой 15×20 см для хранения продуктов.',       130.00, 2, N'ziplock.png',     60,   50, 1),
(N'Кухонный таймер',         N'Механический таймер на 60 минут.',                          390.00, 2, N'timer.png',        0, NULL, 1),
(N'Кабель Lightning 1 м',    N'Кабель для зарядки iPhone в тканевой оплётке.',             450.00, 3, N'cable.png',       25, NULL, 1),
(N'Батарейки AA',            N'Щелочные батарейки, подходят для пультов и игрушек.',       320.00, 3, N'batteries.png',   70,    4, 1),
(N'Держатель для телефона',  N'Крепится на решётку дефлектора в машине.',                  690.00, 3, N'holder.png',      15, NULL, 1),
(N'Мармелад жевательный',    N'Фруктовый мармелад, 100 г.',                                 95.00, 4, N'gummies.png',    120, NULL, 1),
(N'Шоколад горький 70%',     N'Плитка горького шоколада, 90 г.',                           160.00, 4, N'chocolate.png',   50, NULL, 0);

INSERT INTO PickupPoint (Address, IsActive) VALUES
(N'ул. Садовая, д. 12', 1),
(N'пр-т Победы, д. 45', 1),
(N'ул. Школьная, д. 3', 0);

INSERT INTO DeliveryType (ID, Name) VALUES (1, N'Доставка по адресу'), (2, N'Самовывоз из ПВЗ');

INSERT INTO OrderStatus (ID, Name) VALUES
(1, N'Оформлен'),
(2, N'В обработке'),
(3, N'Передан в доставку'),
(4, N'Готов к выдаче'),
(5, N'Получен'),
(6, N'Отменён');

INSERT INTO Review (ProductID, UserID, Rating, Text, CreatedDate) VALUES
(8,  2, 5, N'Заряжает быстро, оплётка крепкая.', DATEADD(DAY, -6, GETDATE())),
(8,  1, 4, N'Нормальный кабель, но коротковат.', DATEADD(DAY, -4, GETDATE())),
(1,  2, 4, N'Обычный карандаш, ластик стирает.', DATEADD(DAY, -9, GETDATE())),
(11, 2, 5, N'Очень вкусный, беру уже третий раз.', DATEADD(DAY, -2, GETDATE()));

INSERT INTO [Order] (UserID, CreatedDate, DeliveryTypeID, DeliveryAddress, PickupPointID, StatusID) VALUES
(2, DATEADD(DAY, -10, GETDATE()), 2, NULL, 1, 5),
(2, DATEADD(DAY, -3, GETDATE()), 1, N'ул. Ленина, д. 7, кв. 15', NULL, 3);

INSERT INTO OrderItem (OrderID, ProductID, Quantity, Price) VALUES
(1, 1, 5, 20.00),
(1, 11, 2, 95.00),
(2, 10, 1, 690.00);
GO
