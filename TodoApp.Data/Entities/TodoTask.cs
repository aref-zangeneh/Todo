using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApp.Data.Entities
{
    public class TodoTask
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        public bool IsComplete { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public int Priority { get; set; } = 1; // 1=Low, 2=Medium, 3=High

        // Status tracking
        public int StatusId { get; set; } = 1; // Default to "To Do"
        public DateTime? StatusChangedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public TimeSpan? TotalWorkTime { get; set; }

        // Foreign Keys
        public int UserId { get; set; }
        public int? CategoryId { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; } = null!;

        [ForeignKey("CategoryId")]
        public virtual TodoTaskCategory? Category { get; set; }

        [ForeignKey("StatusId")]
        public virtual TaskStatus Status { get; set; } = null!;

        public virtual ICollection<TaskTimeTracking> TimeTrackings { get; set; } = new List<TaskTimeTracking>();
    }
}
