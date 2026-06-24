using System;

namespace OOP_De5_MIEDU.Models
{
    public class MonHoc : DoiTuong
    {
        private int soTinChi;

        public string MaMon
        {
            get { return Ma; }
            set { Ma = value; }
        }

        public string TenMon
        {
            get { return Ten; }
            set { Ten = value; }
        }

        public int SoTinChi
        {
            get { return soTinChi; }
            set
            {
                if (value >= 0)
                    soTinChi = value;
            }
        }

        public string Khoa { get; set; }

        public MonHoc()
        {
        }

        public MonHoc(string maMon, string tenMon, int soTinChi, string khoa)
        {
            MaMon = maMon;
            TenMon = tenMon;
            SoTinChi = soTinChi;
            Khoa = khoa;
        }

        public override string LayLoaiDoiTuong()
        {
            return "Môn học";
        }

        public override string HienThiChiTiet()
        {
            return MaMon + " - " + TenMon + " - " + SoTinChi + " tín chỉ";
        }
    }
}