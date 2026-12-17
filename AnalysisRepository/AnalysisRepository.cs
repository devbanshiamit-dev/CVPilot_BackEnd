using CVPilotAPI.DTO;
using CVPilotAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CVPilotAPI.AnalysisRepository
{
    public class AnalysisRepository : IAnalysisRepository
    {
        private readonly string _connectionString;
        public AnalysisRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
               ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found. Set the ConnectionStrings__DefaultConnection environment variable.");

            if (string.Equals(_connectionString, "YOUR_CONNECTION_STRING", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' is still a placeholder. Set the ConnectionStrings__DefaultConnection environment variable.");
            }
        }

        public async Task<Analysis?> GetAnalysisByResumeIdAsync(int resumeId)
        {
            const string sql = @"
            SELECT AnalysisId, Score, Profession, Experience, Skills, CreatedAt
            FROM ResumeAnalysis
            WHERE ResumeId = @ResumeId;";
            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@ResumeId", resumeId);
            await connection.OpenAsync();
            await using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapToAnalysis(reader);
            }
            return null;
        }
        public async Task<int> CreateAnalysisAsync(int resumeId, Analysis analysis)
        {
            const string sql = @"
            INSERT INTO ResumeAnalysis (ResumeId, Score, Profession, Experience)
            OUTPUT INSERTED.AnalysisId
            VALUES (@ResumeId, @Score, @Profession, @Experience);";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@ResumeId", SqlDbType.Int).Value = resumeId;
            command.Parameters.Add("@Score", SqlDbType.Int).Value = analysis.Score;
            command.Parameters.Add("@Profession", SqlDbType.VarChar,100).Value = analysis.Profession;
            command.Parameters.Add("@Experience", SqlDbType.VarChar,50).Value = analysis.Experience;

            await connection.OpenAsync();
            return await command.ExecuteNonQueryAsync();
        }
        public async Task CreateSkillsAsync(Skills skills)
        {
            const string sql = @"
            INSERT INTO Skills (ResumeId, Skill)
            VALUES (@ResumeId, @Skill);";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@ResumeId", SqlDbType.Int).Value = skills.ResumeId;
            command.Parameters.Add("@Skill", SqlDbType.VarChar, 100).Value = skills.Skill;

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
        private Analysis MapToAnalysis(SqlDataReader reader)
        {
            return new Analysis
            {
                ResumeId = reader.GetInt32(reader.GetOrdinal("ResumeId")),
                Score = reader.GetInt32(reader.GetOrdinal("Score")),
                Profession = reader.GetString(reader.GetOrdinal("Profession")),
                Experience = reader.GetString(reader.GetOrdinal("Experience"))
            };
        }
    }
}
