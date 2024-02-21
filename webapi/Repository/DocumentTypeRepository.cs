using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class DocumentTypeRepository: IDocumentTypeRepository
{
    private readonly StaffOpsPortalContext _context;

    public DocumentTypeRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public DocumentType? GetById(int id)
    {
        return _context.DocumentType.Find(id);
    }

    public IEnumerable<DocumentType> GetByCondition(Expression<Func<DocumentType, bool>> condition)
    {
        IQueryable<DocumentType> result = _context.DocumentType;

        return result.Where(condition).ToList();
    }

    public void Add(DocumentType doc)
    {
        _context.DocumentType.Add(doc);
        _context.SaveChanges();
    }

    public void Update(DocumentType doc)
    {
        _context.DocumentType.Update(doc);
        _context.SaveChanges();
    }

    public void Delete(DocumentType doc)
    {
        _context.Remove(doc);
        _context.SaveChanges();
    }
}
