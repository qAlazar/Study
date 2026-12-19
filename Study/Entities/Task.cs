using System.ComponentModel.DataAnnotations;
using Study.Data.Repositories;

namespace Study.Entities
{
    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public bool IsCompleted { get; set; }

        // Связи
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }
    }
}