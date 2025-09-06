using System.ComponentModel.DataAnnotations;

namespace TodoApp.Data.Entities
{
    public class TaskStatus
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Description { get; set; }

        [StringLength(7)]
        public string Color { get; set; } = "#007bff";

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<TodoTask> TodoTasks { get; set; } = new List<TodoTask>();
        public virtual ICollection<TaskTimeTracking> TaskTimeTrackings { get; set; } = new List<TaskTimeTracking>();
    }
}

