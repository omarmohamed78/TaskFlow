namespace TaskFlow.ViewModels
{
    public class ProjectListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public int TasksCount { get; set; }
        public int CompletedTasksCount { get; set; }
    }
}