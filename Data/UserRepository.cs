// Data/UserRepository.cs
using System.Data;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

public sealed class UserRepository : IUserRepository
{
    private readonly string _connectionString;
    public UserRepository(string connectionString) => _connectionString = connectionString;

    public async Task<User?> GetByUsernameAsync(string username)
    {
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new MySqlCommand(
            "SELECT UserID, Username, Email FROM Users WHERE Username = @username LIMIT 1", conn);

        cmd.Parameters.Add("@username", MySqlDbType.VarChar, 100).Value = username;

        await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow);
        if (!await reader.ReadAsync()) return null;

        return new User
        {
            UserID = reader.GetInt32("UserID"),
            Username = reader.GetString("Username"),
            Email = reader.GetString("Email")
        };
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new MySqlCommand(
            "SELECT UserID, Username, Email FROM Users WHERE Email = @email LIMIT 1", conn);

        cmd.Parameters.Add("@email", MySqlDbType.VarChar, 100).Value = email;

        await using var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SingleRow);
        if (!await reader.ReadAsync()) return null;

        return new User
        {
            UserID = reader.GetInt32("UserID"),
            Username = reader.GetString("Username"),
            Email = reader.GetString("Email")
        };
    }

    public async Task<int> CreateAsync(string username, string email)
    {
        await using var conn = new MySqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new MySqlCommand(
            "INSERT INTO Users (Username, Email) VALUES (@username, @email); SELECT LAST_INSERT_ID();", conn);

        cmd.Parameters.Add("@username", MySqlDbType.VarChar, 100).Value = username;
        cmd.Parameters.Add("@email", MySqlDbType.VarChar, 100).Value = email;

        var id = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(id);
    }

    // Helper to facilitate testing without hitting DB
    internal MySqlCommand BuildGetByUsernameCommand(string username)
    {
        var cmd = new MySqlCommand("SELECT * FROM Users WHERE Username = @username");
        cmd.Parameters.Add("@username", MySqlDbType.VarChar, 100).Value = username;
        return cmd;
    }
}
