using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models
{
    public class Project
    {
        public int Id { get; set; }
        [Required,StringLength(100)]
        public string Name { get; set; } = string.Empty;
        [StringLength(500)]
        public string? Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime? EndDate { get; set; }

        public int OwnerId { get; set; }
        public User Owner { get; set; } = null!;
        public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();
        public List<ProjectMember> Members { get; set; } = new List<ProjectMember>();

    }
}
