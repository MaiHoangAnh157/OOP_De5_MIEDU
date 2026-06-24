using System.Collections.Generic;
using OOP_De5_MIEDU.Models;
using OOP_De5_MIEDU.Repositories;

namespace OOP_De5_MIEDU.Services
{
    public class MonHocService
    {
        private MonHocRepository monHocRepository = new MonHocRepository();

        public List<MonHoc> LayDanhSach()
        {
            return monHocRepository.LayDanhSach();
        }

        public string Them(MonHoc mh)
        {
            string loi = KiemTraHopLe(mh);

            if (loi != "")
                return loi;

            if (monHocRepository.KiemTraMaTonTai(mh.MaMon))
                return "Mã môn học đã tồn tại!";

            if (monHocRepository.Them(mh))
                return "OK";

            return "Thêm môn học thất bại!";
        }

        public string Sua(MonHoc mh)
        {
            string loi = KiemTraHopLe(mh);

            if (loi != "")
                return loi;

            if (monHocRepository.Sua(mh))
                return "OK";

            return "Sửa môn học thất bại!";
        }

        public string Xoa(string maMon)
        {
            if (maMon == "")
                return "Vui lòng chọn môn học cần xóa!";

            if (monHocRepository.Xoa(maMon))
                return "OK";

            return "Xóa môn học thất bại!";
        }

        private string KiemTraHopLe(MonHoc mh)
        {
            if (mh.MaMon == "")
                return "Vui lòng nhập mã môn!";

            if (mh.TenMon == "")
                return "Vui lòng nhập tên môn!";

            if (mh.SoTinChi <= 0)
                return "Số tín chỉ phải lớn hơn 0!";

            if (mh.Khoa == "")
                return "Vui lòng chọn khoa môn học!";

            return "";
        }
    }
}