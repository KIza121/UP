/* ============================================================
   HelpDesk — база данных HelpDesk_Kuzyurin
   Практическая работа №9. Автор: Кузюрин Иван Андреевич
   Сервер: localhost\SQLEXPRESS (SQL Server 2022 Express)
   Содержимое: создание базы, таблиц, ключей, ограничений
               и тестовых данных (Schema and data).
   Пароли в таблице Users — учебные заглушки TEMP_*, а не реальные пароли.
   ============================================================ */

USE [master];
GO

IF DB_ID(N'HelpDesk_Kuzyurin') IS NULL
    CREATE DATABASE [HelpDesk_Kuzyurin];
GO

USE [HelpDesk_Kuzyurin];
GO

/* ---------- Таблица Roles ---------- */
CREATE TABLE [dbo].[Roles]
(
    [Id]   INT IDENTITY(1,1) NOT NULL,
    [Name] NVARCHAR(50)      NOT NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([Id]),
    CONSTRAINT [UQ_Roles_Name] UNIQUE ([Name])
);
GO

/* ---------- Таблица Categories ---------- */
CREATE TABLE [dbo].[Categories]
(
    [Id]   INT IDENTITY(1,1) NOT NULL,
    [Name] NVARCHAR(100)     NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id]),
    CONSTRAINT [UQ_Categories_Name] UNIQUE ([Name])
);
GO

/* ---------- Таблица Priorities ---------- */
CREATE TABLE [dbo].[Priorities]
(
    [Id]        INT IDENTITY(1,1) NOT NULL,
    [Name]      NVARCHAR(50)      NOT NULL,
    [SortOrder] INT               NOT NULL,
    CONSTRAINT [PK_Priorities] PRIMARY KEY ([Id]),
    CONSTRAINT [UQ_Priorities_Name] UNIQUE ([Name])
);
GO

/* ---------- Таблица Statuses ---------- */
CREATE TABLE [dbo].[Statuses]
(
    [Id]   INT IDENTITY(1,1) NOT NULL,
    [Name] NVARCHAR(50)      NOT NULL,
    CONSTRAINT [PK_Statuses] PRIMARY KEY ([Id]),
    CONSTRAINT [UQ_Statuses_Name] UNIQUE ([Name])
);
GO

/* ---------- Таблица Users ---------- */
CREATE TABLE [dbo].[Users]
(
    [Id]           INT IDENTITY(1,1) NOT NULL,
    [Login]        NVARCHAR(50)      NOT NULL,
    [PasswordHash] NVARCHAR(255)     NOT NULL,
    [FullName]     NVARCHAR(150)     NOT NULL,
    [RoleId]       INT               NOT NULL,
    [IsActive]     BIT               NOT NULL CONSTRAINT [DF_Users_IsActive] DEFAULT (1),
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id]),
    CONSTRAINT [UQ_Users_Login] UNIQUE ([Login]),
    CONSTRAINT [FK_Users_Roles]
        FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles]([Id])
);
GO

/* ---------- Таблица Tickets ---------- */
CREATE TABLE [dbo].[Tickets]
(
    [Id]             INT IDENTITY(1,1) NOT NULL,
    [UserId]         INT               NOT NULL,
    [CategoryId]     INT               NOT NULL,
    [Description]    NVARCHAR(1000)    NOT NULL,
    [PriorityId]     INT               NOT NULL,
    [StatusId]       INT               NOT NULL,
    [AssignedUserId] INT               NULL,
    [CreatedAt]      DATETIME2         NOT NULL CONSTRAINT [DF_Tickets_CreatedAt] DEFAULT (SYSDATETIME()),
    [UpdatedAt]      DATETIME2         NULL,
    CONSTRAINT [PK_Tickets] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Tickets_Users]
        FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id]),
    CONSTRAINT [FK_Tickets_Categories]
        FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[Categories]([Id]),
    CONSTRAINT [FK_Tickets_Priorities]
        FOREIGN KEY ([PriorityId]) REFERENCES [dbo].[Priorities]([Id]),
    CONSTRAINT [FK_Tickets_Statuses]
        FOREIGN KEY ([StatusId]) REFERENCES [dbo].[Statuses]([Id]),
    CONSTRAINT [FK_Tickets_AssignedUser]
        FOREIGN KEY ([AssignedUserId]) REFERENCES [dbo].[Users]([Id])
);
GO

