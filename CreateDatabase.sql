-- Запустите этот скрипт в SQL Server Management Studio

CREATE DATABASE KaraokeClub;
GO

USE KaraokeClub;
GO

-- Комнаты
CREATE TABLE Rooms (
    RoomId INT PRIMARY KEY IDENTITY,
    RoomName NVARCHAR(50) NOT NULL,
    Capacity INT NOT NULL,
    PricePerHour DECIMAL(10,2) NOT NULL
);

-- Записи (бронирования комнат)
CREATE TABLE Bookings (
    BookingId INT PRIMARY KEY IDENTITY,
    RoomId INT FOREIGN KEY REFERENCES Rooms(RoomId),
    ClientName NVARCHAR(100) NOT NULL,
    Phone NVARCHAR(20),
    StartTime DATETIME NOT NULL,
    EndTime DATETIME NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Активна' -- Активна / Завершена / Отменена
);

-- Закуски (склад)
CREATE TABLE Snacks (
    SnackId INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(100) NOT NULL,
    Quantity INT NOT NULL DEFAULT 0,
    Unit NVARCHAR(20) NOT NULL DEFAULT 'шт',
    Price DECIMAL(10,2) NOT NULL
);

-- Акции
CREATE TABLE Promotions (
    PromotionId   INT PRIMARY KEY IDENTITY,
    Title         NVARCHAR(100) NOT NULL,
    Description   NVARCHAR(500),
    TargetType    NVARCHAR(20)  NOT NULL DEFAULT N'Комната', -- Комната / Закуска / Любая
    Discount      INT           NOT NULL DEFAULT 0,          -- % скидки
    StartDate     DATE          NOT NULL,
    EndDate       DATE          NOT NULL,
    IsActive      BIT           NOT NULL DEFAULT 1
);

-- Сотрудники
CREATE TABLE Employees (
    EmployeeId INT PRIMARY KEY IDENTITY,
    FullName NVARCHAR(100) NOT NULL,
    Position NVARCHAR(50) NOT NULL,
    Phone NVARCHAR(20),
    IsWorking BIT NOT NULL DEFAULT 0  -- 1 = работает сейчас
);

-- Тестовые данные
INSERT INTO Rooms (RoomName, Capacity, PricePerHour) VALUES
    (N'Зал №1 (Малый)', 4,  1200.00),
    (N'Зал №2 (Стандарт)', 8,  2000.00),
    (N'Зал №3 (Средний)', 12, 2800.00),
    (N'Зал №4 (Большой)', 16, 3500.00),
    (N'Зал №5 (VIP)', 20, 5000.00),
    (N'Зал №6 (VIP Люкс)', 30, 7000.00);

INSERT INTO Bookings (RoomId, ClientName, Phone, StartTime, EndTime, Status) VALUES
    (1, N'Иванов Иван',       N'+7-900-111-22-33', GETDATE(),                         DATEADD(HOUR,2,GETDATE()),         N'Активна'),
    (2, N'Петрова Мария',     N'+7-900-444-55-66', GETDATE(),                         DATEADD(HOUR,3,GETDATE()),         N'Активна'),
    (3, N'Сидоров Алексей',   N'+7-900-777-88-99', DATEADD(HOUR,-1,GETDATE()),        DATEADD(HOUR,1,GETDATE()),         N'Активна'),
    (4, N'Кузнецова Ольга',   N'+7-901-222-33-44', DATEADD(HOUR,1,GETDATE()),         DATEADD(HOUR,4,GETDATE()),         N'Активна'),
    (5, N'Белов Константин',  N'+7-902-333-44-55', GETDATE(),                         DATEADD(HOUR,5,GETDATE()),         N'Активна'),
    (6, N'Романова Виктория', N'+7-903-444-55-66', DATEADD(HOUR,2,GETDATE()),         DATEADD(HOUR,6,GETDATE()),         N'Активна'),
    (1, N'Тихонов Артём',     N'+7-904-555-66-77', DATEADD(HOUR,-3,GETDATE()),        DATEADD(HOUR,-1,GETDATE()),        N'Завершена'),
    (2, N'Лебедева Наталья',  N'+7-905-666-77-88', DATEADD(HOUR,-5,GETDATE()),        DATEADD(HOUR,-2,GETDATE()),        N'Завершена'),
    (3, N'Орлов Денис',       N'+7-906-777-88-99', DATEADD(HOUR,3,GETDATE()),         DATEADD(HOUR,5,GETDATE()),         N'Активна'),
    (4, N'Захарова Светлана', N'+7-907-888-99-00', DATEADD(HOUR,-1,GETDATE()),        DATEADD(HOUR,2,GETDATE()),         N'Активна'),
    -- завтра
    (1, N'Миронов Егор',      N'+7-908-111-00-11', DATEADD(HOUR,22,GETDATE()),        DATEADD(HOUR,25,GETDATE()),        N'Активна'),
    (2, N'Соловьёва Дарья',   N'+7-908-222-00-22', DATEADD(HOUR,24,GETDATE()),        DATEADD(HOUR,27,GETDATE()),        N'Активна'),
    (5, N'Громов Илья',       N'+7-908-333-00-33', DATEADD(HOUR,26,GETDATE()),        DATEADD(HOUR,30,GETDATE()),        N'Активна'),
    -- послезавтра
    (3, N'Власова Ксения',    N'+7-908-444-00-44', DATEADD(HOUR,48,GETDATE()),        DATEADD(HOUR,51,GETDATE()),        N'Активна'),
    (6, N'Беляев Роман',      N'+7-908-555-00-55', DATEADD(HOUR,50,GETDATE()),        DATEADD(HOUR,55,GETDATE()),        N'Активна'),
    (4, N'Никитина Алина',    N'+7-908-666-00-66', DATEADD(HOUR,52,GETDATE()),        DATEADD(HOUR,56,GETDATE()),        N'Активна');

