# HelpDesk

Информационная система регистрации и обработки заявок технической поддержки колледжа.

Учебная практика, ПМ «Сопровождение и обслуживание программного обеспечения компьютерных систем».
Автор: **Кузюрин Иван Андреевич**, группа **ИСП2191**.

## Технологии

- C#, WPF (XAML), .NET Framework 4.7.2
- MS SQL Server 2022 Express (экземпляр `SQLEXPRESS`)
- ADO.NET (`System.Data.SqlClient`)
- Visual Studio 2019/2022

## Структура репозитория

```
HelpDesk
├── Документация        — отчёты ПР №1–10 и План_внедрения_HelpDesk.docx
├── База_данных         — HelpDesk_Kuzyurin.sql (схема + данные), проверочные запросы
└── Исходный_код        — решение HelpDesk.sln (WPF-проект)
    └── HelpDesk
        ├── Views       — LoginWindow, MainWindow, TicketCreateWindow, TicketEditWindow
        ├── Models      — User, Ticket, Category, Status, Priority
        ├── Data        — Database (строка подключения, SqlConnection)
        ├── Services    — AuthService
        └── Helpers
```

## Запуск

1. Убедиться, что служба **SQL Server (SQLEXPRESS)** запущена (`services.msc`).
2. В SSMS подключиться к `localhost\SQLEXPRESS` (Windows Authentication),
   открыть `База_данных/HelpDesk_Kuzyurin.sql` и выполнить (F5) — будет создана база `HelpDesk_Kuzyurin`.
3. Открыть `Исходный_код/HelpDesk.sln` в Visual Studio и запустить (F5).
4. Временная учётная запись: **admin / 12345**.

Строка подключения находится в `Исходный_код/HelpDesk/Data/Database.cs`.

## Что реализовано

| ПР | Результат |
|----|-----------|
| 1–5 | Анализ, цели, системные требования, календарный план, риски, план внедрения |
| 6 | Спецификация требований HelpDesk 1.0 |
| 7 | Каркас WPF-проекта, окна, модели, временная авторизация |
| 8 | Интерфейс: стили, DataGrid, поиск + фильтр, проверки, выход, цветовое выделение строк |
| 9 | База данных: 6 таблиц, PK/FK/UNIQUE/DEFAULT, тестовые данные, SQL-скрипт |
| 10 | Подключение через ADO.NET: заявки и справочники загружаются из SQL Server |


