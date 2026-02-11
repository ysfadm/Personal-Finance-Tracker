using Microsoft.Data.SqlClient;

namespace Personal_Finance_Tracker.Data
{
    public class DatabaseHelper
    {
        private static string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=FinanceTrackerDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static void InitializeDatabase()
        {
            try
            {
                EnsureDatabaseExists();

                using (var connection = GetConnection())
                {
                    connection.Open();

                    string createUsersTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
                        CREATE TABLE Users (
                            UserId INT PRIMARY KEY IDENTITY(1,1),
                            Username NVARCHAR(50) UNIQUE NOT NULL,
                            PasswordHash NVARCHAR(256) NOT NULL,
                            Salt NVARCHAR(256) NOT NULL,
                            CreatedDate DATETIME DEFAULT GETDATE()
                        )";

                    string createTransactionsTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Transactions')
                        CREATE TABLE Transactions (
                            TransactionId INT PRIMARY KEY IDENTITY(1,1),
                            UserId INT NOT NULL,
                            Type NVARCHAR(20) NOT NULL,
                            Category NVARCHAR(50) NOT NULL,
                            Amount DECIMAL(18,2) NOT NULL,
                            Date DATETIME NOT NULL,
                            Description NVARCHAR(200),
                            FOREIGN KEY (UserId) REFERENCES Users(UserId)
                        )";

                    string createBudgetsTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Budgets')
                        CREATE TABLE Budgets (
                            BudgetId INT PRIMARY KEY IDENTITY(1,1),
                            UserId INT NOT NULL,
                            Category NVARCHAR(50) NOT NULL,
                            Amount DECIMAL(18,2) NOT NULL,
                            Month INT NOT NULL,
                            Year INT NOT NULL,
                            FOREIGN KEY (UserId) REFERENCES Users(UserId),
                            UNIQUE(UserId, Category, Month, Year)
                        )";

                    string createRecurringTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'RecurringTransactions')
                        CREATE TABLE RecurringTransactions (
                            RecurringId INT PRIMARY KEY IDENTITY(1,1),
                            UserId INT NOT NULL,
                            Type NVARCHAR(20) NOT NULL,
                            Category NVARCHAR(50) NOT NULL,
                            Amount DECIMAL(18,2) NOT NULL,
                            Description NVARCHAR(200),
                            Frequency NVARCHAR(20) NOT NULL,
                            StartDate DATETIME NOT NULL,
                            EndDate DATETIME NULL,
                            LastCreated DATETIME NULL,
                            IsActive BIT DEFAULT 1,
                            FOREIGN KEY (UserId) REFERENCES Users(UserId)
                        )";

                    using (var command = new SqlCommand(createUsersTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    using (var command = new SqlCommand(createTransactionsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    using (var command = new SqlCommand(createBudgetsTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    using (var command = new SqlCommand(createRecurringTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"SQL Error: {sqlEx.Message}\n\nError Number: {sqlEx.Number}\n\nPlease ensure SQL Server LocalDB is installed and running.\n\nTo fix:\n1. Open Command Prompt as Administrator\n2. Run: sqllocaldb create MSSQLLocalDB\n3. Run: sqllocaldb start MSSQLLocalDB\n4. Restart the application", 
                    "Database Connection Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
                throw;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization error: {ex.Message}", 
                    "Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
                throw;
            }
        }

        private static void EnsureDatabaseExists()
        {
            string masterConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=False;";

            try
            {
                using (var connection = new SqlConnection(masterConnectionString))
                {
                    connection.Open();

                    string checkDbQuery = "SELECT database_id FROM sys.databases WHERE Name = 'FinanceTrackerDB'";
                    using (var command = new SqlCommand(checkDbQuery, connection))
                    {
                        var result = command.ExecuteScalar();
                        if (result == null)
                        {
                            string createDbQuery = "CREATE DATABASE FinanceTrackerDB";
                            using (var createCommand = new SqlCommand(createDbQuery, connection))
                            {
                                createCommand.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch (SqlException)
            {
                throw;
            }
        }
    }
}
