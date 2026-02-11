using Microsoft.Data.SqlClient;
using Personal_Finance_Tracker.Data;
using Personal_Finance_Tracker.Models;

namespace Personal_Finance_Tracker.Services
{
    public class RecurringService
    {
        public static void AddRecurring(RecurringTransaction recurring)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO RecurringTransactions 
                    (UserId, Type, Category, Amount, Description, Frequency, StartDate, EndDate, IsActive) 
                    VALUES (@UserId, @Type, @Category, @Amount, @Description, @Frequency, @StartDate, @EndDate, @IsActive)";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", recurring.UserId);
                    command.Parameters.AddWithValue("@Type", recurring.Type);
                    command.Parameters.AddWithValue("@Category", recurring.Category);
                    command.Parameters.AddWithValue("@Amount", recurring.Amount);
                    command.Parameters.AddWithValue("@Description", recurring.Description ?? "");
                    command.Parameters.AddWithValue("@Frequency", recurring.Frequency);
                    command.Parameters.AddWithValue("@StartDate", recurring.StartDate);
                    command.Parameters.AddWithValue("@EndDate", (object)recurring.EndDate ?? DBNull.Value);
                    command.Parameters.AddWithValue("@IsActive", recurring.IsActive);

                    command.ExecuteNonQuery();
                }
            }
        }

        public static List<RecurringTransaction> GetRecurringTransactions(int userId)
        {
            var recurrings = new List<RecurringTransaction>();

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM RecurringTransactions WHERE UserId = @UserId ORDER BY StartDate DESC";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            recurrings.Add(new RecurringTransaction
                            {
                                RecurringId = (int)reader["RecurringId"],
                                UserId = (int)reader["UserId"],
                                Type = reader["Type"].ToString(),
                                Category = reader["Category"].ToString(),
                                Amount = (decimal)reader["Amount"],
                                Description = reader["Description"].ToString(),
                                Frequency = reader["Frequency"].ToString(),
                                StartDate = (DateTime)reader["StartDate"],
                                EndDate = reader["EndDate"] == DBNull.Value ? null : (DateTime?)reader["EndDate"],
                                LastCreated = reader["LastCreated"] == DBNull.Value ? null : (DateTime?)reader["LastCreated"],
                                IsActive = (bool)reader["IsActive"]
                            });
                        }
                    }
                }
            }

            return recurrings;
        }

        public static void ProcessRecurringTransactions(int userId)
        {
            var recurrings = GetRecurringTransactions(userId).Where(r => r.IsActive).ToList();
            var today = DateTime.Now.Date;

            foreach (var recurring in recurrings)
            {
                DateTime nextDate = recurring.LastCreated ?? recurring.StartDate;

                while (ShouldCreateTransaction(recurring, nextDate, today))
                {
                    nextDate = GetNextDate(nextDate, recurring.Frequency);

                    if (nextDate > today || (recurring.EndDate.HasValue && nextDate > recurring.EndDate.Value))
                        break;

                    var transaction = new Transaction
                    {
                        UserId = recurring.UserId,
                        Type = recurring.Type,
                        Category = recurring.Category,
                        Amount = recurring.Amount,
                        Date = nextDate,
                        Description = $"{recurring.Description} (Auto-generated)"
                    };

                    TransactionService.AddTransaction(transaction);
                    UpdateLastCreated(recurring.RecurringId, nextDate);
                }
            }
        }

        private static bool ShouldCreateTransaction(RecurringTransaction recurring, DateTime lastDate, DateTime today)
        {
            DateTime nextDate = GetNextDate(lastDate, recurring.Frequency);
            
            if (nextDate > today)
                return false;

            if (recurring.EndDate.HasValue && nextDate > recurring.EndDate.Value)
                return false;

            return true;
        }

        private static DateTime GetNextDate(DateTime currentDate, string frequency)
        {
            return frequency switch
            {
                "Daily" => currentDate.AddDays(1),
                "Weekly" => currentDate.AddDays(7),
                "Monthly" => currentDate.AddMonths(1),
                "Yearly" => currentDate.AddYears(1),
                _ => currentDate.AddMonths(1)
            };
        }

        private static void UpdateLastCreated(int recurringId, DateTime date)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "UPDATE RecurringTransactions SET LastCreated = @LastCreated WHERE RecurringId = @RecurringId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RecurringId", recurringId);
                    command.Parameters.AddWithValue("@LastCreated", date);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void ToggleActive(int recurringId, bool isActive)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "UPDATE RecurringTransactions SET IsActive = @IsActive WHERE RecurringId = @RecurringId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RecurringId", recurringId);
                    command.Parameters.AddWithValue("@IsActive", isActive);
                    command.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteRecurring(int recurringId)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM RecurringTransactions WHERE RecurringId = @RecurringId";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RecurringId", recurringId);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
