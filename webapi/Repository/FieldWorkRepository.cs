using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository;

public class FieldWorkRepository: IFieldWorkRepository
{
    private readonly StaffOpsPortalContext _context;

    public FieldWorkRepository(StaffOpsPortalContext context)
    {
        _context = context;
    }

    public FieldWork? GetById(int id)
    {
        return _context.FieldWork.Find(id);
    }

    public IEnumerable<FieldWork> GetByCondition(Expression<Func<FieldWork, bool>> condition)
    {
        return _context.FieldWork
            .Include(user => user.UserInfo)
            .Include(company => company.UserInfo.Company)
            .Include(unit => unit.FieldLocation)
            .Where(condition).ToList();
    }

    public void Add(FieldWork work)
    {
        _context.FieldWork.Add(work);
        _context.SaveChanges();
    }

    public void Update(FieldWork work)
    {
        _context.FieldWork.Update(work);
        _context.SaveChanges();
    }

    public void Delete(FieldWork work)
    {
        _context.Remove(work);
        _context.SaveChanges();
    }
}
