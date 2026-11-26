using System.Data.SqlClient;

namespace HelpDesk.Data
{
    /// <summary>
    /// ПР №10. Единая точка подключения к MS SQL Server через ADO.NET.
    /// </summary>
    public static class Database
    {
        // Windows Authentication — пароль в строке подключения не хранится.
        public static string ConnectionString =
            @"Server=localhost\SQLEXPRESS;" +
            "Database=HelpDesk_Kuzyurin;" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
