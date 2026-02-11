using Microsoft.Data.SqlClient;
using Personal_Finance_Tracker.Data;
using Personal_Finance_Tracker.Models;

namespace Personal_Finance_Tracker.Services
{
    public class BudgetService
    {
        public static void SetBudget(Budget budget)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                
                string query = @"
                    IF EXISTS (SELECT 1 FROM Budgets WHERE UserId = @UserId AND Category = @Category AND Month = @Month AND Year = @Year)
                        UPDATE Budgets SET Amount = @Amount WHERE UserId = @UserId AND Category = @Category AND Month = @Month AND Year = @Year
                    ELSE
                        INSERT INTO Budgets (UserId, Category, Amount, Month, Year) 
                        VALUES (@UserId, @Category, @Amount, @Month, @Year)";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", budget.UserId);
                    command.Parameters.AddWithValue("@Category", budget.Category);
                    command.Parameters.AddWithValue("@Amount", budget.Amount);
                    command.Parameters.AddWithValue("@Month", budget.Month);
                    command.Parameters.AddWithValue("@Year", budget.Year);

                    command.ExecuteNonQuery();
                }
            }
        }

        public static List<Budget> GetBudgets(int userId, int month, int year)
        {
            var budgets = new List<Budget>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Budgets WHERE UserId = @UserId AND Month = @Month AND Year = @Year";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@Month", month);
                    command.Parameters.AddWithValue("@Year", year);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            budgets.Add(new Budget
                            {
                                BudgetId = (int)reader["BudgetId"],
                                UserId = (int)reader["UserId"],
                                Category = reader["Category"].ToString(),
                                Amount = (decimal)reader["Amount"],
                                Month = (int)reader["Month"],
                                Year = (int)reader["Year"]
                            });
                        }
                    }
                }
            }

            return budgets;
        }

        public static decimal GetSpentAmount(int userId, string category, int month, int year)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"
                    SELECT ISNULL(SUM(Amount), 0) 
                    FROM Transactions 
                    WHERE UserId = @UserId 
                    AND Category = @Category 
                    AND Type = 'Expense'
                    AND MONTH(Date) = @Month 
                    AND YEAR(Date) = @Year";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@Category", category);
                    command.Parameters.AddWithValue("@Month", month);
                    command.Parameters.AddWithValue("@Year", year);

                    return (decimal)command.ExecuteScalar();
                }
            }
        }

        public static void DeleteBudget(int budgetId)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM Budgets WHERE BudgetId = @BudgetId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BudgetId", budgetId);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
