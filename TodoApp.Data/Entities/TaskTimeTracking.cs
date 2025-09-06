using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoApp.Data.Entities
{
    public class TaskTimeTracking
    {
        public int Id { get; set; }

        public int TodoTaskId { get; set; }
        public int StatusId { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public TimeSpan? Duration { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("TodoTaskId")]
        public virtual TodoTask TodoTask { get; set; } = null!;

        [ForeignKey("StatusId")]
        public virtual TaskStatus Status { get; set; } = null!;
    }
}

