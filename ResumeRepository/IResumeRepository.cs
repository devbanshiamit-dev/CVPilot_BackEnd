using CVPilotAPI.Models;

namespace CVPilotAPI.Repository
{
    public interface IResumeRepository
    {
        Task<int> CreateResumeAsync(Resumes resume);
        Task<Resumes?> GetResumeByIdAsync(int resumeId, int userId);
        Task<bool> UpdateAsync(Resumes resume, int userId);
        Task<bool> DeleteAsync(int resumeId, int userId);
    }
}
