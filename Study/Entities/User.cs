using System.ComponentModel.DataAnnotations;

namespace Study.Entities
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Навигация: у пользователя много проектов
        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}