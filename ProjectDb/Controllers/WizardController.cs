using Microsoft.AspNetCore.Mvc;
using ProjectDb.Models;
using ProjectDb.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectDb.Controllers
{
    public class WizardController : Controller
    {
        private readonly IEmployeeService _employeeService;
        private readonly IProjectService _projectService;
        private readonly IDocumentService _documentService;

        public WizardController(
            IEmployeeService employeeService,
            IProjectService projectService,
            IDocumentService documentService)
        {
            _employeeService = employeeService;
            _projectService = projectService;
            _documentService = documentService;
        }

        // GET: /Wizard/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new ProjectCreateViewModel
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddMonths(1),
                Priority = 1
            });
        }

        // AJAX-employee search
        [HttpGet]
        public async Task<IActionResult> SearchEmployees(string term)
        {
            List<Employee> employees;
            if (string.IsNullOrWhiteSpace(term))
                employees = (await _employeeService.GetAllEmployeesAsync()).Take(20).ToList();
            else
                employees = await _employeeService.SearchEmployeesAsync(term.Trim());

            var result = employees.Select(e => new {
                id = e.Id,
                fullName = e.FullName,
                email = e.Email
            });
            return Json(result);
        }

        // AJAX-uploading a single document
        [HttpPost]
        [RequestSizeLimit(50_000_000)] // 50 MB
        public async Task<IActionResult> UploadDocument(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Файл не выбран");

            var doc = await _documentService.SaveDocumentAsync(file, null);   
            return Json(new { id = doc.Id, fileName = doc.FileName });
        }

        // AJAX-deleting the uploaded document (optional if called from the client)
        [HttpPost]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            await _documentService.DeleteDocumentAsync(id);
            return Ok();
        }

        // POST:/Wizard/Create – the final creation of the project
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Additional date verification
            if (model.StartDate > model.EndDate)
                ModelState.AddModelError("EndDate", "Дата окончания не может быть раньше даты начала");

            if (!ModelState.IsValid)
                return View(model);

            // Parsing strings with the IDs of performers and documents
            var executorIds = ParseIds(model.ExecutorIds);
            var documentIds = ParseIds(model.DocumentIds);

            // Creating a project
            var project = new Project
            {
                Name = model.Name,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Priority = model.Priority,
                CustomerCompanyName = model.CustomerCompanyName,
                ContractorCompanyName = model.ContractorCompanyName,
                ManagerId = model.ManagerId!.Value
            };

            await _projectService.CreateProjectAsync(project);  // after calling project.The ID will be updated

            // Adding performers
            foreach (var empId in executorIds)
                await _projectService.AddEmployeeToProjectAsync(project.Id, empId);

            //Linking uploaded documents to the created project
            foreach (var docId in documentIds)
                await _documentService.AssignDocumentToProjectAsync(docId, project.Id);

            return RedirectToAction("Index", "Projects");
        }

        //Auxiliary method for parsing a string with an ID separated by commas
        private List<int> ParseIds(string ids)
        {
            if (string.IsNullOrWhiteSpace(ids))
                return new List<int>();

            return ids.Split(',', StringSplitOptions.RemoveEmptyEntries)
                      .Select(s => int.Parse(s.Trim()))
                      .Distinct()
                      .ToList();
        }
    }
}