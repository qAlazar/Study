using System.ComponentModel.DataAnnotations;

namespace Study.Entities
{
    public class Project
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Внешний ключ на User
        public int UserId { get; set; }
        public User? User { get; set; }
    }
}