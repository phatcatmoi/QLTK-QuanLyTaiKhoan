
using Microsoft.EntityFrameworkCore;
using QLTK.DAL.Models;

namespace QLTK.DAL.Repositories
{
    public class TaiKhoanRepository
    {
        private readonly QLTKContext _context;

        public TaiKhoanRepository(QLTKContext context)
        {
            _context = context;
        }

        // Lấy danh sách tất cả tài khoản
        public List<TaiKhoan> GetAll()
        {
            return _context.TaiKhoans
                .AsNoTracking()
                .ToList();
        }

        // Tìm tài khoản theo số tài khoản
        public TaiKhoan? GetBySTK(string stk)
        {
            return _context.TaiKhoans
                .FirstOrDefault(t => t.STK == stk);
        }

        // Lưu thay đổi
        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
