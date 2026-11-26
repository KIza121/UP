using HelpDesk.Data;
using HelpDesk.Models;
using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace HelpDesk.Views
{
    /// <summary>
    /// Окно редактирования выбранной заявки.
    /// Изменения пока применяются к объекту в памяти;
    /// UPDATE в MS SQL Server будет реализован на следующих занятиях.
    /// </summary>
    public partial class TicketEditWindow : Window
    {
        private readonly Ticket ticket;

        public TicketEditWindow(Ticket ticket)
        {
            InitializeComponent();

            this.ticket = ticket;

            TicketNumberTextBlock.Text = "Заявка №: " + ticket.Id;
            DescriptionTextBox.Text = ticket.Description;

            try
            {
                FillComboBox(CategoryComboBox,
                    "SELECT Id, Name FROM Categories ORDER BY Name",
                    ticket.CategoryId);

                FillComboBox(PriorityComboBox,
                    "SELECT Id, Name FROM Priorities ORDER BY SortOrder",
                    ticket.PriorityId);

                FillComboBox(StatusComboBox,
                    "SELECT Id, Name FROM Statuses ORDER BY Id",
                    ticket.StatusId);
            }
            catch (SqlException ex)
            {
                // Если БД недоступна — показываем хотя бы текущие значения заявки
                AddSingleItem(CategoryComboBox, ticket.Category, ticket.CategoryId);
                AddSingleItem(PriorityComboBox, ticket.Priority, ticket.PriorityId);
                AddSingleItem(StatusComboBox, ticket.Status, ticket.StatusId);

                MessageBox.Show(
                    "Не удалось загрузить справочники из базы данных.\n\n" + ex.Message,
                    "Ошибка базы данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Заполняет ComboBox из справочника (Content — Name, Tag — Id)
        /// и выбирает элемент с указанным Id.
        /// </summary>
        private void FillComboBox(ComboBox comboBox, string sql, int selectedId)
        {
            comboBox.Items.Clear();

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

                        comboBox.Items.Add(item);

                        if ((int)item.Tag == selectedId)
                            comboBox.SelectedItem = item;
                    }
                }
            }
        }

        private static void AddSingleItem(ComboBox comboBox, string name, int id)
        {
            comboBox.Items.Clear();

            ComboBoxItem item = new ComboBoxItem();
            item.Content = name;
            item.Tag = id;

            comboBox.Items.Add(item);
            comboBox.SelectedIndex = 0;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            ComboBoxItem category = CategoryComboBox.SelectedItem as ComboBoxItem;
            ComboBoxItem priority = PriorityComboBox.SelectedItem as ComboBoxItem;
            ComboBoxItem status = StatusComboBox.SelectedItem as ComboBoxItem;

            if (category == null)
            {
                MessageBox.Show("Выберите категорию заявки.", "Проверка данных",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text))
            {
                MessageBox.Show("Введите описание проблемы.", "Проверка данных",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                DescriptionTextBox.Focus();
                return;
            }

            if (priority == null)
            {
                MessageBox.Show("Выберите приоритет заявки.", "Проверка данных",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (status == null)
            {
                MessageBox.Show("Выберите статус заявки.", "Проверка данных",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Применяем изменения к объекту (отобразятся в DataGrid после Items.Refresh())
            ticket.CategoryId = (int)category.Tag;
            ticket.Category = category.Content.ToString();
            ticket.Description = DescriptionTextBox.Text.Trim();
            ticket.PriorityId = (int)priority.Tag;
            ticket.Priority = priority.Content.ToString();
            ticket.StatusId = (int)status.Tag;
            ticket.Status = status.Content.ToString();
            ticket.UpdatedAt = DateTime.Now;

            MessageBox.Show(
                "Изменения применены.\n" +
                "На следующих занятиях они будут сохраняться в MS SQL Server.",
                "HelpDesk",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
