using System.ComponentModel.DataAnnotations;

namespace TodoApp.Data.Entities
{
    public class TodoTaskCategory
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(300)]
        public string? Description { get; set; }

        [StringLength(7)]
        public string Color { get; set; } = "#007bff"; // Hex color for UI

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<TodoTask> TodoTasks { get; set; } = new List<TodoTask>();
    }
}
