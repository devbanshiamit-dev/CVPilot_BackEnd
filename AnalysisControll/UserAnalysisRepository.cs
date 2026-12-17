using CVPilotAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CVPilotAPI.AnalysisControll
{
    public class UserAnalysisRepository : IUserAnalysisRepository
    {
        private readonly string _connectionString;
        public UserAnalysisRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found. Set the ConnectionStrings__DefaultConnection environment variable.");

            if (string.Equals(_connectionString, "YOUR_CONNECTION_STRING", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' is still a placeholder. Set the ConnectionStrings__DefaultConnection environment variable.");
            }
        }
        public async Task<int> CreateUserAnalysisAsync(UserAnalysis analysis)
        {   
            const string sql = @"
            INSERT INTO UserAnalysis (UserId, AnalysisCount, WindowStartedAt)
            VALUES (@UserId, @AnalysisCount, @WindowStartedAt);";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@UserId", SqlDbType.Int).Value = analysis.UserId;
            command.Parameters.Add("@AnalysisCount", SqlDbType.Int).Value = analysis.AnalysisCount;
            command.Parameters.Add("@WindowStartedAt", SqlDbType.DateTime2).Value = analysis.WindowStartedAt;

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result);
        }
        public async Task<UserAnalysis?> GetUserAnalysisByUserIdAsync(int id)
        {
            const string sql = @"
            SELECT UserId, AnalysisCount, WindowStartedAt
            FROM UserAnalysis
            WHERE UserId = @UserId;";
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@UserId", SqlDbType.Int).Value = id;
            await connection.OpenAsync();
            await using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapToUserAnalysis(reader);
            }
            return null;
        }
        public async Task UpdateUserAnalysisAsync(UserAnalysis analysis)
        {
            const string sql = @"
            UPDATE UserAnalysis
            SET AnalysisCount = @AnalysisCount, WindowStartedAt = @WindowStartedAt
            WHERE UserId = @UserId;";
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@UserId", SqlDbType.Int).Value = analysis.UserId;
            command.Parameters.Add("@AnalysisCount", SqlDbType.Int).Value = analysis.AnalysisCount;
            command.Parameters.Add("@WindowStartedAt", SqlDbType.DateTime2).Value = analysis.WindowStartedAt;
            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
        private UserAnalysis MapToUserAnalysis(SqlDataReader reader)
        {
            return new UserAnalysis
            {
                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                AnalysisCount = reader.GetInt32(reader.GetOrdinal("AnalysisCount")),
                WindowStartedAt = reader.GetDateTime(reader.GetOrdinal("WindowStartedAt"))
            };
        }
    }
}
