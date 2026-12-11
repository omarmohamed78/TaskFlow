using System.ComponentModel.DataAnnotations;

namespace TaskFlow.ViewModels
{
    public class ProjectCreateViewModel
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public DateTime StartDate { get; set; } = DateTime.Today;
    }
}