using HelpDesk.Data;
using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace HelpDesk.Views
{
    /// <summary>
    /// Окно создания новой заявки.
    /// </summary>
    public partial class TicketCreateWindow : Window
    {
        public TicketCreateWindow()
        {
            InitializeComponent();

            try
            {
                LoadCategories();
                LoadPriorities();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить справочники из базы данных.\n\n" + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Категории из таблицы Categories. Content — название, Tag — Id.
        /// Первый элемент — неактивная подсказка «Выберите категорию».
        /// </summary>
        private void LoadCategories()
        {
            CategoryComboBox.Items.Clear();

            ComboBoxItem hint = new ComboBoxItem();
            hint.Content = "Выберите категорию";
            hint.IsEnabled = false;
            CategoryComboBox.Items.Add(hint);
            CategoryComboBox.SelectedIndex = 0;

            string sql = "SELECT Id, Name FROM Categories ORDER BY Name";

            using (SqlConnection connection = Database.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ComboBoxItem item = new ComboBoxItem();
                        item.Content = reader["Name"].ToString();
                        item.Tag = Convert.ToInt32(reader["Id"]);

                        CategoryComboBox.Items.Add(item);
                    }
                }
            }
        }

        /// <summary>
        /// Приоритеты из таблицы Priorities в порядке SortOrder. По умолчанию — «Средний».
        /// </summary>
        private void LoadPriorities()
        {
            PriorityComboBox.Items.Clear();

            string sql = @"
                SELECT Id, Name
                FROM Priorities
                ORDER BY SortOrder";

            using (SqlConnection connection = Database.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ComboBoxItem item = new ComboBoxItem();
                        item.Content = reader["Name"].ToString();
                        item.Tag = Convert.ToInt32(reader["Id"]);

                        PriorityComboBox.Items.Add(item);

                        if (item.Content.ToString() == "Средний")
                            PriorityComboBox.SelectedItem = item;
                    }
                }
            }

            if (PriorityComboBox.SelectedItem == null && PriorityComboBox.Items.Count > 0)
                PriorityComboBox.SelectedIndex = 0;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверка категории (индекс 0 — подсказка)
            if (CategoryComboBox.SelectedIndex <= 0)
            {
                MessageBox.Show(
                    "Выберите категорию заявки.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Проверка описания
            if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text))
            {
                MessageBox.Show(
                    "Введите описание проблемы.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                DescriptionTextBox.Focus();
                return;
            }

            // Проверка приоритета
            if (PriorityComboBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите приоритет заявки.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Пока данные в БД не сохраняем (INSERT будет реализован на следующих занятиях).
            // Id категории и приоритета уже доступны через Tag выбранных элементов.
            MessageBox.Show(
                "Данные заявки заполнены корректно.\n" +
                "На следующих занятиях заявка будет сохраняться в MS SQL Server.",
                "HelpDesk",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
