using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        [Required,StringLength(150)]
        public string Title { get; set; } = string.Empty;
        [StringLength(1000)]
        public string? Description { get; set; }
        public TaskItemStatus Status { get; set; } = TaskItemStatus.ToDo;
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;
        public int? AssignedToId { get; set; }
        public User? AssignedTo { get; set; }



    }
}
