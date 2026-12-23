
using QLTK.DAL.Models;
using QLTK.DAL.Repositories;

namespace QLTK.BLL.Services
{
    public class TaiKhoanService
    {
        private readonly TaiKhoanRepository _taiKhoanRepository;
        private readonly GiaoDichRepository _giaoDichRepository;

        public TaiKhoanService(
            TaiKhoanRepository taiKhoanRepository,
            GiaoDichRepository giaoDichRepository)
        {
            _taiKhoanRepository = taiKhoanRepository;
            _giaoDichRepository = giaoDichRepository;
        }

        // Lấy danh sách tài khoản
        public List<TaiKhoan> GetAll()
        {
            return _taiKhoanRepository.GetAll();
        }

        // Tính số dư hiện tại
        public decimal GetSoDu(string stk)
        {
            TaiKhoan? taiKhoan = _taiKhoanRepository.GetBySTK(stk);

            if (taiKhoan == null)
                throw new Exception("Không tìm thấy tài khoản.");

            var giaoDiches = _giaoDichRepository.GetBySTK(stk);

            return taiKhoan.SoDuDauKy + giaoDiches.Sum(g => g.SoTien);
        }

        // Lấy số dư tất cả tài khoản
        public List<(string STK, string TenNH, decimal SoDu)> GetAllSoDu()
        {
            var taiKhoans = _taiKhoanRepository.GetAll();

            return taiKhoans.Select(t => (
                t.STK,
                t.TenNH,
                GetSoDu(t.STK)
            )).ToList();
        }
    }
}
