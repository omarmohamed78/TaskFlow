using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Context;
using TaskFlow.Models;
using TaskFlow.ViewModels;

namespace TaskFlow.Controllers
{
    public class ProjectController : Controller
    {
        AppDbContext _context = new AppDbContext();

        // GET: Project/Index
        public IActionResult Index()
        {
            var projects = _context.Projects
                .Select(p => new ProjectListItemViewModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    OwnerName = p.Owner.FullName,
                    TasksCount = p.Tasks.Count,
                    CompletedTasksCount = p.Tasks.Count(t => t.Status == TaskItemStatus.Completed)
                })
                .ToList();

            ViewBag.Title = "All Projects";
            return View(projects);
        }

        // GET: Project/Details/1
        public IActionResult Details(int id)
        {
            var project = _context.Projects
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .FirstOrDefault(p => p.Id == id);

            if (project == null)
                return NotFound();

            var viewModel = new ProjectDetailsViewModel
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                StartDate = project.StartDate,
                OwnerName = project.Owner.FullName,
                TasksCount = project.Tasks.Count
            };

            ViewData["Title"] = project.Name;
            ViewBag.Subtitle = "Project overview";

            return View(viewModel);
        }
    }
}