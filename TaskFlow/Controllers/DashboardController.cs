using Microsoft.AspNetCore.Mvc;
using TaskFlow.Context;
using TaskFlow.Models;
using TaskFlow.ViewModels;

namespace TaskFlow.Controllers
{
    public class DashboardController : Controller
    {
        AppDbContext _context = new AppDbContext();

        // GET: Dashboard/Index
        public IActionResult Index()
        {
            var today = DateTime.UtcNow.Date;

            var overdueTasks = _context.Tasks
                .Where(t => t.DueDate != null
                         && t.DueDate < today
                         && t.Status != TaskItemStatus.Completed)
                .Select(t => new TaskItemViewModel
                {
                    Id = t.Id,
                    Title = t.Title,
                    Status = t.Status,
                    Priority = t.Priority,
                    DueDate = t.DueDate,
                    AssignedToName = t.AssignedTo == null ? "Unassigned" : t.AssignedTo.FullName,
                    IsOverdue = true
                })
                .ToList();

            var viewModel = new DashboardViewModel
            {
                TotalProjects = _context.Projects.Count(),
                TotalTasks = _context.Tasks.Count(),
                ToDoCount = _context.Tasks.Count(t => t.Status == TaskItemStatus.ToDo),
                InProgressCount = _context.Tasks.Count(t => t.Status == TaskItemStatus.InProgress),
                CompletedCount = _context.Tasks.Count(t => t.Status == TaskItemStatus.Completed),
                OverdueCount = overdueTasks.Count,
                OverdueTasks = overdueTasks
            };

            ViewBag.Title = "Dashboard";
            return View(viewModel);
        }
    }
}