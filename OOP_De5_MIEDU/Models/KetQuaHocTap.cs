using System;

namespace OOP_De5_MIEDU.Models
{
    public class KetQuaHocTap
    {
        private double diem;

        public string MaKetQua { get; set; }
        public string MaSV { get; set; }
        public string MaMon { get; set; }
        public string HocKy { get; set; }
        public int NamHoc { get; set; }

        public double Diem
        {
            get { return diem; }
            set
            {
                if (value >= 0 && value <= 10)
                    diem = value;
            }
        }

        public KetQuaHocTap()
        {
        }

        public KetQuaHocTap(string maKetQua, string maSV, string maMon,
                            string hocKy, int namHoc, double diem)
        {
            MaKetQua = maKetQua;
            MaSV = maSV;
            MaMon = maMon;
            HocKy = hocKy;
            NamHoc = namHoc;
            Diem = diem;
        }

        public string LayXepLoai()
        {
            if (Diem >= 8)
                return "Giỏi";

            if (Diem >= 6.5)
                return "Khá";

            if (Diem >= 5)
                return "Trung bình";

            return "Yếu";
        }
    }
}