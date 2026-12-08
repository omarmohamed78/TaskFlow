using TaskFlow.Models;

namespace TaskFlow.ViewModels
{
    public class TaskItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public TaskItemStatus Status { get; set; }
        public TaskPriority Priority { get; set; }
        public DateTime? DueDate { get; set; }
        public string AssignedToName { get; set; } = "Unassigned";
        public bool IsOverdue { get; set; }
    }
}