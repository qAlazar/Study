using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Study.Services;
using System.Security.Claims;

namespace Study.Controllers
{
    [Authorize]
    public class ProjectsController : Controller
    {
        private readonly IProjectService _projects;

        public ProjectsController(IProjectService projects) => _projects = projects;

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Index()
        {
            var projects = await _projects.GetUserProjectsAsync(CurrentUserId);
            return View(projects);
        }

        public async Task<IActionResult> Details(int id)
        {
            var project = await _projects.GetByIdAsync(id);
            if (project is null || project.UserId != CurrentUserId)
                return NotFound();
            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Название проекта обязательно";
                return RedirectToAction(nameof(Index));
            }

            await _projects.CreateAsync(CurrentUserId, name.Trim(), description?.Trim());
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _projects.DeleteAsync(id, CurrentUserId);
            return RedirectToAction(nameof(Index));
        }
    }
}