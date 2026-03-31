using Stacker.Core.Entities;
using Stacker.Core.Repositories;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Stacker.Infrastructure.Persistence.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly string _connectionString;

    public ProjectRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    private NpgsqlConnection CreateConnection() => new(_connectionString);

    public async Task<List<Project>> GetAllAsync()
    {
        const string sql = @"
            SELECT
                ""Id"", ""Title"", ""Description"", ""IdClient"", ""IdFreelancer"", ""TotalCost"",
                ""CreatedAt"", ""StartedAt"", ""FinishedAt"", ""Status""
            FROM ""Projects""
            ORDER BY ""CreatedAt"" DESC;";

        await using var connection = CreateConnection();
        var projects = await connection.QueryAsync<Project>(sql);
        return projects.ToList();
    }

    public async Task<Project?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT
                ""Id"", ""Title"", ""Description"", ""IdClient"", ""IdFreelancer"", ""TotalCost"",
                ""CreatedAt"", ""StartedAt"", ""FinishedAt"", ""Status""
            FROM ""Projects""
            WHERE ""Id"" = @id;

            SELECT
                ""Id"", ""Content"", ""IdProject"", ""IdUser"", ""CreatedAt""
            FROM ""ProjectComments""
            WHERE ""IdProject"" = @id
            ORDER BY ""CreatedAt"" DESC;";

        await using var connection = CreateConnection();
        await using var multi = await connection.QueryMultipleAsync(sql, new { id });

        var project = await multi.ReadSingleOrDefaultAsync<Project>();
        if (project is null)
            return null;

        var comments = await multi.ReadAsync<ProjectComment>();
        project.Comments.AddRange(comments);

        return project;
    }

    public async Task<int> CreateAsync(Project project)
    {
        const string sql = @"
            INSERT INTO ""Projects"" (""Title"", ""Description"", ""IdClient"", ""IdFreelancer"", ""TotalCost"", ""CreatedAt"", ""StartedAt"", ""FinishedAt"", ""Status"")
            VALUES (@Title, @Description, @IdClient, @IdFreelancer, @TotalCost, @CreatedAt, @StartedAt, @FinishedAt, @Status)
            RETURNING ""Id"";";

        await using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, project);
    }

    public async Task UpdateAsync(Project project)
    {
        const string sql = @"
            UPDATE ""Projects""
            SET ""Title"" = @Title,
                ""Description"" = @Description,
                ""TotalCost"" = @TotalCost,
                ""StartedAt"" = @StartedAt,
                ""FinishedAt"" = @FinishedAt,
                ""Status"" = @Status
            WHERE ""Id"" = @Id;";

        await using var connection = CreateConnection();
        await connection.ExecuteAsync(sql, project);
    }

    public async Task DeleteAsync(int id)
    {
        const int cancelledStatus = 3;
        const int createdStatus = 0;
        const int inProgressStatus = 1;

        const string sql = @"
            UPDATE ""Projects""
            SET ""Status"" = @cancelledStatus
            WHERE ""Id"" = @id
              AND ""Status"" IN (@createdStatus, @inProgressStatus);";

        await using var connection = CreateConnection();
        await connection.ExecuteAsync(sql, new { id, cancelledStatus, createdStatus, inProgressStatus });
    }

    public async Task CreateCommentAsync(ProjectComment comment)
    {
        const string sql = @"
            INSERT INTO ""ProjectComments"" (""Content"", ""IdProject"", ""IdUser"", ""CreatedAt"")
            VALUES (@Content, @IdProject, @IdUser, @CreatedAt);";

        await using var connection = CreateConnection();
        await connection.ExecuteAsync(sql, comment);
    }
}