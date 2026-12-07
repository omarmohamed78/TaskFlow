using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Context;
using TaskFlow.ViewModels;

namespace TaskFlow.Controllers
{
    public class ProjectController : Controller
    {
        AppDbContext _context = new AppDbContext();

        // GET: Project/Details/1
        public IActionResult Details(int id)
        {
            var project = _context.Projects.Include(p => p.Owner).Include(p => p.Tasks).FirstOrDefault(p => p.Id == id);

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