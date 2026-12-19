using Study.Entities;

namespace Study.Data.Repositories
{
    public interface IProjectRepository
    {
        Task<IEnumerable<Project>> GetByUserIdAsync(int userId);
        Task<Project?> GetByIdAsync(int id);
        Task AddAsync(Project project);
        void Remove(Project project);
        Task SaveChangesAsync();
    }
}