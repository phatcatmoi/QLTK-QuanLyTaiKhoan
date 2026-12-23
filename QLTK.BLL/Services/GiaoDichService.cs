
using QLTK.DAL.Models;
using QLTK.DAL.Repositories;

namespace QLTK.BLL.Services
{
    public class GiaoDichService
    {
        private readonly GiaoDichRepository _giaoDichRepository;
        private readonly TaiKhoanService _taiKhoanService;

        public GiaoDichService(
            GiaoDichRepository giaoDichRepository,
            TaiKhoanService taiKhoanService)
        {
            _giaoDichRepository = giaoDichRepository;
            _taiKhoanService = taiKhoanService;
        }

        public List<GiaoDich> GetAll()
        {
            return _giaoDichRepository.GetAll();
        }

        public List<GiaoDich> GetBySTK(string stk)
        {
            return _giaoDichRepository.GetBySTK(stk);
        }

        public void AddGiaoDich(
            string stk,
            int soTien,
            string? noiDung,
            bool laRutTien)
        {
            // Kiểm tra tài khoản
            if (string.IsNullOrWhiteSpace(stk))
                throw new Exception("Vui lòng chọn tài khoản.");

            // Kiểm tra tài khoản có tồn tại
            var taiKhoan = _taiKhoanService.GetAll()
                .FirstOrDefault(t => t.STK == stk);

            if (taiKhoan == null)
                throw new Exception("Tài khoản không tồn tại.");

            // Kiểm tra số tiền
            if (soTien < 1 || soTien > 100000000)
                throw new Exception(
                    "Số tiền phải từ 1 đến 100.000.000 đồng.");

            // Kiểm tra nội dung
            if (noiDung != null && noiDung.Trim().Length > 255)
                throw new Exception(
                    "Nội dung giao dịch không được vượt quá 255 ký tự.");

            // Kiểm tra số dư
            decimal soDu = _taiKhoanService.GetSoDu(stk);

            if (laRutTien && soTien > soDu)
                throw new Exception(
                    "Số dư không đủ để thực hiện giao dịch.");

            // Lưu số âm nếu là rút tiền
            int soTienLuu = laRutTien ? -soTien : soTien;

            GiaoDich giaoDich = new GiaoDich
            {
                STK = stk,
                SoTien = soTienLuu,
                NoiDung = string.IsNullOrWhiteSpace(noiDung)
                    ? null
                    : noiDung.Trim()
            };

            _giaoDichRepository.Add(giaoDich);
        }

        // Chỉ lấy giao dịch nhận tiền
        public List<GiaoDich> GetGiaoDichNhanTien()
        {
            return _giaoDichRepository.GetAll()
                .Where(g => g.SoTien > 0)
                .ToList();
        }
    }
}
