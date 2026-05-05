// BLL (Business Logic Layer)
// Is responsible for the application logic:
// data validation, rules, processing.
// Uses DAL to work with the database.

using Microsoft.AspNetCore.Http;
using ProjectDb.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectDb.Services
{
    public interface IDocumentService
    {
        Task<Document> SaveDocumentAsync(IFormFile file, int? projectId);
        Task<List<Document>> GetProjectDocumentsAsync(int projectId);
        Task<Document?> GetDocumentByIdAsync(int id);
        Task DeleteDocumentAsync(int id);

        Task AssignDocumentToProjectAsync(int documentId, int projectId);
    }
}