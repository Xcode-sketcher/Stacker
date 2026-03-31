using Stacker.Core.Entities;
using Stacker.Core.Repositories;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Stacker.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    private NpgsqlConnection CreateConnection() => new(_connectionString);

    public async Task<List<User>> GetAllAsync()
    {
        const string sql = @"
            SELECT
                ""Id"", ""FullName"", ""Email"", ""BirthDate"", ""CreatedAt"", ""Active"", ""Password"", ""Role""
            FROM ""Users""
            WHERE ""Active"" = TRUE
            ORDER BY ""CreatedAt"" DESC;";

        await using var connection = CreateConnection();
        var users = await connection.QueryAsync<User>(sql);
        return users.ToList();
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT
                ""Id"", ""FullName"", ""Email"", ""BirthDate"", ""CreatedAt"", ""Active"", ""Password"", ""Role""
            FROM ""Users""
            WHERE ""Id"" = @id;

            SELECT
                ""IdUser"", ""IdSkill""
            FROM ""UserSkills""
            WHERE ""IdUser"" = @id;";

        await using var connection = CreateConnection();
        await using var multi = await connection.QueryMultipleAsync(sql, new { id });

        var user = await multi.ReadSingleOrDefaultAsync<User>();
        if (user is null)
            return null;

        var skills = await multi.ReadAsync<UserSkill>();
        user.Skills.AddRange(skills);

        return user;
    }

    public async Task<int> CreateAsync(User user)
    {
        const string sql = @"
            INSERT INTO ""Users"" (""FullName"", ""Email"", ""BirthDate"", ""CreatedAt"", ""Active"", ""Password"", ""Role"")
            VALUES (@FullName, @Email, @BirthDate, @CreatedAt, @Active, @Password, @Role)
            RETURNING ""Id"";";

        await using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, user);
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = @"
            SELECT
                ""Id"", ""FullName"", ""Email"", ""BirthDate"", ""CreatedAt"", ""Active"", ""Password"", ""Role""
            FROM ""Users""
            WHERE ""Email"" = @email
            LIMIT 1;";

        await using var connection = CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<User>(sql, new { email });
    }

    public async Task UpdateAsync(User user)
    {
        const string sql = @"
            UPDATE ""Users""
            SET ""FullName"" = @FullName,
                ""Email"" = @Email
            WHERE ""Id"" = @Id;";

        await using var connection = CreateConnection();
        await connection.ExecuteAsync(sql, user);
    }

    public async Task DeleteAsync(int id)
    {
        const string sql = @"
            UPDATE ""Users""
            SET ""Active"" = FALSE
            WHERE ""Id"" = @id;";

        await using var connection = CreateConnection();
        await connection.ExecuteAsync(sql, new { id });
    }
}
