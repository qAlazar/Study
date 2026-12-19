using Microsoft.EntityFrameworkCore;
using Study.Entities;
using Study.Data;
using TaskEntity = Study.Entities.TaskItem; // если переименовал

namespace Study.Data.Repositories
{
    public interface ITaskRepository
    {
        Task<IEnumerable<TaskEntity>> GetAllTasksAsync();
        Task<TaskEntity?> GetByIdAsync(int id);
        Task AddAsync(TaskEntity task);
        void Remove(TaskEntity task);
        Task SaveChangesAsync();
    }

    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TaskEntity>> GetAllTasksAsync()
            => await _context.Tasks.AsNoTracking().ToListAsync();

        public async Task<TaskEntity?> GetByIdAsync(int id)
            => await _context.Tasks.FindAsync(id);

        public async Task AddAsync(TaskEntity task)
            => await _context.Tasks.AddAsync(task);

        public void Remove(TaskEntity task)
            => _context.Tasks.Remove(task);

        public async Task SaveChangesAsync()
            => await _context.SaveChangesAsync();
    }
}