using Study.Data.Repositories;
using Study.Entities;

namespace Study.Services
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projects;

        public ProjectService(IProjectRepository projects) => _projects = projects;

        public async Task<IEnumerable<Project>> GetUserProjectsAsync(int userId)
            => await _projects.GetByUserIdAsync(userId);

        public async Task<Project?> GetByIdAsync(int id)
            => await _projects.GetByIdAsync(id);

        public async Task<Project> CreateAsync(int userId, string name, string? description)
        {
            var project = new Project
            {
                Name = name,
                Description = description,
                UserId = userId,
                CreatedDate = DateTime.UtcNow
            };
            await _projects.AddAsync(project);
            await _projects.SaveChangesAsync();
            return project;
        }

        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var project = await _projects.GetByIdAsync(id);
            if (project is null || project.UserId != userId) return false;
            _projects.Remove(project);
            await _projects.SaveChangesAsync();
            return true;
        }
    }
}