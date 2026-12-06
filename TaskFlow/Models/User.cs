using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Models
{
    [Index(nameof(Email), IsUnique = true)]
    public class User
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;
        [Required, StringLength(150), EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<ProjectMember> Memberships { get; set; } = new List<ProjectMember>();
        public List<Project> OwnedProjects { get; set; } = new List<Project>();
        public List<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();

    }
}