using Study.Entities;

namespace Study.Services
{
    public interface IProjectService
    {
        Task<IEnumerable<Project>> GetUserProjectsAsync(int userId);
        Task<Project?> GetByIdAsync(int id);
        Task<Project> CreateAsync(int userId, string name, string? description);
        Task<bool> DeleteAsync(int id, int userId);
    }
}