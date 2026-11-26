namespace HelpDesk.Models
{
    /// <summary>
    /// Приоритет заявки (таблица Priorities).
    /// </summary>
    public class Priority
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public int SortOrder { get; set; }
    }
}
