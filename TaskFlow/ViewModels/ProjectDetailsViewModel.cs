namespace TaskFlow.ViewModels
{
    public class ProjectDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public int TasksCount { get; set; }
        public List<TaskItemViewModel> Tasks { get; set; } = new();
    }
}
