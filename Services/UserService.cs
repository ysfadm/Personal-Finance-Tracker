using Microsoft.Data.SqlClient;
using Personal_Finance_Tracker.Data;
using Personal_Finance_Tracker.Models;
using Personal_Finance_Tracker.Security;

namespace Personal_Finance_Tracker.Services
{
    public class UserService
    {
        public static User RegisterUser(string username, string password)
        {
            try
            {
                string salt = PasswordHasher.GenerateSalt();
                string passwordHash = PasswordHasher.HashPassword(password, salt);

                using (var connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO Users (Username, PasswordHash, Salt) OUTPUT INSERTED.UserId VALUES (@Username, @PasswordHash, @Salt)";

                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                        command.Parameters.AddWithValue("@Salt", salt);

                        int userId = (int)command.ExecuteScalar();

                        return new User
                        {
                            UserId = userId,
                            Username = username,
                            PasswordHash = passwordHash,
                            Salt = salt
                        };
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 2627) // Unique constraint violation
            {
                throw new Exception("Username already exists.");
            }
        }

        public static User AuthenticateUser(string username, string password)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string query = "SELECT UserId, Username, PasswordHash, Salt FROM Users WHERE Username = @Username";

                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string storedHash = reader["PasswordHash"].ToString();
                            string salt = reader["Salt"].ToString();

                            if (PasswordHasher.VerifyPassword(password, salt, storedHash))
                            {
                                return new User
                                {
                                    UserId = (int)reader["UserId"],
                                    Username = reader["Username"].ToString(),
                                    PasswordHash = storedHash,
                                    Salt = salt
                                };
                            }
                        }
                    }
                }
            }
            return null;
        }
    }
}
