using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProjectDb.Models;
using ProjectDb.Services;

namespace ProjectDb.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly IEmployeeService _employeeService;

        private readonly IDocumentService _documentService;

        public ProjectsController(IProjectService projectService, IEmployeeService employeeService, IDocumentService documentService)
        {
            _projectService = projectService;
            _employeeService = employeeService;
            _documentService = documentService;
        }

        // GET: Projects
        public async Task<IActionResult> Index(string sortOrder, string searchString, int? priority, DateTime? startFrom, DateTime? startTo)
        {
            var projects = await _projectService.GetFilteredProjectsAsync(sortOrder, searchString, priority, startFrom, startTo);
            ViewData["CurrentSort"] = sortOrder;
            ViewData["CurrentFilter"] = searchString;
            return View(projects);
        }

        // GET: Projects/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null) return NotFound();
            return View(project);
        }

        // GET: Projects/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Employees = new SelectList(await _employeeService.GetAllEmployeesAsync(), "Id", "FullName");
            return View();
        }

        // POST: Projects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Project project)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _projectService.CreateProjectAsync(project);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            ViewBag.Employees = new SelectList(await _employeeService.GetAllEmployeesAsync(), "Id", "FullName", project.ManagerId);
            return View(project);
        }

        // GET: Projects/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null) return NotFound();

            ViewBag.Employees = new SelectList(await _employeeService.GetAllEmployeesAsync(), "Id", "FullName", project.ManagerId);
            // Для исполнителей
            ViewBag.ProjectEmployees = await _projectService.GetProjectEmployeesAsync(id);
            ViewBag.AllEmployees = new SelectList(await _employeeService.GetAllEmployeesAsync(), "Id", "FullName");
            return View(project);
        }

        // POST: Projects/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Project project)
        {
            if (id != project.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    await _projectService.UpdateProjectAsync(project);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            ViewBag.Employees = new SelectList(await _employeeService.GetAllEmployeesAsync(), "Id", "FullName", project.ManagerId);
            return View(project);
        }

        // GET: Projects/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var project = await _projectService.GetProjectByIdAsync(id);
            if (project == null) return NotFound();
            return View(project);
        }

        // POST: Projects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _projectService.DeleteProjectAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // Managing performers
        [HttpPost]
        public async Task<IActionResult> AddEmployee(int projectId, int employeeId)
        {
            await _projectService.AddEmployeeToProjectAsync(projectId, employeeId);
            return RedirectToAction(nameof(Edit), new { id = projectId });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveEmployee(int projectId, int employeeId)
        {
            await _projectService.RemoveEmployeeFromProjectAsync(projectId, employeeId);
            return RedirectToAction(nameof(Edit), new { id = projectId });
        }


        // POST: Projects/UploadDocumentForProject?projectId=5
        [HttpPost]
        [RequestSizeLimit(50_000_000)]
        public async Task<IActionResult> UploadDocumentForProject(int projectId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Файл не выбран");

            try
            {
                // We use DocumentService (it needs to be implemented)
                var doc = await _documentService.SaveDocumentAsync(file, projectId);
                return Json(new { id = doc.Id, fileName = doc.FileName });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // POST: Projects/DeleteDocumentFromProject?projectId=5&documentId=10
        [HttpPost]
        public async Task<IActionResult> DeleteDocumentFromProject(int projectId, int documentId)
        {
            try
            {
                await _documentService.DeleteDocumentAsync(documentId);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

     
    }
}