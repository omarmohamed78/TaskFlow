using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskFlow.Context;
using TaskFlow.Models;
using TaskFlow.ViewModels;

namespace TaskFlow.Controllers
{
    public class TaskController : Controller
    {
         AppDbContext _context = new AppDbContext();

        private List<SelectListItem> GetUsersSelectList()
        {
            return _context.Users
                .OrderBy(u => u.FullName)
                .Select(u => new SelectListItem
                {
                    Value = u.Id.ToString(),
                    Text = u.FullName
                })
                .ToList();
        }

        // GET: Task/New?projectId=1
        public IActionResult New(int projectId)
        {
            var projectExists = _context.Projects.Any(p => p.Id == projectId);
            if (!projectExists)
                return NotFound();

            var model = new TaskCreateViewModel
            {
                ProjectId = projectId,
                Users = GetUsersSelectList()
            };

            return View(model);
        }

        // POST: Task/SaveNew
        [HttpPost]
        public IActionResult SaveNew(TaskCreateViewModel model)
        {
            var projectExists = _context.Projects.Any(p => p.Id == model.ProjectId);
            if (!projectExists)
                return NotFound();

            if (!ModelState.IsValid)
            {
                model.Users = GetUsersSelectList();
                return View("New", model);
            }

            var task = new TaskItem
            {
                Title = model.Title,
                Description = model.Description,
                Priority = model.Priority,
                DueDate = model.DueDate,
                ProjectId = model.ProjectId,
                AssignedToId = model.AssignedToId
            };

            _context.Tasks.Add(task);
            _context.SaveChanges();

            TempData["Success"] = "Task created successfully";
            return RedirectToAction("Details", "Project", new { id = model.ProjectId });
        }
    }
}