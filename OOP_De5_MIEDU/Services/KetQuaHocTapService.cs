using System.Data;
using OOP_De5_MIEDU.Models;
using OOP_De5_MIEDU.Repositories;

namespace OOP_De5_MIEDU.Services
{
    public class KetQuaHocTapService
    {
        private KetQuaHocTapRepository ketQuaRepository = new KetQuaHocTapRepository();

        public DataTable LayDanhSach()
        {
            return ketQuaRepository.LayDanhSach();
        }

        public KetQuaHocTap LayTheoMa(string maKetQua)
        {
            return ketQuaRepository.LayTheoMa(maKetQua);
        }

        public string Them(KetQuaHocTap kq)
        {
            string loi = KiemTraHopLe(kq);

            if (loi != "")
                return loi;

            if (ketQuaRepository.KiemTraMaTonTai(kq.MaKetQua))
                return "Mã kết quả đã tồn tại!";

            if (ketQuaRepository.Them(kq))
                return "OK";

            return "Thêm điểm thất bại!";
        }

        public string Sua(KetQuaHocTap kq)
        {
            string loi = KiemTraHopLe(kq);

            if (loi != "")
                return loi;

            if (ketQuaRepository.Sua(kq))
                return "OK";

            return "Sửa điểm thất bại!";
        }

        public string Xoa(string maKetQua)
        {
            if (maKetQua == "")
                return "Vui lòng chọn kết quả cần xóa!";

            if (ketQuaRepository.Xoa(maKetQua))
                return "OK";

            return "Xóa điểm thất bại!";
        }

        public DataTable LayChiTietMonDaHoc(string tuKhoa)
        {
            return ketQuaRepository.LayChiTietMonDaHoc(tuKhoa);
        }

        private string KiemTraHopLe(KetQuaHocTap kq)
        {
            if (kq.MaKetQua == "")
                return "Vui lòng nhập mã kết quả!";

            if (kq.MaSV == "")
                return "Vui lòng chọn sinh viên!";

            if (kq.MaMon == "")
                return "Vui lòng chọn môn học!";

            if (kq.HocKy == "")
                return "Vui lòng chọn học kỳ!";

            if (kq.NamHoc <= 0)
                return "Năm học không hợp lệ!";

            if (kq.Diem < 0 || kq.Diem > 10)
                return "Điểm phải từ 0 đến 10!";

            return "";
        }
    }
}