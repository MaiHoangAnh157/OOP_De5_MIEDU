using System;

namespace OOP_De5_MIEDU.Models
{
    public class SinhVien : DoiTuong
    {
        private int soTinChiTichLuy;

        public string MaSV
        {
            get { return Ma; }
            set { Ma = value; }
        }

        public string HoTen
        {
            get { return Ten; }
            set { Ten = value; }
        }

        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string Lop { get; set; }
        public string Khoa { get; set; }

        public int SoTinChiTichLuy
        {
            get { return soTinChiTichLuy; }
            set
            {
                if (value >= 0)
                    soTinChiTichLuy = value;
            }
        }

        public SinhVien()
        {
        }

        public SinhVien(string maSV, string hoTen, DateTime ngaySinh, string gioiTinh,
                        string lop, string khoa, int soTinChiTichLuy)
        {
            MaSV = maSV;
            HoTen = hoTen;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
            Lop = lop;
            Khoa = khoa;
            SoTinChiTichLuy = soTinChiTichLuy;
        }

        public bool LaSinhVienNamThu3()
        {
            return SoTinChiTichLuy >= 85;
        }

        public string LayTenRieng()
        {
            if (string.IsNullOrWhiteSpace(HoTen))
                return "";

            string[] mangTen = HoTen.Trim().Split(' ');
            return mangTen[mangTen.Length - 1];
        }

        public override string LayLoaiDoiTuong()
        {
            return "Sinh viên";
        }

        public override string HienThiChiTiet()
        {
            return MaSV + " - " + HoTen + " - " + Lop + " - " + Khoa;
        }
    }
}