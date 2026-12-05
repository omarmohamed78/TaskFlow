using Microsoft.EntityFrameworkCore;

namespace TaskFlow.Models
{
    [PrimaryKey(nameof(ProjectId), nameof(UserId))]
    public class ProjectMember
    {

        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public ProjectRole RoleInProject { get; set; } = ProjectRole.Member;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;



    }
}
