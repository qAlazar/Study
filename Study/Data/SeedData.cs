using Microsoft.AspNetCore.Identity;
using Study.Entities;

namespace Study.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext db)
        {
            if (db.Users.Any()) return;

            var hasher = new PasswordHasher<User>();
            var user = new User { Name = "Демо", Email = "demo@example.com" };
            user.PasswordHash = hasher.HashPassword(user, "demo123");

            db.Users.Add(user);
            db.SaveChanges();

            var project = new Project
            {
                Name = "Курсовая работа",
                Description = "Система управления проектами",
                UserId = user.Id
            };
            db.Projects.Add(project);
            db.SaveChanges();

            db.Tasks.AddRange(
                new TaskItem { Title = "Спроектировать БД", ProjectId = project.Id, UserId = user.Id, IsCompleted = true },
                new TaskItem { Title = "Написать API", ProjectId = project.Id, UserId = user.Id },
                new TaskItem { Title = "Сделать UI", ProjectId = project.Id, UserId = user.Id }
            );
            db.SaveChanges();
        }
    }
}