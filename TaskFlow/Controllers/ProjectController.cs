using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Context;
using TaskFlow.Models;
using TaskFlow.ViewModels;
using Microsoft.AspNetCore.Http;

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
                    .ThenInclude(t => t.AssignedTo)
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
                TasksCount = project.Tasks.Count,
                Tasks = project.Tasks.Select(t => new TaskItemViewModel
                {
                    Id = t.Id,
                    Title = t.Title,
                    Status = t.Status,
                    Priority = t.Priority,
                    DueDate = t.DueDate,
                    AssignedToName = t.AssignedTo?.FullName ?? "Unassigned",
                    IsOverdue = t.DueDate.HasValue
                                && t.DueDate.Value < DateTime.UtcNow
                                && t.Status != TaskItemStatus.Completed
                }).ToList()
            };

            ViewData["Title"] = project.Name;
            ViewBag.Subtitle = "Project overview";

            return View(viewModel);
        }
        // GET: Project/New
        public IActionResult New()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            return View(new ProjectCreateViewModel());
        }

        // POST: Project/SaveNew
        [HttpPost]
        public IActionResult SaveNew(ProjectCreateViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View("New", model);

            var project = new Project
            {
                Name = model.Name,
                Description = model.Description,
                StartDate = model.StartDate,
                OwnerId = userId.Value
            };

            _context.Projects.Add(project);
            _context.SaveChanges();

            TempData["Success"] = "Project created successfully";
            return RedirectToAction("Index");
        }
    }
}