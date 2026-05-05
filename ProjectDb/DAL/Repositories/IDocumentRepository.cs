// DAL (Data Access Layer)
// Is responsible for working with the database:
// getting, saving and deleting data.
// There is no business logic here.

using ProjectDb.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProjectDb.DAL.Repositories
{
    public interface IDocumentRepository
    {
        Task<Document> AddAsync(Document document);
        Task<List<Document>> GetByProjectIdAsync(int projectId);
        Task<Document?> GetByIdAsync(int id);
        Task DeleteAsync(int id);
        Task UpdateAsync(Document document);
    }
}