using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace CampusHub.Server.Services;

public class SqlRunner
{
    private readonly string _connectionString;

    public SqlRunner(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("UniversityDB")
            ?? throw new InvalidOperationException("Connection string 'UniversityDB' not found.");
    }

    public static SqlParameter P(string name, object? value) =>
        new SqlParameter(name, value ?? DBNull.Value);

    public Task<List<Dictionary<string, object?>>> QueryAsync(string sql, params SqlParameter[] parameters)
        => RunAsync(sql, CommandType.Text, parameters);

    public Task<List<Dictionary<string, object?>>> ExecProcAsync(string procedure, params SqlParameter[] parameters)
        => RunAsync(procedure, CommandType.StoredProcedure, parameters);

    private async Task<List<Dictionary<string, object?>>> RunAsync(
        string text, CommandType type, SqlParameter[] parameters)
    {
        var rows = new List<Dictionary<string, object?>>();

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        await using var cmd = new SqlCommand(text, conn) { CommandType = type };
        cmd.Parameters.AddRange(parameters);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                var name = reader.GetName(i);
                var key = char.ToLowerInvariant(name[0]) + name.Substring(1);
                row[key] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            }
            rows.Add(row);
        }
        return rows;
    }
}
