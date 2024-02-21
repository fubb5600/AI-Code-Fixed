using System.Linq.Expressions;
using webapi.Models;

namespace webapi.Interface.Repository;

public interface IDocumentTypeRepository
{
    DocumentType? GetById(int id);
    IEnumerable<DocumentType> GetByCondition(Expression<Func<DocumentType, bool>> condition);
    void Add(DocumentType doc);
    void Update(DocumentType doc);
    void Delete(DocumentType doc);
}
