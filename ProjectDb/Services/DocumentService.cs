// BLL (Business Logic Layer)
// Is responsible for the application logic:
// data validation, rules, processing.
// Uses DAL to work with the database.

using Microsoft.AspNetCore.Http;
using ProjectDb.DAL.Repositories;
using ProjectDb.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace ProjectDb.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly IDocumentRepository _documentRepository;
        private readonly string _uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

        public DocumentService(IDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
            if (!Directory.Exists(_uploadFolder))
                Directory.CreateDirectory(_uploadFolder);
        }

        public async Task<Document> SaveDocumentAsync(IFormFile file, int? projectId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Файл не выбран или пуст.");

            // Generating a unique file name
            var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(_uploadFolder, uniqueFileName);

            // Save to disk
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Creating a record in the database
            var document = new Document
            {
                ProjectId = projectId,
                FileName = file.FileName, 
                FilePath = $"/uploads/{uniqueFileName}", 
                UploadDate = DateTime.UtcNow
            };

            return await _documentRepository.AddAsync(document);
        }

        public async Task<List<Document>> GetProjectDocumentsAsync(int projectId)
        {
            return await _documentRepository.GetByProjectIdAsync(projectId);
        }

        public async Task<Document?> GetDocumentByIdAsync(int id)
        {
            return await _documentRepository.GetByIdAsync(id);
        }

        public async Task DeleteDocumentAsync(int id)
        {
            await _documentRepository.DeleteAsync(id);
        }

        public async Task UpdateDocumentAsync(Document document)
        {
            await _documentRepository.UpdateAsync(document);
        }

        public async Task AssignDocumentToProjectAsync(int documentId, int projectId)
        {
            var doc = await _documentRepository.GetByIdAsync(documentId);
            if (doc != null && (doc.ProjectId == null || doc.ProjectId == 0))
            {
                doc.ProjectId = projectId;
                await _documentRepository.UpdateAsync(doc);
            }
        }
    }
}