INSERT INTO Promotions (Title, Description, TargetType, Discount, StartDate, EndDate, IsActive) VALUES
    (N'Утренний час',        N'Скидка на все комнаты с 10:00 до 13:00 в будние дни',             N'Комната', 20, CAST(GETDATE() AS DATE), CAST(DATEADD(DAY,30, GETDATE()) AS DATE),  1),
    (N'Счастливый час',      N'Скидка на все напитки и закуски с 18:00 до 20:00',                N'Закуска', 15, CAST(GETDATE() AS DATE), CAST(DATEADD(DAY,14, GETDATE()) AS DATE),  1),
    (N'VIP-выходные',        N'Скидка на VIP-залы по субботам и воскресеньям',                   N'Комната', 25, CAST(GETDATE() AS DATE), CAST(DATEADD(DAY,60, GETDATE()) AS DATE),  1),
    (N'День рождения',       N'Именинник получает скидку на аренду зала',                        N'Комната', 30, CAST(GETDATE() AS DATE), CAST(DATEADD(DAY,365,GETDATE()) AS DATE),  1),
    (N'Корпоратив',          N'Скидка при бронировании от 4 часов для группы от 10 человек',     N'Любая',   10, CAST(GETDATE() AS DATE), CAST(DATEADD(DAY,90, GETDATE()) AS DATE),  1),
    (N'Закуски в подарок',   N'При аренде VIP-зала от 3 часов — закуски на 500 руб. в подарок',  N'Закуска',  0, CAST(GETDATE() AS DATE), CAST(DATEADD(DAY,20, GETDATE()) AS DATE),  1),
    (N'Летняя акция',        N'Скидка на все залы в июне–августе',                               N'Комната', 15, CONVERT(DATE,'20260601',112), CONVERT(DATE,'20260831',112), 0),
    (N'Новогодняя ночь',     N'Специальная цена на 31 декабря',                                  N'Любая',    0, CONVERT(DATE,'20261231',112), CONVERT(DATE,'20261231',112), 0);

INSERT INTO Snacks (Name, Quantity, Unit, Price) VALUES
    (N'Чипсы Lays', 45, N'шт', 120.00),
    (N'Орешки солёные', 30, N'шт', 80.00),
    (N'Сок апельсиновый', 20, N'л', 150.00),
    (N'Вода минеральная', 60, N'шт', 60.00),
    (N'Пиво Heineken', 24, N'шт', 200.00),
    (N'Нарезка сырная', 10, N'шт', 350.00);

INSERT INTO Employees (FullName, Position, Phone, IsWorking) VALUES
    (N'Козлов Дмитрий',    N'Администратор',    N'+7-900-100-10-01', 1),
    (N'Смирнова Анна',     N'Бармен',           N'+7-900-200-20-02', 1),
    (N'Фёдоров Павел',     N'Охранник',         N'+7-900-300-30-03', 1),
    (N'Новикова Елена',    N'Официант',         N'+7-900-400-40-04', 0),
    (N'Морозов Сергей',    N'Звукорежиссёр',    N'+7-900-500-50-05', 1),
    (N'Волкова Ирина',     N'Официант',         N'+7-900-600-60-06', 1),
    (N'Соколов Андрей',    N'Охранник',         N'+7-900-700-70-07', 0),
    (N'Попова Юлия',       N'Бармен',           N'+7-900-800-80-08', 1),
    (N'Лазарев Михаил',    N'Технический спец.',N'+7-900-900-90-09', 1),
    (N'Крылова Татьяна',   N'Кассир',           N'+7-900-010-01-10', 1),
    (N'Громов Никита',     N'Официант',         N'+7-900-020-02-20', 0),
    (N'Зайцева Валерия',   N'Администратор',    N'+7-900-030-03-30', 1);
GO
