using CVPilotAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CVPilotAPI.Repository
{
    public class ResumeRepository : IResumeRepository
    {
        private readonly string _connectionString;

        public ResumeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found. Set the ConnectionStrings__DefaultConnection environment variable.");

            if (string.Equals(_connectionString, "YOUR_CONNECTION_STRING", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' is still a placeholder. Set the ConnectionStrings__DefaultConnection environment variable.");
            }
        }

        // ========== CREATE ==========
        public async Task<int> CreateResumeAsync(Resumes resume)
        {
            const string sql = @"
            INSERT INTO Resumes (UserId, FileName, FileType, FilePath, ExtractedText)
            OUTPUT INSERTED.ResumeId
            VALUES (@UserId, @FileName, @FileType, @FilePath, @ExtractedText);";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@UserId", SqlDbType.Int).Value = resume.UserId;
            command.Parameters.Add("@FileName", SqlDbType.NVarChar,255).Value = resume.FileName;
            command.Parameters.Add("@FileType", SqlDbType.VarChar,50).Value = resume.FileType;
            command.Parameters.Add("@FilePath", SqlDbType.NVarChar,500).Value = (object?)resume.FilePath ?? DBNull.Value;
            command.Parameters.Add("@ExtractedText", SqlDbType.NVarChar, -1).Value = (object?)resume.ExtractedText ?? DBNull.Value;

            await connection.OpenAsync();
            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        // ========== READ BY ID ==========
        public async Task<Resumes?> GetResumeByIdAsync(int resumeId, int userId)
        {
            const string sql = @"
            SELECT ResumeId, FileName, FileType, FilePath, ExtractedText, UploadedAt
            FROM Resumes
            WHERE ResumeId = @ResumeId
            AND UserId = @UserId;";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@ResumeId", resumeId);
            command.Parameters.AddWithValue("@UserId", userId);

            await connection.OpenAsync();
            await using var reader = await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return MapToResume(reader);
            }

            return null;
        }

        // ========== UPDATE ==========
        public async Task<bool> UpdateAsync(Resumes resume, int userId)
        {
            const string sql = @"
                UPDATE Resumes
                SET FileName = @FileName,
                    FileType = @FileType,
                    FilePath = @FilePath,
                    ExtractedText = @ExtractedText
                WHERE ResumeId = @ResumeId
                AND UserId = @UserId;";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@ResumeId", SqlDbType.Int).Value = resume.ResumeId;
            command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
            command.Parameters.Add("@FileName", SqlDbType.NVarChar, 255).Value = resume.FileName;
            command.Parameters.Add("@FileType", SqlDbType.VarChar, 50).Value = resume.FileType;
            command.Parameters.Add("@FilePath", SqlDbType.NVarChar, 500).Value = (object?)resume.FilePath ?? DBNull.Value;
            command.Parameters.Add("@ExtractedText", SqlDbType.NVarChar, -1).Value = (object?)resume.ExtractedText ?? DBNull.Value;

            await connection.OpenAsync();

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        // ========== DELETE ==========
        public async Task<bool> DeleteAsync(int resumeId, int userId)
        {
            const string sql = @"
                DELETE FROM Resumes
                WHERE ResumeId = @ResumeId
                AND UserId = @UserId;";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@ResumeId", SqlDbType.Int).Value = resumeId;
            command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

            await connection.OpenAsync();

            int rowsAffected = await command.ExecuteNonQueryAsync();

            return rowsAffected > 0;
        }

        // ========== Private Mapper ==========
        private static Resumes MapToResume(SqlDataReader reader)
        {
            return new Resumes
            {
                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                ResumeId = reader.GetInt32(reader.GetOrdinal("ResumeId")),
                FileName = reader.GetString(reader.GetOrdinal("FileName")),
                FileType = reader.GetString(reader.GetOrdinal("FileType")),
                FilePath = reader.IsDBNull(reader.GetOrdinal("FilePath"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("FilePath")),
                ExtractedText = reader.IsDBNull(reader.GetOrdinal("ExtractedText"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("ExtractedText")),
                UploadedAt = reader.GetDateTime(reader.GetOrdinal("UploadedAt"))
            };
        }
    }
}
