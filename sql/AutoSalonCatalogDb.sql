USE master;
GO

IF DB_ID(N'AutoSalonCatalogDb') IS NOT NULL
BEGIN
    ALTER DATABASE AutoSalonCatalogDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE AutoSalonCatalogDb;
END
GO

CREATE DATABASE AutoSalonCatalogDb;
GO

USE AutoSalonCatalogDb;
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
    Login NVARCHAR(100) NOT NULL,
    PasswordHash NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_Users_Login UNIQUE (Login),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId)
);
GO

CREATE TABLE dbo.Brands
(
    BrandId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Brands PRIMARY KEY,
    BrandName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Brands_BrandName UNIQUE
);
GO

CREATE TABLE dbo.CarModels
(
    ModelId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CarModels PRIMARY KEY,
    BrandId INT NOT NULL,
    ModelName NVARCHAR(100) NOT NULL,
    CONSTRAINT UQ_CarModels UNIQUE (BrandId, ModelName),
    CONSTRAINT FK_CarModels_Brands FOREIGN KEY (BrandId) REFERENCES dbo.Brands(BrandId)
);
GO

CREATE TABLE dbo.Colors
(
    ColorId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Colors PRIMARY KEY,
    ColorName NVARCHAR(50) NOT NULL CONSTRAINT UQ_Colors_ColorName UNIQUE
);
GO

CREATE TABLE dbo.Cars
(
    CarId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Cars PRIMARY KEY,
    ModelId INT NOT NULL,
    ColorId INT NOT NULL,
    Article NVARCHAR(20) NOT NULL,
    ImageFileName NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    Price DECIMAL(12,2) NOT NULL CONSTRAINT CK_Cars_Price CHECK (Price > 0),
    CONSTRAINT UQ_Cars_Article UNIQUE (Article),
    CONSTRAINT FK_Cars_Models FOREIGN KEY (ModelId) REFERENCES dbo.CarModels(ModelId),
    CONSTRAINT FK_Cars_Colors FOREIGN KEY (ColorId) REFERENCES dbo.Colors(ColorId)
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
        (N'Администратор', N'Иванов Иван Иванович', N'ivan@mail.ru', N'vgrj2345!JJK'),
        (N'Менеджер', N'Петров Петр Петрович', N'petr@mail.ru', N'neuhrn56BG'),
        (N'Клиент', N'Сидорова Анна Сергеевна', N'anna@mail.ru', N'eifdfjUN2343'),
        (N'Администратор', N'Булгаков Михаил Афанасьевич', N'bulg@mail.ru', N'rtg5678FFGH'),
        (N'Менеджер', N'Достоевский Федор Михайлович', N'fedor@mail.ru', N'reu7890hJJJ'),
        (N'Администратор', N'Линус Торвальдс', N'linux@mail.ru', N'RTYYUhb344'),
        (N'Менеджер', N'Толстой Лев Николаевич', N'levtol@mail.ru', N'FVYG64784h'),
        (N'Клиент', N'Пушкин Александр Сергеевич', N'pa111@mail.ru', N'ueu77899hhJ')
) AS s(RoleName, FullName, Login, PasswordHash)
INNER JOIN dbo.Roles AS r ON r.RoleName = s.RoleName;
GO

INSERT INTO dbo.Brands (BrandName)
VALUES (N'Toyota'),
       (N'Kia'),
       (N'Hyundai'),
       (N'Skoda'),
       (N'Lada'),
       (N'Renault'),
       (N'Mazda'),
       (N'BMW');
GO

INSERT INTO dbo.CarModels (BrandId, ModelName)
SELECT b.BrandId, s.ModelName
FROM
(
    VALUES
        (N'Toyota', N'Camry'),
        (N'Kia', N'Rio'),
        (N'Hyundai', N'Solaris'),
        (N'Skoda', N'Octavia'),
        (N'Lada', N'Vesta'),
        (N'Renault', N'Duster'),
        (N'Mazda', N'CX5'),
        (N'BMW', N'X5')
) AS s(BrandName, ModelName)
INNER JOIN dbo.Brands AS b ON b.BrandName = s.BrandName;
GO

INSERT INTO dbo.Colors (ColorName)
VALUES (N'белый'),
       (N'серый'),
       (N'красный'),
       (N'графит');
GO

INSERT INTO dbo.Cars (ModelId, ColorId, Article, ImageFileName, Description, Price)
SELECT m.ModelId,
       clr.ColorId,
       s.Article,
       s.ImageFileName,
       s.Description,
       s.Price
FROM
(
    VALUES
        (N'Toyota', N'Camry', N'белый', N'А567878', N'1.png', N'Среднеразмерный седан бизнес-класса, оснащаемый бензиновыми двигателями 2.0-2.5 л или гибридной силовой установкой в паре с автоматической коробкой передач. Автомобиль отличается высокой надежностью, комфортабельной подвеской и просторным салоном.', 2500000.00),
        (N'Kia', N'Rio', N'серый', N'В098776', N'2.png', N'Компактный автомобиль класса B. Надежный бензиновый двигатель 1.4/1.6 л, механическая или автоматическая КПП. Прост в обслуживании и доступны запчасти.', 2000000.00),
        (N'Hyundai', N'Solaris', N'серый', N'Р647839', N'3.png', N'Бюджетный седан класса B. Двигатели 1.4/1.6 л, расход топлива около 6-7 л на 100 км. Высокая ремонтопригодность и распространенная платформа для ТО.', 1500000.00),
        (N'Skoda', N'Octavia', N'серый', N'Е567489', N'4.png', N'Автомобиль гольф-класса с просторным салоном и багажником. Двигатели 1.4-2.0 л, МКПП, АКПП или робот. Требует качественного обслуживания.', 1000000.00),
        (N'Lada', N'Vesta', N'серый', N'С673890', N'5.png', N'Отечественный автомобиль класса B. Двигатель 1.6/1.8 л, механическая или вариаторная КПП. Доступная стоимость запчастей и простая конструкция.', 1500000.00),
        (N'Renault', N'Duster', N'серый', N'У678900', N'6.png', N'Компактный кроссовер с повышенной проходимостью. Двигатели 1.6/2.0 л, полный или передний привод. Надежная подвеска и высокий спрос на сервис ходовой части.', 1550000.00),
        (N'Mazda', N'CX5', N'красный', N'Х678904', N'7.png', N'Кроссовер среднего класса с технологией SkyActiv. Двигатели 2.0/2.5 л, АКПП и полный привод. Требует качественного масла и своевременной диагностики электроники.', 4000000.00),
        (N'BMW', N'X5', N'графит', N'Е463829', N'8.png', N'Премиальный кроссовер бизнес-класса. Мощные бензиновые и дизельные двигатели 3.0-4.4 л, АКПП и полный привод xDrive. Сложная электроника требует профессиональной диагностики.', 6000000.00)
) AS s(BrandName, ModelName, ColorName, Article, ImageFileName, Description, Price)
INNER JOIN dbo.Brands AS b ON b.BrandName = s.BrandName
INNER JOIN dbo.CarModels AS m ON m.BrandId = b.BrandId AND m.ModelName = s.ModelName
INNER JOIN dbo.Colors AS clr ON clr.ColorName = s.ColorName;
GO

SELECT COUNT(*) AS UsersCount FROM dbo.Users;
SELECT COUNT(*) AS CarsCount FROM dbo.Cars;
GO
