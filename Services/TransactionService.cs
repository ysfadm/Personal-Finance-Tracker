using Microsoft.Data.SqlClient;
using Personal_Finance_Tracker.Data;
using Personal_Finance_Tracker.Models;

namespace Personal_Finance_Tracker.Services
{
    public class TransactionService
    {
        public static void AddTransaction(Transaction transaction)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO Transactions (UserId, Type, Category, Amount, Date, Description) 
                                VALUES (@UserId, @Type, @Category, @Amount, @Date, @Description)";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", transaction.UserId);
                    command.Parameters.AddWithValue("@Type", transaction.Type);
                    command.Parameters.AddWithValue("@Category", transaction.Category);
                    command.Parameters.AddWithValue("@Amount", transaction.Amount);
                    command.Parameters.AddWithValue("@Date", transaction.Date);
                    command.Parameters.AddWithValue("@Description", transaction.Description ?? "");

                    command.ExecuteNonQuery();
                }
            }
        }

        public static List<Transaction> GetTransactions(int userId)
        {
            var transactions = new List<Transaction>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Transactions WHERE UserId = @UserId ORDER BY Date DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            transactions.Add(new Transaction
                            {
                                TransactionId = (int)reader["TransactionId"],
                                UserId = (int)reader["UserId"],
                                Type = reader["Type"].ToString(),
                                Category = reader["Category"].ToString(),
                                Amount = (decimal)reader["Amount"],
                                Date = (DateTime)reader["Date"],
                                Description = reader["Description"].ToString()
                            });
                        }
                    }
                }
            }

            return transactions;
        }

        public static decimal GetTotalIncome(int userId)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT ISNULL(SUM(Amount), 0) FROM Transactions WHERE UserId = @UserId AND Type = 'Income'";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    return (decimal)command.ExecuteScalar();
                }
            }
        }

        public static decimal GetTotalExpenses(int userId)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT ISNULL(SUM(Amount), 0) FROM Transactions WHERE UserId = @UserId AND Type = 'Expense'";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    return (decimal)command.ExecuteScalar();
                }
            }
        }

        public static Dictionary<string, decimal> GetExpensesByCategory(int userId)
        {
            var categoryTotals = new Dictionary<string, decimal>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT Category, SUM(Amount) as Total FROM Transactions WHERE UserId = @UserId AND Type = 'Expense' GROUP BY Category";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categoryTotals[reader["Category"].ToString()] = (decimal)reader["Total"];
                        }
                    }
                }
            }

            return categoryTotals;
        }

        public static void DeleteTransaction(int transactionId)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM Transactions WHERE TransactionId = @TransactionId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TransactionId", transactionId);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
