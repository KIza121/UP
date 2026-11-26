/* ============================================================
   Проверочные запросы к ПР №9 и ПР №10 (HelpDesk_Kuzyurin)
   Выполнять по блокам (выделить блок → F5).
   ============================================================ */

/* --- 1. Проверка подключения (ПР №9, задание 6) --- */
SELECT @@SERVERNAME AS ServerName;
SELECT @@VERSION AS ServerVersion;
GO

USE HelpDesk_Kuzyurin;
GO

/* --- 2. Список таблиц (ПР №9, задание 24) --- */
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

/* --- 3. Содержимое таблиц (ПР №9, задание 29) --- */
SELECT * FROM Roles;
SELECT * FROM Users;
SELECT * FROM Categories;
SELECT * FROM Priorities ORDER BY SortOrder;
SELECT * FROM Statuses;
SELECT * FROM Tickets;
GO

/* --- 4. JOIN с понятными названиями (ПР №9, задание 21) --- */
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

/* --- 5. Проверка UNIQUE (ПР №9, задание 22). ДОЛЖНА завершиться ошибкой --- */
INSERT INTO Categories (Name)
VALUES (N'Сеть');
GO

/* --- 6. Проверка FOREIGN KEY (ПР №9, задание 23). ДОЛЖНА завершиться ошибкой --- */
INSERT INTO Tickets
    (UserId, CategoryId, Description, PriorityId, StatusId)
VALUES
    (9999, 3, N'Проверка внешнего ключа', 2, 1);
GO

/* --- 7. Контрольный запрос ПР №10 (задание 4) --- */
SELECT
    @@SERVERNAME AS ServerName,
    DB_NAME() AS DatabaseName,
    @@VERSION AS ServerVersion;
GO

/* --- 8. Количество заявок (ПР №10, задание 29) --- */
SELECT COUNT(*) AS TicketCount
FROM Tickets;
GO

/* --- 9. Ответственный специалист через LEFT JOIN (ПР №10, задание 34) --- */
SELECT
    t.Id,
    t.Description,
    s.Name AS Status,
    ISNULL(a.FullName, N'не назначен') AS AssignedTo
FROM Tickets t
INNER JOIN Statuses s ON t.StatusId = s.Id
LEFT JOIN Users a ON t.AssignedUserId = a.Id
ORDER BY t.CreatedAt DESC;
GO

/* --- 10. Удаление базы перед проверкой восстановления (ПР №9, задание 27) ---
   ВНИМАНИЕ: выполнять только после того, как HelpDesk_Kuzyurin.sql сохранён!
USE master;
GO
ALTER DATABASE HelpDesk_Kuzyurin SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO
DROP DATABASE HelpDesk_Kuzyurin;
GO
*/
