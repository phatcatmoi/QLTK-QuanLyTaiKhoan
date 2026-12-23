
using Microsoft.EntityFrameworkCore;
using QLTK.DAL.Models;

namespace QLTK.DAL.Repositories
{
    public class GiaoDichRepository
    {
        private readonly QLTKContext _context;

        public GiaoDichRepository(QLTKContext context)
        {
            _context = context;
        }

        // Lấy tất cả giao dịch
        public List<GiaoDich> GetAll()
        {
            return _context.GiaoDiches
                .AsNoTracking()
                .OrderBy(g => g.Id)
                .ToList();
        }

        // Lấy giao dịch theo số tài khoản
        public List<GiaoDich> GetBySTK(string stk)
        {
            return _context.GiaoDiches
                .AsNoTracking()
                .Where(g => g.STK == stk)
                .OrderBy(g => g.Id)
                .ToList();
        }

        // Lấy giao dịch theo ID
        public GiaoDich? GetById(int id)
        {
            return _context.GiaoDiches
                .FirstOrDefault(g => g.Id == id);
        }

        // Thêm giao dịch
        public void Add(GiaoDich giaoDich)
        {
            _context.GiaoDiches.Add(giaoDich);
            _context.SaveChanges();
        }

        // Lưu thay đổi
        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
