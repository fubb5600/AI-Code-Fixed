using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using webapi.Datas;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Repository
{
    public class AddTimeRepository : IAddTimeRepository
    {
        private readonly StaffOpsPortalContext _context;

        public AddTimeRepository(StaffOpsPortalContext context)
        {
            _context = context;
        }

        public AddTime? GetById(long id)  // ← int → long
        {
            // Find 會用主鍵查，且支援 long
            return _context.AddTime.Find(id);
        }

        public IEnumerable<AddTime> GetByCondition(Expression<Func<AddTime, bool>> condition)
        {
            // 一律回集合，不回 null
            return _context.AddTime
                .AsNoTracking()
                .Where(condition)
                .ToList();
        }

        public IEnumerable<AddTime> GetAll()
        {
            return _context.AddTime
                .AsNoTracking()
                .OrderByDescending(x => x.Date)
                .ToList();
        }

        public void Add(AddTime addTime)
        {
            _context.AddTime.Add(addTime);
            _context.SaveChanges();
        }

        public void Update(AddTime addTime)
        {
            _context.AddTime.Update(addTime);
            _context.SaveChanges();
        }

        public void Delete(AddTime addTime)
        {
            _context.Remove(addTime);
            _context.SaveChanges();
        }
    }
}
