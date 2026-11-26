using HelpDesk.Data;
using HelpDesk.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace HelpDesk.Views
{
    /// <summary>
    /// Главное окно: список заявок, поиск, фильтр, добавление, редактирование, удаление.
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string AllStatusesItem = "Все";

        // Список заявок, загруженных из MS SQL Server (ПР №10)
        private List<Ticket> tickets = new List<Ticket>();

        public MainWindow() : this("admin")
        {
        }

        public MainWindow(string login)
        {
            InitializeComponent();

            CurrentUserTextBlock.Text = "Пользователь: " + login;
            CurrentDateTextBlock.Text = DateTime.Now.ToString("dd.MM.yyyy");

            // ПР №10, задание 9: TestDatabaseConnection() вызывался временно
            // для первой проверки соединения. После проверки вызов не нужен.
            // TestDatabaseConnection();

            SafeLoadTickets();
            SafeLoadStatuses();
        }

        // ===================== ПР №10. Работа с БД =====================

        /// <summary>
        /// Временный метод проверки соединения с SQL Server (ПР №10, задание 8).
        /// </summary>
        private void TestDatabaseConnection()
        {
            try
            {
                using (SqlConnection connection = Database.GetConnection())
                {
                    connection.Open();

                    MessageBox.Show(
                        "Подключение к базе данных выполнено успешно.",
                        "HelpDesk",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Ошибка подключения к SQL Server:\n" + ex.Message,
                    "HelpDesk",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Загрузка заявок: SELECT + JOIN → SqlDataReader → List&lt;Ticket&gt; → DataGrid.
        /// </summary>
        private void LoadTickets()
        {
            List<Ticket> loaded = new List<Ticket>();

            string sql = @"
                SELECT
                    t.Id,
                    t.UserId,
                    t.CategoryId,
                    c.Name AS Category,
                    t.Description,
                    t.PriorityId,
                    p.Name AS Priority,
                    t.StatusId,
                    s.Name AS Status,
                    t.AssignedUserId,
                    t.CreatedAt,
                    t.UpdatedAt
                FROM Tickets t
                INNER JOIN Categories c ON t.CategoryId = c.Id
                INNER JOIN Priorities p ON t.PriorityId = p.Id
                INNER JOIN Statuses s ON t.StatusId = s.Id
                ORDER BY t.Id DESC;";

            using (SqlConnection connection = Database.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Ticket ticket = new Ticket
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            UserId = Convert.ToInt32(reader["UserId"]),
                            CategoryId = Convert.ToInt32(reader["CategoryId"]),
                            Category = reader["Category"].ToString(),
                            Description = reader["Description"].ToString(),
                            PriorityId = Convert.ToInt32(reader["PriorityId"]),
                            Priority = reader["Priority"].ToString(),
                            StatusId = Convert.ToInt32(reader["StatusId"]),
                            Status = reader["Status"].ToString(),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                        };

                        if (reader["AssignedUserId"] != DBNull.Value)
                            ticket.AssignedUserId = Convert.ToInt32(reader["AssignedUserId"]);

                        if (reader["UpdatedAt"] != DBNull.Value)
                            ticket.UpdatedAt = Convert.ToDateTime(reader["UpdatedAt"]);

                        loaded.Add(ticket);
                    }
                }
            }

            tickets = loaded;
            TicketsDataGrid.ItemsSource = tickets;
            UpdateTicketsCount();
        }

        /// <summary>
        /// Безопасная загрузка заявок: ошибка БД не приводит к аварийному завершению.
        /// </summary>
        private void SafeLoadTickets()
        {
            try
            {
                LoadTickets();
            }
            catch (SqlException ex)
            {
                tickets = new List<Ticket>();
                TicketsDataGrid.ItemsSource = null;
                UpdateTicketsCount();

                MessageBox.Show(
                    "Не удалось загрузить заявки из базы данных.\n\n" +
                    "Проверьте SQL Server, имя базы и строку подключения.\n\n" +
                    ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Загрузка статусов из таблицы Statuses. Пункт «Все» — интерфейсный.
        /// </summary>
        private void LoadStatuses()
        {
            StatusComboBox.Items.Clear();
            StatusComboBox.Items.Add(AllStatusesItem);

            string sql = "SELECT Name FROM Statuses ORDER BY Id";

            using (SqlConnection connection = Database.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        StatusComboBox.Items.Add(reader["Name"].ToString());
                    }
                }
            }

            StatusComboBox.SelectedIndex = 0;
        }

        private void SafeLoadStatuses()
        {
            try
            {
                LoadStatuses();
            }
            catch (SqlException ex)
            {
                // Оставляем хотя бы пункт «Все», чтобы интерфейс работал
                StatusComboBox.Items.Clear();
                StatusComboBox.Items.Add(AllStatusesItem);
                StatusComboBox.SelectedIndex = 0;

                MessageBox.Show(
                    "Не удалось загрузить статусы из базы данных.\n\n" + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // ===================== Поиск и фильтрация (ПР №8) =====================

        /// <summary>
        /// Поиск (по описанию, категории, статусу) и фильтр по статусу работают совместно.
        /// </summary>
        private void ApplyFilters()
        {
            if (tickets == null)
                return;

            string searchText = SearchTextBox.Text.Trim().ToLower();
            string selectedStatus = StatusComboBox.SelectedItem as string;

            IEnumerable<Ticket> result = tickets;

            if (!string.IsNullOrEmpty(searchText))
            {
                result = result.Where(ticket =>
                    Contains(ticket.Description, searchText) ||
                    Contains(ticket.Category, searchText) ||
                    Contains(ticket.Status, searchText));
            }

            if (!string.IsNullOrEmpty(selectedStatus) && selectedStatus != AllStatusesItem)
            {
                result = result.Where(ticket => ticket.Status == selectedStatus);
            }

            TicketsDataGrid.ItemsSource = result.ToList();
            UpdateTicketsCount();
        }

        private static bool Contains(string source, string lowerText)
        {
            return source != null && source.ToLower().Contains(lowerText);
        }

        private void UpdateTicketsCount()
        {
            int shown = TicketsDataGrid.Items.Count;
            int total = tickets == null ? 0 : tickets.Count;

            TicketsCountTextBlock.Text = shown == total
                ? "Заявок: " + total
                : "Показано: " + shown + " из " + total;
        }

        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                ApplyFilters();
        }

        private void StatusComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Во время InitializeComponent/LoadStatuses окно ещё не готово
            if (!IsLoaded)
                return;

            ApplyFilters();
        }

        private void ResetFilterButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Clear();

            StatusComboBox.SelectedIndex = 0;

            TicketsDataGrid.ItemsSource = tickets;
            UpdateTicketsCount();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            SafeLoadTickets();
            ApplyFilters();
        }

        // ===================== Работа с заявками =====================

        private void AddTicketButton_Click(object sender, RoutedEventArgs e)
        {
            TicketCreateWindow window = new TicketCreateWindow();
            window.Owner = this;
            window.ShowDialog();
        }

        private void EditTicketButton_Click(object sender, RoutedEventArgs e)
        {
            OpenEditWindow();
        }

        private void TicketsDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (TicketsDataGrid.SelectedItem != null)
                OpenEditWindow();
        }

        private void OpenEditWindow()
        {
            if (TicketsDataGrid.SelectedItem == null)
            {
                MessageBox.Show(
                    "Сначала выберите заявку.",
                    "Редактирование",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            Ticket selectedTicket =
                TicketsDataGrid.SelectedItem as Ticket;

            if (selectedTicket == null)
            {
                MessageBox.Show(
                    "Не удалось получить данные выбранной заявки.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            TicketEditWindow window =
                new TicketEditWindow(selectedTicket);

            window.Owner = this;

            bool? result = window.ShowDialog();

            if (result == true)
            {
                TicketsDataGrid.Items.Refresh();
            }
        }

        private void DeleteTicketButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверяем наличие выбранной строки
            if (TicketsDataGrid.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите заявку для удаления.",
                    "Удаление",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Просим подтверждение
            MessageBoxResult result =
                MessageBox.Show(
                    "Вы действительно хотите удалить выбранную заявку?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                MessageBox.Show(
                    "На следующих занятиях здесь будет выполняться " +
                    "удаление записи из MS SQL Server.",
                    "HelpDesk",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result =
                MessageBox.Show(
                    "Выйти из учётной записи?",
                    "HelpDesk",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            LoginWindow loginWindow =
                new LoginWindow();

            loginWindow.Show();

            Close();
        }
    }
}
