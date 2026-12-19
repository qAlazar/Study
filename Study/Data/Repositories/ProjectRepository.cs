using Microsoft.EntityFrameworkCore;
using Study.Entities;

namespace Study.Data.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly ApplicationDbContext _context;

        public ProjectRepository(ApplicationDbContext context) => _context = context;

        public async Task<IEnumerable<Project>> GetByUserIdAsync(int userId)
            => await _context.Projects
                .AsNoTracking()
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedDate)
                .ToListAsync();

        public async Task<Project?> GetByIdAsync(int id)
            => await _context.Projects.FirstOrDefaultAsync(p => p.Id == id);

        public async Task AddAsync(Project project)
            => await _context.Projects.AddAsync(project);

        public void Remove(Project project)
            => _context.Projects.Remove(project);

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}