/* ============================================================
   Данные
   ============================================================ */

SET IDENTITY_INSERT [dbo].[Roles] ON;
INSERT INTO [dbo].[Roles] ([Id], [Name]) VALUES
(1, N'Пользователь'),
(2, N'Специалист'),
(3, N'Администратор');
SET IDENTITY_INSERT [dbo].[Roles] OFF;
GO

SET IDENTITY_INSERT [dbo].[Categories] ON;
INSERT INTO [dbo].[Categories] ([Id], [Name]) VALUES
(1, N'Оборудование'),
(2, N'Программное обеспечение'),
(3, N'Сеть'),
(4, N'Учётная запись'),
(5, N'Периферия'),
(6, N'Другое');
SET IDENTITY_INSERT [dbo].[Categories] OFF;
GO

SET IDENTITY_INSERT [dbo].[Priorities] ON;
INSERT INTO [dbo].[Priorities] ([Id], [Name], [SortOrder]) VALUES
(1, N'Низкий', 1),
(2, N'Средний', 2),
(3, N'Высокий', 3);
SET IDENTITY_INSERT [dbo].[Priorities] OFF;
GO

SET IDENTITY_INSERT [dbo].[Statuses] ON;
INSERT INTO [dbo].[Statuses] ([Id], [Name]) VALUES
(1, N'Новая'),
(2, N'В работе'),
(3, N'Выполнена'),
(4, N'Отклонена');
SET IDENTITY_INSERT [dbo].[Statuses] OFF;
GO

SET IDENTITY_INSERT [dbo].[Users] ON;
INSERT INTO [dbo].[Users] ([Id], [Login], [PasswordHash], [FullName], [RoleId], [IsActive]) VALUES
(1, N'admin',    N'TEMP_ADMIN',   N'Администратор системы',            3, 1),
(2, N'support1', N'TEMP_SUPPORT', N'Специалист технической поддержки', 2, 1),
(3, N'user1',    N'TEMP_USER',    N'Тестовый пользователь',            1, 1);
SET IDENTITY_INSERT [dbo].[Users] OFF;
GO

SET IDENTITY_INSERT [dbo].[Tickets] ON;
INSERT INTO [dbo].[Tickets]
    ([Id], [UserId], [CategoryId], [Description], [PriorityId], [StatusId], [AssignedUserId], [CreatedAt], [UpdatedAt])
VALUES
(1, 3, 3, N'Нет доступа в Интернет',             3, 1, NULL, '2026-11-10T09:15:00', NULL),
(2, 3, 2, N'Не запускается Microsoft Word',       2, 2, 2,    '2026-11-10T10:40:00', NULL),
(3, 3, 1, N'Не включается компьютер',             3, 2, 2,    '2026-11-11T08:05:00', NULL),
(4, 3, 5, N'Не работает принтер',                 2, 1, NULL, '2026-11-11T13:20:00', NULL),
(5, 3, 4, N'Не удаётся войти в учётную запись',   3, 4, 2,    '2026-11-12T11:00:00', NULL);
SET IDENTITY_INSERT [dbo].[Tickets] OFF;
GO

/* Контрольный запрос: заявки с понятными названиями */
SELECT
    t.Id,
    u.FullName    AS [Пользователь],
    c.Name        AS [Категория],
    t.Description AS [Описание],
    p.Name        AS [Приоритет],
    s.Name        AS [Статус],
    t.CreatedAt   AS [Дата создания]
FROM Tickets AS t
INNER JOIN Users      AS u ON t.UserId     = u.Id
INNER JOIN Categories AS c ON t.CategoryId = c.Id
INNER JOIN Priorities AS p ON t.PriorityId = p.Id
INNER JOIN Statuses   AS s ON t.StatusId   = s.Id;
GO
