USE master;
GO

IF DB_ID(N'FlowerBoutiqueDb') IS NOT NULL
BEGIN
    ALTER DATABASE FlowerBoutiqueDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FlowerBoutiqueDb;
END
GO

CREATE DATABASE FlowerBoutiqueDb;
GO

USE FlowerBoutiqueDb;
GO

CREATE TABLE dbo.Roles
(
    RoleId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL CONSTRAINT UQ_Roles_RoleName UNIQUE
);
GO

CREATE TABLE dbo.Users
(
    UserId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    RoleId INT NOT NULL,
    FullName NVARCHAR(150) NOT NULL,
    Login NVARCHAR(150) NOT NULL,
    PasswordHash NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_Users_Login UNIQUE (Login),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId)
);
GO

CREATE TABLE dbo.ProductCategories
(
    CategoryId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProductCategories PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL CONSTRAINT UQ_ProductCategories_CategoryName UNIQUE
);
GO

CREATE TABLE dbo.Products
(
    ProductId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
    CategoryId INT NOT NULL,
    ProductName NVARCHAR(150) NOT NULL,
    ImageFileName NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    Price DECIMAL(12,2) NOT NULL CONSTRAINT CK_Products_Price CHECK (Price > 0),
    CONSTRAINT FK_Products_ProductCategories FOREIGN KEY (CategoryId) REFERENCES dbo.ProductCategories(CategoryId)
);
GO

INSERT INTO dbo.Roles (RoleName)
VALUES (N'Администратор'),
       (N'Менеджер'),
       (N'Клиент');
GO

INSERT INTO dbo.Users (RoleId, FullName, Login, PasswordHash)
SELECT r.RoleId, s.FullName, s.Login, s.PasswordHash
FROM
(
    VALUES
        (N'Администратор', N'Иванова Анастасия Викторовна', N'admin.iv@flora-boutique.ru', N'vgrj2345!JJK'),
        (N'Менеджер', N'Петров Дмитрий Сергеевич', N'd.petrov@flora-boutique.ru', N'neuhrn56BG'),
        (N'Клиент', N'Смирнова Ольга Игоревна', N'o.smirnova@flora-boutique.ru', N'eifdfjUN2343'),
        (N'Администратор', N'Ковалев Артем Максимович', N'a.kovalev@flora-boutique.ru', N'rtg5678FFGH'),
        (N'Менеджер', N'Лебедева Екатерина Павловна', N'e.lebedeva@flora-boutique.ru', N'reu7890hJJJ'),
        (N'Администратор', N'Новиков Илья Александрович', N'i.novikov@flora-boutique.ru', N'RTYYUhb344'),
        (N'Менеджер', N'Захарова Марина Олеговна', N'm.zakharova@flora-boutique.ru', N'FVYG64784h'),
        (N'Клиент', N'Волкова Анна Сергеевна', N'anna.volkova@email.com', N'ueu77899hhJ')
) AS s(RoleName, FullName, Login, PasswordHash)
JOIN dbo.Roles r ON r.RoleName = s.RoleName;
GO

INSERT INTO dbo.ProductCategories (CategoryName)
VALUES (N'Букеты'),
       (N'Комнатные растения'),
       (N'Сопутствующие товары');
GO

INSERT INTO dbo.Products (CategoryId, ProductName, ImageFileName, Description, Price)
SELECT c.CategoryId, p.ProductName, p.ImageFileName, p.Description, p.Price
FROM
(
    VALUES
        (N'Букеты', N'Розы', N'1.jpg', N'Розы сорта Freedom, длина 70 см, цвет красный', 5000.00),
        (N'Букеты', N'Хризантемы', N'2.jpg', N'Хризантема Santini, ветка с 5-7 бутонами, цвет белый', 3000.00),
        (N'Букеты', N'Пионы и розы', N'3.jpg', N'Свадебный букет из пионов и розовых роз, диаметр 25 см', 8000.00),
        (N'Букеты', N'Тюльпаны', N'4.jpg', N'Тюльпаны махровые, длина 50 см, цвет фиолетовый', 7500.00),
        (N'Комнатные растения', N'Фаленопсис', N'5.jpg', N'Фаленопсис белый в керамическом горшке, 3 стрелки', 9000.00),
        (N'Сопутствующие товары', N'Грунт', N'6.jpg', N'Грунт для цветов, 5 л', 1025.00),
        (N'Букеты', N'Герберы, альстромерии, хризантемы', N'7.jpg', N'Яркий букет из гербер, альстромерий и хризантем', 1150.00),
        (N'Букеты', N'Гипсофилы', N'8.jpg', N'Пучок гипсофилы, объемный, идеален для дополнения букетов', 1275.00)
) AS p(CategoryName, ProductName, ImageFileName, Description, Price)
JOIN dbo.ProductCategories c ON c.CategoryName = p.CategoryName;
GO

SELECT COUNT(*) AS UsersCount FROM dbo.Users;
SELECT COUNT(*) AS ProductsCount FROM dbo.Products;
GO
