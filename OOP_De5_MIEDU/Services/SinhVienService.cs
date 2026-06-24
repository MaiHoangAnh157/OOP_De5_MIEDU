using System.Collections.Generic;
using System.Linq;
using OOP_De5_MIEDU.Models;
using OOP_De5_MIEDU.Repositories;

namespace OOP_De5_MIEDU.Services
{
    public class SinhVienService
    {
        private SinhVienRepository sinhVienRepository = new SinhVienRepository();

        public List<SinhVien> LayDanhSach()
        {
            return sinhVienRepository.LayDanhSach();
        }

        public string Them(SinhVien sv)
        {
            string loi = KiemTraHopLe(sv);

            if (loi != "")
                return loi;

            if (sinhVienRepository.KiemTraMaTonTai(sv.MaSV))
                return "Mã sinh viên đã tồn tại!";

            if (sinhVienRepository.Them(sv))
                return "OK";

            return "Thêm sinh viên thất bại!";
        }

        public string Sua(SinhVien sv)
        {
            string loi = KiemTraHopLe(sv);

            if (loi != "")
                return loi;

            if (sinhVienRepository.Sua(sv))
                return "OK";

            return "Sửa sinh viên thất bại!";
        }

        public string Xoa(string maSV)
        {
            if (maSV == "")
                return "Vui lòng chọn sinh viên cần xóa!";

            if (sinhVienRepository.Xoa(maSV))
                return "OK";

            return "Xóa sinh viên thất bại!";
        }

        public List<SinhVien> TimKiem(string tuKhoa)
        {
            return sinhVienRepository.TimKiem(tuKhoa);
        }

        public List<SinhVien> LocTheoKhoa(string khoa)
        {
            return sinhVienRepository.LocTheoKhoa(khoa);
        }

        public List<SinhVien> LaySinhVienNamThu3()
        {
            List<SinhVien> danhSach = sinhVienRepository.LayDanhSach();

            return danhSach
                .Where(sv => sv.LaSinhVienNamThu3())
                .ToList();
        }

        public List<SinhVien> SapXepTangDanTheoTen()
        {
            List<SinhVien> danhSach = sinhVienRepository.LayDanhSach();

            return danhSach
                .OrderBy(sv => sv.LayTenRieng())
                .ThenBy(sv => sv.HoTen)
                .ToList();
        }

        public List<string> LayDanhSachKhoa()
        {
            return sinhVienRepository.LayDanhSachKhoa();
        }

        private string KiemTraHopLe(SinhVien sv)
        {
            if (sv.MaSV == "")
                return "Vui lòng nhập mã sinh viên!";

            if (sv.HoTen == "")
                return "Vui lòng nhập họ tên sinh viên!";

            if (sv.Lop == "")
                return "Vui lòng nhập lớp!";

            if (sv.Khoa == "")
                return "Vui lòng chọn khoa!";

            if (sv.SoTinChiTichLuy < 0)
                return "Số tín chỉ tích lũy không hợp lệ!";

            return "";
        }
    }
}