using Study.Entities;
using Study.Data.Repositories;

namespace Study.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskItem>> GetTasksAsync();
        Task<TaskItem?> GetTaskByIdAsync(int id);
        Task<TaskItem> CreateTaskAsync(TaskItem task);
        Task<bool> UpdateTaskAsync(TaskItem task);
        Task<bool> DeleteTaskAsync(int id);
    }

    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<IEnumerable<TaskItem>> GetTasksAsync()
            => await _taskRepository.GetAllTasksAsync();

        public async Task<TaskItem?> GetTaskByIdAsync(int id)
            => await _taskRepository.GetByIdAsync(id);

        public async Task<TaskItem> CreateTaskAsync(TaskItem task)
        {
            await _taskRepository.AddAsync(task);
            await _taskRepository.SaveChangesAsync();
            return task;
        }

        public async Task<bool> UpdateTaskAsync(TaskItem task)
        {
            var existing = await _taskRepository.GetByIdAsync(task.Id);
            if (existing is null) return false;

            existing.Title = task.Title;
            existing.Description = task.Description;
            existing.IsCompleted = task.IsCompleted;
            // ... остальные поля

            await _taskRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _taskRepository.GetByIdAsync(id);
            if (task is null) return false;

            _taskRepository.Remove(task);
            await _taskRepository.SaveChangesAsync();
            return true;
        }
    }
}