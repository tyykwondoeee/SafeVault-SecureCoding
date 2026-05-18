using System.Data;
using Microsoft.Data.SqlClient;

public class UserRepository
{
    private readonly string _connectionString;

    public UserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void InsertUser(string username, string email)
    {
        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand(
            "INSERT INTO Users (Username, Email) VALUES (@Username, @Email)", conn))
        {
            cmd.Parameters.Add("@Username", SqlDbType.VarChar, 100).Value = username;
            cmd.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = email;

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public string? GetEmailByUsername(string username)
    {
        using (var conn = new SqlConnection(_connectionString))
        using (var cmd = new SqlCommand(
            "SELECT Email FROM Users WHERE Username = @Username", conn))
        {
            cmd.Parameters.Add("@Username", SqlDbType.VarChar, 100).Value = username;

            conn.Open();
            var result = cmd.ExecuteScalar();
            return result?.ToString();
        }
    }
}
