using Microsoft.AspNetCore.Mvc;
using TaskFlow.Context;


namespace TaskFlow.Controllers
{
    public class ProjectController : Controller
    {
        AppDbContext _context = new AppDbContext();

        // GET: Project/Details/1 
        public IActionResult Details(int id)
        {
            var res = _context.Projects.FirstOrDefault(p => p.Id == id);
            if(res == null)
            {
                return NotFound();
            }
            else
            {
                return View(res);
            }
        }
    }
}
