// DAL (Data Access Layer)
// Is responsible for working with the database:
// getting, saving and deleting data.
// There is no business logic here.

using Microsoft.EntityFrameworkCore;
using ProjectDb.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectDb.DAL.Repositories
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly AddDBContext _context;

        public DocumentRepository(AddDBContext context)
        {
            _context = context;
        }

        public async Task<Document> AddAsync(Document document)
        {
            await _context.Documents.AddAsync(document);
            await _context.SaveChangesAsync();
            return document;
        }

        public async Task<List<Document>> GetByProjectIdAsync(int projectId)
        {
            return await _context.Documents
                .Where(d => d.ProjectId == projectId)
                .ToListAsync();
        }

        public async Task<Document?> GetByIdAsync(int id)
        {
            return await _context.Documents.FindAsync(id);
        }

        public async Task DeleteAsync(int id)
        {
            var doc = await _context.Documents.FindAsync(id);
            if (doc != null)
            {
                // Deleting the physical file (if necessary)
                if (System.IO.File.Exists(doc.FilePath))
                    System.IO.File.Delete(doc.FilePath);

                _context.Documents.Remove(doc);
                await _context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(Document document)
        {
            _context.Documents.Update(document);
            await _context.SaveChangesAsync();
        }
    }
}